using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Queries.GetPozMetrajTaleps
{
    public class GetPozMetrajTalepsQueryRequest : IRequest<GetPozMetrajTalepsQueryResponse>
    {
        public long TalepId { get; set; }
    }
}