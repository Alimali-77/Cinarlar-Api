namespace Bilicisoft.Ozerka.OfferApp.Application.Exceptions.User
{
    public class UserException : BaseException
    {
        public UserException(int statusCode, string message) : base(statusCode, message)
        {

        }
    }
}
