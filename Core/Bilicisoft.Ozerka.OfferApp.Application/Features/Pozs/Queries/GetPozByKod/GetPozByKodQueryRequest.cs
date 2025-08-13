using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozByKod
{
    public class GetPozByKodQueryRequest : IRequest<GetPozByKodQueryResponse>
    {
        public string PozNo { get; set; } = "";
        public long? PozKitabiId { get; set; }
    }
}