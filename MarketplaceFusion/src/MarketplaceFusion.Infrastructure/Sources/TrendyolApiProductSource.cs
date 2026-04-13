using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace MarketplaceFusion.Infrastructure.Sources;

public sealed class TrendyolApiProductSource : IMarketplaceProductSource
{
    private const string ProdBaseUrl = "https://apigw.trendyol.com";
    private const string StageBaseUrl = "https://stageapigw.trendyol.com";

    private readonly IWorkspaceUserRepository _workspaceRepository;
    private readonly IMarketplaceConnectionRepository _connectionRepository;
    private readonly IConfiguration _configuration;

    public TrendyolApiProductSource(
        IWorkspaceUserRepository workspaceRepository,
        IMarketplaceConnectionRepository connectionRepository,
        IConfiguration configuration)
    {
        _workspaceRepository = workspaceRepository;
        _connectionRepository = connectionRepository;
        _configuration = configuration;
    }

    public Marketplace Marketplace => Marketplace.Trendyol;

    public async Task<IReadOnlyList<MarketplaceProductSnapshot>> FetchProductsAsync(CancellationToken cancellationToken = default)
    {
        var activeUser = await _workspaceRepository.GetActiveAsync(cancellationToken);
        if (activeUser is null)
        {
            return [];
        }

        var connection = await _connectionRepository.GetAsync(activeUser.Id, Marketplace.Trendyol, cancellationToken);
        if (connection is null || !connection.IsConfigured || string.IsNullOrWhiteSpace(connection.SellerCode))
        {
            return [];
        }

        var useStage = GetBool("Trendyol:UseStageForPull", false);
        var useApprovedEndpoint = GetBool("Trendyol:UseApprovedProductsEndpoint", true);
        var maxPageCount = Math.Clamp(GetInt("Trendyol:MaxPullPageCount", 5), 1, 50);
        var pageSize = Math.Clamp(GetInt("Trendyol:PullPageSize", 100), 1, 100);
        var timeoutSeconds = Math.Clamp(GetInt("Trendyol:PullTimeoutSeconds", 30), 5, 120);

        var baseUrl = useStage ? StageBaseUrl : ProdBaseUrl;
        var sellerId = connection.SellerCode.Trim();
        var userAgent = $"{sellerId} - SelfIntegration";
        var fallbackToFake = GetBool("Trendyol:FallbackToFakeOnError", false);

        try
        {
            var snapshots = new List<MarketplaceProductSnapshot>();

            using var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(timeoutSeconds)
            };

            for (var page = 0; page < maxPageCount; page++)
            {
                var path = useApprovedEndpoint
                    ? $"/integration/product/sellers/{sellerId}/products/approved?page={page}&size={pageSize}"
                    : $"/integration/product/sellers/{sellerId}/products?approved=true&page={page}&size={pageSize}";

                var url = $"{baseUrl}{path}";
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = BuildBasicAuth(connection.ApiKey!, connection.ApiSecret!);
                request.Headers.UserAgent.ParseAdd(userAgent);

                if (!string.IsNullOrWhiteSpace(connection.StoreName))
                {
                    request.Headers.TryAddWithoutValidation("storeFrontCode", connection.StoreName.Trim());
                }

                using var response = await client.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    if (fallbackToFake)
                    {
                        return await new FakeTrendyolProductSource().FetchProductsAsync(cancellationToken);
                    }

                    return [];
                }

                var payload = await response.Content.ReadAsStringAsync(cancellationToken);
                var pageSnapshots = ParseSnapshots(payload);
                if (pageSnapshots.Count == 0)
                {
                    break;
                }

                snapshots.AddRange(pageSnapshots);
                if (pageSnapshots.Count < pageSize)
                {
                    break;
                }
            }

            if (snapshots.Count == 0 && fallbackToFake)
            {
                return await new FakeTrendyolProductSource().FetchProductsAsync(cancellationToken);
            }

