using domain.models;
namespace repositories;

public interface IProductsRepository
{
    Task<List<Product>> GetAllProductsAsync();
    Task<Product?> GetProductAsync(string productName);
    Task UpdateProductsAsync(List<Product> products);
}