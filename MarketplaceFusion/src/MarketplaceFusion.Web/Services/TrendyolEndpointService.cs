using System.Net.Http.Headers;
using System.Text;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Domain.Enums;

namespace MarketplaceFusion.Web.Services;

public sealed class TrendyolEndpointService
{
    private const string ProdBaseUrl = "https://apigw.trendyol.com";
    private const string StageBaseUrl = "https://stageapigw.trendyol.com";

    private readonly MarketplaceConnectionService _connectionService;
    private readonly IHttpClientFactory _httpClientFactory;

    public TrendyolEndpointService(
        MarketplaceConnectionService connectionService,
        IHttpClientFactory httpClientFactory)
    {
        _connectionService = connectionService;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<TrendyolEndpointPreviewResult> BuildActivePreviewAsync(
        bool useStage,
        int page,
        int size,
        bool useApprovedEndpoint,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(0, page);
        size = Math.Clamp(size, 1, 100);

        var (user, connection) = await _connectionService.GetActiveConnectionAsync(Marketplace.Trendyol, cancellationToken);
        if (user is null)
        {
            return new TrendyolEndpointPreviewResult
            {
                WorkspaceMissing = true,
                ConnectionMissing = true
            };
        }

        if (connection is null || !connection.IsConfigured || string.IsNullOrWhiteSpace(connection.SellerCode))
        {
            return new TrendyolEndpointPreviewResult
            {
                WorkspaceMissing = false,
                ConnectionMissing = true
            };
        }

        var baseUrl = useStage ? StageBaseUrl : ProdBaseUrl;
        var sellerId = connection.SellerCode.Trim();
        var userAgent = $"{sellerId} - SelfIntegration";

        var defaultFilterPath = $"/integration/product/sellers/{sellerId}/products?approved=true&page={page}&size={size}";
        var approvedFilterPath = $"/integration/product/sellers/{sellerId}/products/approved?page={page}&size={size}";
        var selectedPath = useApprovedEndpoint ? approvedFilterPath : defaultFilterPath;
        var addressPath = $"/integration/sellers/{sellerId}/addresses";

        var productEndpoint = $"{baseUrl}{selectedPath}";
        var addressEndpoint = $"{baseUrl}{addressPath}";

        var storeFrontCode = string.IsNullOrWhiteSpace(connection.StoreName) ? null : connection.StoreName.Trim();

        var curlParts = new List<string>
        {
            $"curl -X GET \"{productEndpoint}\"",
            $"  -H \"Authorization: Basic ***\"",
            $"  -H \"User-Agent: {userAgent}\""
        };

        if (!string.IsNullOrWhiteSpace(storeFrontCode))
        {
            curlParts.Add($"  -H \"storeFrontCode: {storeFrontCode}\"");
        }

        return new TrendyolEndpointPreviewResult
        {
            WorkspaceMissing = false,
            ConnectionMissing = false,
            SellerId = sellerId,
            BaseUrl = baseUrl,
            ProductFilterEndpoint = productEndpoint,
            ProductFilterDefaultEndpoint = $"{baseUrl}{defaultFilterPath}",
            ProductFilterApprovedEndpoint = $"{baseUrl}{approvedFilterPath}",
            SellerAddressesEndpoint = addressEndpoint,
            UserAgent = userAgent,
            StoreFrontCode = storeFrontCode,
            CurlSample = string.Join(Environment.NewLine, curlParts),
            PreparedAtUtc = DateTime.UtcNow
        };
    }

    public async Task<TrendyolProbeResult> ProbeAddressesAsync(bool useStage, CancellationToken cancellationToken = default)
    {
        var preview = await BuildActivePreviewAsync(
            useStage,
            page: 0,
            size: 50,
            useApprovedEndpoint: false,
            cancellationToken);

        if (preview.WorkspaceMissing || preview.ConnectionMissing || string.IsNullOrWhiteSpace(preview.SellerAddressesEndpoint))
        {
            return new TrendyolProbeResult
            {
                Success = false,
                StatusCode = null,
                Message = "Aktif workspace veya Trendyol baglantisi bulunamadi.",
                ResponseSnippet = null
            };
        }

        var (_, connection) = await _connectionService.GetActiveConnectionAsync(Marketplace.Trendyol, cancellationToken);
        if (connection is null || string.IsNullOrWhiteSpace(connection.ApiKey) || string.IsNullOrWhiteSpace(connection.ApiSecret))
        {
            return new TrendyolProbeResult
            {
                Success = false,
                StatusCode = null,
                Message = "ApiKey veya ApiSecret eksik.",
                ResponseSnippet = null
            };
        }

        try
        {
            using var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(25);

            using var request = new HttpRequestMessage(HttpMethod.Get, preview.SellerAddressesEndpoint);
            request.Headers.UserAgent.ParseAdd(preview.UserAgent);
            request.Headers.Authorization = BuildBasicAuth(connection.ApiKey, connection.ApiSecret);

            if (!string.IsNullOrWhiteSpace(preview.StoreFrontCode))
            {
                request.Headers.TryAddWithoutValidation("storeFrontCode", preview.StoreFrontCode);
            }

            using var response = await client.SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            var snippet = responseBody.Length <= 1200 ? responseBody : responseBody[..1200];

            var statusCode = (int)response.StatusCode;
            var success = response.IsSuccessStatusCode;
            var hint = success
                ? "Baglanti dogrulamasi basarili."
                : statusCode switch
                {
                    401 => "401: Basic Auth bilgileri gecersiz olabilir.",
                    403 => "403: User-Agent eksik/hatali olabilir veya erisim yetkisi yok.",
                    429 => "429: Rate limit asildi.",
                    _ => $"Trendyol cevap kodu: {statusCode}"
                };

            return new TrendyolProbeResult
            {
                Success = success,
                StatusCode = statusCode,
                Message = hint,
                ResponseSnippet = snippet
            };
        }
        catch (Exception ex)
        {
            return new TrendyolProbeResult
            {
                Success = false,
                StatusCode = null,
                Message = $"Istek hatasi: {ex.Message}",
                ResponseSnippet = null
            };
        }
    }

    private static AuthenticationHeaderValue BuildBasicAuth(string apiKey, string apiSecret)
    {
        var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{apiKey}:{apiSecret}"));
        return new AuthenticationHeaderValue("Basic", token);
    }
}

public sealed class TrendyolEndpointPreviewResult
{
    public bool WorkspaceMissing { get; init; }
    public bool ConnectionMissing { get; init; }
    public string? SellerId { get; init; }
    public string? BaseUrl { get; init; }
    public string? ProductFilterEndpoint { get; init; }
    public string? ProductFilterDefaultEndpoint { get; init; }
    public string? ProductFilterApprovedEndpoint { get; init; }
    public string? SellerAddressesEndpoint { get; init; }
    public string? UserAgent { get; init; }
    public string? StoreFrontCode { get; init; }
    public string? CurlSample { get; init; }
    public DateTime PreparedAtUtc { get; init; }
}

public sealed class TrendyolProbeResult
{
    public bool Success { get; init; }
    public int? StatusCode { get; init; }
    public string? Message { get; init; }
    public string? ResponseSnippet { get; init; }
}
