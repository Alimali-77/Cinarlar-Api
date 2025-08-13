using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeById
{
    public class GetProjeByIdQueryRequest : IRequest<GetProjeByIdQueryResponse>
    {
        public long Id { get; set; }
    }
}