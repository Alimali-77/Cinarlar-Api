using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozFilter
{
    public class GetPozFilterQueryRequest : IRequest<GetPozFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long? PozKitabiId { get; set; }
        public long? IsGrubuId { get; set; }
        public bool IncludeChildGroups { get; set; } = false;
        public string Query { get; set; } = "";
    }
}