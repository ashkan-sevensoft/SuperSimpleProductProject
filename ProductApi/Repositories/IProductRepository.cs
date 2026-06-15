using ProductApi.Entities;

namespace ProductApi.Repositories
{
    public interface IProductRepository
    {

        Task<List<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task<Product> GetByNameAsync(string name);
        Task<Product> AddAsync (Product product);

        Task<Product> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(string name);
        Task<bool> ExistsAsync(int id);

    }
}
