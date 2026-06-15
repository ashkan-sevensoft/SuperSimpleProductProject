using ProductApi.Common;
using ProductApi.DTOs;
using ProductApi.Entities;
using ProductApi.Repositories;

namespace ProductApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ResultModel<ProductDto>> Create(CreateProductDto dto)
        {
            var exist =await _productRepository.ExistsAsync(dto.Name);
            if (exist)
            {
                return ResultModel<ProductDto>.AlreadyExists();
            }
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                CreatedAt = DateTime.Now
            };
            var createdProduct = await _productRepository.AddAsync(product);
            return ResultModel<ProductDto>.Created(MapToDto(createdProduct));


        }

        public async Task<ResultModel<bool>> DeleteAsync(int id)
        {
            var exist = await _productRepository.ExistsAsync(id);
            if (!exist)
            {
                return ResultModel<bool>.AlreadyExists();
            }
            await _productRepository.DeleteAsync(id);
            return ResultModel<bool>.Success(true, "محصول با موفقیت حذف شد");
        }

      

        public async Task<ResultModel<List<ProductDto>>> GetAllAsync()
        {
             var products = _productRepository.GetAllAsync().Result;

            var productDtos = products.Select(MapToDto).ToList();
            return ResultModel<List<ProductDto>>.Success(productDtos);
        }

        public async Task<ResultModel<ProductDto>> GetByIdAsync(int id)
        {
           var product =  _productRepository.GetByIdAsync(id).Result;
            if (product == null)
            {
                return ResultModel<ProductDto>.NotFound();
            }
            var productDto = MapToDto(product);
            return ResultModel<ProductDto>.Success(productDto);   
        }

        public Task<ResultModel<ProductDto>> GetByNameAsync(string name)
        {
          var product = _productRepository.GetByNameAsync(name).Result;
            if (product == null)
            {
                return Task.FromResult(ResultModel<ProductDto>.NotFound());
            }
            var productDto = MapToDto(product);
            return Task.FromResult(ResultModel<ProductDto>.Success(productDto));
        }

        public Task<ResultModel<ProductDto>> UpdateAsync(int id, CreateProductDto dto)
        {
            var exist = _productRepository.ExistsAsync(id).Result;
            if (!exist)
            {
                return Task.FromResult(ResultModel<ProductDto>.NotFound());
            }
            var product = new Product
            {
                Id = id,
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                CreatedAt = DateTime.Now
            };
            var updatedProduct = _productRepository.UpdateAsync(product).Result;
            return Task.FromResult(ResultModel<ProductDto>.Success(MapToDto(updatedProduct), "محصول با موفقیت بروزرسانی شد"));
        }


        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                CreatedAt = product.CreatedAt.ToString("yyyy-MM-dd HH:mm")
            };
        }
    }
}
