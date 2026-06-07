namespace Catalog.Products.Features.GetProductByName;

public record GetProductByNameQuery(string Name)
    : IQuery<GetProductByNameResult>;
public record GetProductByNameResult(IEnumerable<ProductDto> Products);

internal class GetProductByNameHandler(CatalogDbContext dbContext)
    : IQueryHandler<GetProductByNameQuery, GetProductByNameResult>
{
    public async Task<GetProductByNameResult> Handle(GetProductByNameQuery query, CancellationToken cancellationToken)
    {
        var name = query.Name.Trim();

        var products = await dbContext.Products
                .AsNoTracking()
                .Where(p => EF.Functions.ILike(p.Name, $"%{name}%"))
                .OrderBy(p => p.Name)
                .ToListAsync(cancellationToken);

        var productDtos = products.Adapt<List<ProductDto>>();

        return new GetProductByNameResult(productDtos);
    }
}
