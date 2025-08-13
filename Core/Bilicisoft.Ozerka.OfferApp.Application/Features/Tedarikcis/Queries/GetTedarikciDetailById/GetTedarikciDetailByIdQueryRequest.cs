using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciDetailById
{
    public class GetTedarikciDetailByIdQueryRequest : IRequest<SingleResponse<GetTedarikciDetailByIdQueryResponse>>
    {
        public long TedarikciId { get; set; }
    }
}
