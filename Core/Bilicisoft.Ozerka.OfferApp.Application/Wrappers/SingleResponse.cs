using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Wrappers
{
    public class SingleResponse<T> : BaseResponse where T : class
    {

    }

    public class SingleSuccessResponse<T> : SingleResponse<T> where T : class
    {
        public T? Data { get; set; }
        public SingleSuccessResponse<T> Success(T data)
        {
            return new SingleSuccessResponse<T> { Data = data };
        }
    }

    public class SingleErrorResponse<T> : SingleResponse<T> where T : class
    {
        public string? ErrorMessage { get; set; }
        public SingleErrorResponse<T> Fail(string errorMessage, int statusCode)
        {
            return new SingleErrorResponse<T> { 
                ErrorMessage = errorMessage, 
                IsSuccess = false, 
                StatusCode = statusCode 
            };
        }
    }
}
