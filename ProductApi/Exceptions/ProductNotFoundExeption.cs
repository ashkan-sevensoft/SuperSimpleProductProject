namespace ProductApi.Exceptions
{
    public class ProductNotFoundExeption : Exception
    {
        public int ProductId { get; }


        public ProductNotFoundExeption(int productId) : base($"محصول با شناسه {productId} یافت نشد")
        {
            ProductId = productId;
        }
        
    }
}