            return snapshots;
        }
        catch
        {
            if (fallbackToFake)
            {
                return await new FakeTrendyolProductSource().FetchProductsAsync(cancellationToken);
            }

            return [];
        }
    }

    private static AuthenticationHeaderValue BuildBasicAuth(string apiKey, string apiSecret)
    {
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}"));
        return new AuthenticationHeaderValue("Basic", token);
    }

    private bool GetBool(string key, bool defaultValue)
    {
        var raw = _configuration[key];
        return bool.TryParse(raw, out var parsed) ? parsed : defaultValue;
    }

    private int GetInt(string key, int defaultValue)
    {
        var raw = _configuration[key];
        return int.TryParse(raw, out var parsed) ? parsed : defaultValue;
    }

    private static List<MarketplaceProductSnapshot> ParseSnapshots(string json)
    {
        var output = new List<MarketplaceProductSnapshot>();
        if (string.IsNullOrWhiteSpace(json))
        {
            return output;
        }

        using var doc = JsonDocument.Parse(json);
        var items = ExtractItems(doc.RootElement);
        foreach (var item in items)
        {
            var title = ReadString(item, "title", "name", "productName");
            if (string.IsNullOrWhiteSpace(title))
            {
                continue;
            }

            var externalProductId =
                ReadString(item, "id", "productMainId", "mainProductId", "stockCode", "barcode") ??
                Guid.NewGuid().ToString("N");

            var parentId = ReadString(item, "productMainId", "mainProductId", "parentId");
            var variantId = ReadString(item, "barcode", "stockCode", "merchantSku", "sku");
            var sellerSku = ReadString(item, "stockCode", "merchantSku", "sku");
            var barcode = ReadString(item, "barcode");

            var categoryName = ReadString(item, "categoryName");
            if (string.IsNullOrWhiteSpace(categoryName) &&
                item.TryGetProperty("category", out var categoryObj) &&
                categoryObj.ValueKind == JsonValueKind.Object)
            {
                categoryName = ReadString(categoryObj, "name");
            }

            var brand = ReadString(item, "brand", "brandName");
            var modelCode = ReadString(item, "modelCode", "model");

            var (color, size) = ExtractColorAndSize(item);
            var price = ReadDecimal(item, "salePrice", "price", "listPrice");
            var stock = ReadInt(item, "quantity", "stock", "stockAmount");

            output.Add(new MarketplaceProductSnapshot
            {
                Marketplace = Marketplace.Trendyol,
                ExternalProductId = externalProductId,
                ParentExternalProductId = parentId,
                VariantId = variantId,
                SellerSku = sellerSku,
                Barcode = barcode,
                Title = title,
                CategoryName = categoryName,
                Brand = brand,
                ModelCode = modelCode,
                Color = color,
                Size = size,
                Price = price,
                Stock = stock
            });
        }

        return output;
    }

    private static List<JsonElement> ExtractItems(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Array)
        {
            return root.EnumerateArray().ToList();
        }

        if (root.ValueKind != JsonValueKind.Object)
        {
            return [];
        }

        if (root.TryGetProperty("content", out var content) && content.ValueKind == JsonValueKind.Array)
        {
            return content.EnumerateArray().ToList();
        }

        if (root.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array)
        {
            return items.EnumerateArray().ToList();
        }

        return [];
    }

    private static (string? Color, string? Size) ExtractColorAndSize(JsonElement item)
    {
        string? color = null;
        string? size = null;

        if (!item.TryGetProperty("attributes", out var attributes) || attributes.ValueKind != JsonValueKind.Array)
        {
            return (color, size);
        }

        foreach (var attr in attributes.EnumerateArray())
        {
            if (attr.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var name = ReadString(attr, "attributeName", "name", "key");
            var value = ReadString(attr, "attributeValue", "value", "text");
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            var normalized = name.Trim().ToLowerInvariant();
            if (color is null && (normalized.Contains("renk") || normalized.Contains("color")))
            {
                color = value;
                continue;
            }

            if (size is null && (normalized.Contains("beden") || normalized.Contains("size")))
            {
                size = value;
            }
        }

        return (color, size);
    }

    private static string? ReadString(JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (!element.TryGetProperty(name, out var value))
            {
                continue;
            }

            if (value.ValueKind == JsonValueKind.String)
            {
                var text = value.GetString();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text.Trim();
                }
            }
            else if (value.ValueKind is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False)
            {
                return value.ToString();
            }
        }

        return null;
    }

    private static int ReadInt(JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (!element.TryGetProperty(name, out var value))
            {
                continue;
            }

            if (value.ValueKind == JsonValueKind.Number)
            {
                if (value.TryGetInt32(out var n))
                {
                    return n;
                }

                if (value.TryGetDecimal(out var d))
                {
                    return (int)d;
                }
            }

            if (value.ValueKind == JsonValueKind.String &&
                int.TryParse(value.GetString(), out var parsed))
            {
                return parsed;
            }
        }

        return 0;
    }

    private static decimal ReadDecimal(JsonElement element, params string[] names)
    {
        foreach (var name in names)
        {
            if (!element.TryGetProperty(name, out var value))
            {
                continue;
            }

            if (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var d))
            {
                return d;
            }

            if (value.ValueKind == JsonValueKind.String &&
                decimal.TryParse(value.GetString(), out var parsed))
            {
                return parsed;
            }
        }

        return 0m;
    }
}
