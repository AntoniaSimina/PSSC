using repositories;
using DTO.contexts;
using Microsoft.EntityFrameworkCore;
namespace DTO.repositories;

public class ProductsRepository : IProductsRepository
{
    public ProductsRepository(StoreContext storeContext)
    {
        _storeContext = storeContext;
    }

    public async Task<List<domain.models.Product>> GetAllProductsAsync()
    {
        List<DTO.models.Product> dtoProducts = await _storeContext.Products!.ToListAsync();

        return dtoProducts.Select(product => new domain.models.Product(
            new domain.models.ProductId(product.ProductId),
            product.ProductName ?? string.Empty,
            product.Price,
            product.Stock
        )).ToList();
    }

    public async Task<domain.models.Product?> GetProductAsync(string productName)
    {
        DTO.models.Product? dtoProduct = await _storeContext.Products!
            .Where(product => productName.Equals(product.ProductName))
            .FirstOrDefaultAsync();

        return (dtoProduct == null) ? null :
            new domain.models.Product(
                new domain.models.ProductId(dtoProduct.ProductId),
                dtoProduct.ProductName ?? string.Empty,
                dtoProduct.Price,
                dtoProduct.Stock
            );
    }

    public async Task UpdateProductsAsync(List<domain.models.Product> updatedProducts)
    {
        var productIds = _storeContext.Products!
            .Select(product => product.ProductId)
            .ToList();
        var productsToUpdate = await _storeContext.Products!
            .Where(product => productIds.Contains(product.ProductId))
            .ToListAsync();
        foreach (var productToUpdate in productsToUpdate)
        {
            var updatedProduct = updatedProducts.FirstOrDefault(product => product.Id.Value.Equals(productToUpdate.ProductId));
            if (updatedProduct == null)
            {
                continue;
            }
            productToUpdate.Stock = updatedProduct.Stock;
        }
        await _storeContext.SaveChangesAsync();
    }

    private readonly StoreContext _storeContext;
}