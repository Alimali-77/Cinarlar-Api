using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Wrappers
{
    public class BaseResponse
    {
        //public ResultType ResultType { get; set; } // ToDo - Sonra eklenebilir. UI tarafında işimize yarayabilir.
        public int StatusCode { get; set; } = StatusCodes.Status200OK;
        public bool IsSuccess { get; set; } = true;
    }

    //public class CountResponse: BaseResponse
    //{
    //    public int Count { get; set; }
    //}
}
