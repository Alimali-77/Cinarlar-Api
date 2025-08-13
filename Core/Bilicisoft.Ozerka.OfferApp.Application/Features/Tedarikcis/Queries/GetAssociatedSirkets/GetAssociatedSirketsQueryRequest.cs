using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetAssociatedSirkets
{
    public class GetAssociatedSirketsQueryRequest : IRequest<ListResponse<GetAssociatedSirketsQueryResponse>>
    {
        public long TedarikciId { get; set; }
    }
}
