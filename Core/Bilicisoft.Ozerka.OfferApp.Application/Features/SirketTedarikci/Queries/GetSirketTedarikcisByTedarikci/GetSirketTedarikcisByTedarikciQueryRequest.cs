using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisByTedarikci
{
    public class GetSirketTedarikcisByTedarikciQueryRequest : IRequest<ListResponse<GetSirketTedarikcisByTedarikciQueryResponse>>
    {
        public long TedarikciId { get; set; }
    }
}