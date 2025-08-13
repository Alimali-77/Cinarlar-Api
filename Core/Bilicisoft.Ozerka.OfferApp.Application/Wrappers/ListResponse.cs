using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Wrappers
{
    public class ListResponse<T> : BaseResponse where T : class
    {

    }
    public class ListSuccessResponse<T> : ListResponse<T> where T : class
    {
        public List<T> Datas { get; set; }
        public ListSuccessResponse<T> Success(List<T> datas)
        {
            return new ListSuccessResponse<T> { Datas = datas };
        }
    }

    public class ListErrorResponse<T> : ListResponse<T> where T : class
    {
        public string? ErrorMessage { get; set; }
        public ListErrorResponse<T> Fail(string errorMessage, int statusCode)
        {
            return new ListErrorResponse<T> { ErrorMessage = errorMessage, IsSuccess = false, StatusCode = statusCode };
        }
    }
}
