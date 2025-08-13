using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Wrappers
{
    public class PagedResponse<T> : BaseResponse where T : class
    {

    }

    public class PagedSuccessResponse<T> : PagedResponse<T> where T : class
    {
        public List<T> Datas { get; set; }
        public int Page { get; set; }
        public int Size { get; set; }
        public int TotalCount { get; set; }
        public int PageCount { get { return Size > 0 ? (TotalCount / Size) + 1 : 1; } }
        public PagedSuccessResponse<T> Success(List<T> Datas, int page, int size, int totalCount)
        {
            return new PagedSuccessResponse<T>
            {
                Datas = Datas,
                Page = page,
                Size = size,
                TotalCount = totalCount
            };
        }
    }

    public class PagedErrorResponse<T> : PagedResponse<T> where T : class
    {
        public string? ErrorMessage { get; set; }
        public PagedErrorResponse<T> Fail(string errorMessage, int statusCode)
        {
            return new PagedErrorResponse<T>
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                StatusCode = statusCode
            };
        }
    }
}
