namespace ProductApi.Common
{
    public class ResultModel<T>
    {
        /// <summary>
        /// موفق بود یا نه ؟
        /// </summary>
        public bool IsSuccess { get; set; }


        /// <summary>
        /// پیام نمایشی
        /// </summary>
        public string Message { get; set; }


        public T? Data { get; set; }


        public int StatusCode { get; set; }


        public List<string> Errors { get; set; }



        /////متد های کمکی 
        ///

        public static ResultModel<T> Success(T data, string message = "عملیات با موفقیت انجام شد")
        {
            return new ResultModel<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message,
                StatusCode = 200
            };
        }



        public static ResultModel<T> Created (T data, string message = "با موفقیت ایجاد شد")
        {
            return new ResultModel<T>
            {
                IsSuccess = true,
                Message = message,
                Data = data,
                StatusCode = 201,
                
            };
        }

        public static ResultModel<T> NotFound (string message ="دیتای مورد نظر یافت نشد")
        {
            return new ResultModel<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 404,
                 
            };
        }
        public static ResultModel<T>  BadRequest (string message = "" , List<string> errors=null)
        {
            return new ResultModel<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 400,
                Errors = errors ?? new List<string>()   
            };
        }

        public static ResultModel<T> AlreadyExists (string message = "دیتای وارد شده در دیتابیس وجود دارد" )
        {
            return new ResultModel<T>
            {
                IsSuccess = false,
                Message = message,
                StatusCode = 409,
               
            };
        }

    }
}
