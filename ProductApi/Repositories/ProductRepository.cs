using ProductApi.Entities;

namespace ProductApi.Repositories
{
    public class ProductRepository : IProductRepository
    {


        public static List<Product> _products = new()
        {

            new Product { Id = 1, Name = "کیبورد", Price = 500, Stock = 10 },
            new Product { Id = 2, Name = "موس", Price = 250, Stock = 70 },
            new Product { Id = 3, Name = "محمد مهدی پلاستیکی", Price = 1000000, Stock = 1 },
            new Product { Id = 4, Name = "کیبورد مکانیکال", Price = 1000, Stock = 25 },

        };

        private static int _nextId = 5;

        public Task<Product> AddAsync(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return Task.FromResult(product);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

        public Task<bool> ExistsAsync(string name)
        {
            var exists = _products.Any(p => p.Name == name);
            return Task.FromResult(exists);
        }
        public Task<bool> ExistsAsync(int id)
        {
            var exists = _products.Any(p => p.Id == id);
            return Task.FromResult(exists);
        }

        public Task<List<Product>> GetAllAsync()
        {
            return Task.FromResult(_products);
        }

        public Task<Product> GetByIdAsync(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return Task.FromResult(product);
        }

        public Task<Product> GetByNameAsync(string name)
        {
            var product = _products.FirstOrDefault(p => p.Name == name);
            return Task.FromResult(product);
        }

        public  Task<Product> UpdateAsync(Product product)
        {
             
            var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Stock = product.Stock;
                return Task.FromResult(existingProduct);
            }
            return Task.FromResult<Product>(null);
        }
    }
}
