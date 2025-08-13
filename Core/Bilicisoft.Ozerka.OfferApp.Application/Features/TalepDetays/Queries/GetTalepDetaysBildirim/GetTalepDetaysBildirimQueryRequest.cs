using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetaysBildirim
{
    public class GetTalepDetaysBildirimQueryRequest : IRequest<SingleResponse<GetTalepDetaysBildirimQueryResponse>>
    {
    }
}
