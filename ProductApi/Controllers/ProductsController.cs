using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Common;
using ProductApi.DTOs;
using ProductApi.Exceptions;
using ProductApi.Services;

namespace ProductApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        ////Get 
        ///
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _productService.GetAllAsync();
            return Ok(result);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if(id <= 0)
            {
                var  badRequest = ResultModel<ProductDto>.BadRequest("شناسه محصول نامعتبر است");
                return  StatusCode(badRequest.StatusCode, badRequest);
            }
            var result = await _productService.GetByIdAsync(id);
            
            return StatusCode(result.StatusCode,  result);
        }




        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
             
            var result = await _productService.Create(dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateProductDto dto)
        {
            if (id <= 0)
            {
                var badRequest = ResultModel<ProductDto>.BadRequest("شناسه محصول نامعتبر است");
                return StatusCode(badRequest.StatusCode, badRequest);
            }
            var result = await _productService.UpdateAsync(id, dto);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                var badRequest = ResultModel<ProductDto>.BadRequest("یک مقدار برای  جست و جو وارد کنید ");
                return StatusCode(badRequest.StatusCode, badRequest);
            }
            var result = await _productService.GetByNameAsync(name);
            if(result.StatusCode == 404)
            {
                throw new ProductAlreadyExistsExeption(name);
            }

            return StatusCode(result.StatusCode, result);
        }



    }
}
