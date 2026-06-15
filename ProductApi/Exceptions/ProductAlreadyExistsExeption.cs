namespace ProductApi.Exceptions
{
    public class ProductAlreadyExistsExeption : Exception
    {
        public string ProductName { get; }
        public ProductAlreadyExistsExeption(string productName) : base($"محصول با نام {productName} قبلا ثبت شده است")
        {
            ProductName = productName;
        }
    }
}
