using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozById
{
    public class GetPozByIdQueryRequest : IRequest<GetPozByIdQueryResponse>
    {
        public long Id { get; set; }
    }
}
