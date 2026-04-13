using MarketplaceFusion.Domain.Entities;
using MarketplaceFusion.Domain.Matching;

namespace MarketplaceFusion.Application.Abstractions;

public interface IProductMatcher
{
    ProductMatchDecision MatchProduct(MarketplaceProductSnapshot snapshot, IReadOnlyCollection<CanonicalProduct> catalog);
    ProductMatchDecision MatchOrderLine(MarketplaceOrderLine line, IReadOnlyCollection<CanonicalProduct> catalog);
}
