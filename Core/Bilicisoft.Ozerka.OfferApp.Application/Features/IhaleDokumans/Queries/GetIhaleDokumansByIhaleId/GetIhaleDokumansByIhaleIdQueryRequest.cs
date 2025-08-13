using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Queries.GetIhaleDokumansByIhaleId
{
    public class GetIhaleDokumansByIhaleIdQueryRequest : IRequest<GetIhaleDokumansByIhaleIdQueryResponse>
    {
        public long IhaleId { get; set; }
    }
}
