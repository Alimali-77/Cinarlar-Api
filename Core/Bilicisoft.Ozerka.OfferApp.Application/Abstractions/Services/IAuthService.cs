using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.Authentication;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IAuthService : IExternalAuthentication, IInternalAuthentication
    {

    }
}
