using ProductApi.Exceptions;

namespace ProductApi.Middleware
{
    public class ExceptionMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;


        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }



        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ProductNotFoundExeption ex)
            {

                _logger.LogWarning(ex, "محصول با شناسه {ProductId} یافت نشد", ex.ProductId);

            }
            catch (ProductAlreadyExistsExeption ex)
            {
                _logger.LogWarning(ex, "محصول با نام {ProductName} از قبل وجود دارد", ex.ProductName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در پردازش درخواست");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new
                {
                    Message = "خطا در پردازش درخواست اتفاق افتاده است"
                });
            }
        }
    }
}
