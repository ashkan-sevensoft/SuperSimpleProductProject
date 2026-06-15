using System.ComponentModel.DataAnnotations;

namespace ProductApi.DTOs
{
    public class CreateProductDto
    {

        [MinLength(5, ErrorMessage = "نام محصول نمی تواند کمتر از 5 کارکتر باشد")]
        [Required(ErrorMessage = "نام محصول الزامی است")]
        [MaxLength(50 , ErrorMessage ="نام محصول نمی تواند بیشتر از 100 کارکتر باشد")]
        public string Name { get; set; }

        [Required(ErrorMessage = "قیمت محصول الزامی است")]
        [Range(0.01,1000000, ErrorMessage = "قیمت محصول باید بین 1 تا 1 میلیون  از صفر باشد")]
        public decimal Price { get; set; }

        [Range(0, 1000, ErrorMessage = "موجودی محصول باید بین 0 تا 1000 باشد")]
        public int Stock { get; set; }

        
    }
}


