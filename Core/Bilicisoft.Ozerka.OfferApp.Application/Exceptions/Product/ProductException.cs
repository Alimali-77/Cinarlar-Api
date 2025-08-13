namespace Bilicisoft.Ozerka.OfferApp.Application.Exceptions.Product
{
    public class ProductException : BaseException
    {
        public ProductException(int statusCode, string message) : base(statusCode, message)
        {

        }
    }
}
