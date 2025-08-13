using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciById
{
    public class GetTedarikciByIdQueryRequest : IRequest<SingleResponse<GetTedarikciByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}