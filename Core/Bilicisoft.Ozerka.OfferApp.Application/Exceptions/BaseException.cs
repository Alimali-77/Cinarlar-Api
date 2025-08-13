namespace Bilicisoft.Ozerka.OfferApp.Application.Exceptions
{
    public class BaseException: Exception
    {
        public int StatusCode { get; private set; }
        public BaseException(int statusCode, string message, bool? isShow = true) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
