namespace Bilicisoft.Ozerka.OfferApp.Application.Exceptions.AppUser
{
    public class AppUserException : BaseException
    {
        public AppUserException(int statusCode, string message) : base(statusCode, message)
        {

        }
    }
}
