using ProductApi.Common;
using ProductApi.DTOs;
using ProductApi.Entities;

namespace ProductApi.Services
{
    public interface IProductService
    {
        Task<ResultModel<List<ProductDto>>> GetAllAsync();
        Task<ResultModel<ProductDto>> GetByIdAsync(int id);
        Task<ResultModel<ProductDto>> GetByNameAsync(string name);
        Task<ResultModel<ProductDto>> Create(CreateProductDto dto);
        Task<ResultModel<ProductDto>> UpdateAsync(int id , CreateProductDto dto);
        Task<ResultModel<bool>> DeleteAsync(int id);
    
    }
}
