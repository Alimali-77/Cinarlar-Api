using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Queries.GetPozKitabis
{
    public class GetPozKitabisQueryRequest : IRequest<List<GetPozKitabisQueryResponse>>
    {
    }
}