using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajsByYaklasikMaliyetId
{
    public class GetPozMetrajsByYaklasikMaliyetIdQueryRequest : IRequest<GetPozMetrajsByYaklasikMaliyetIdQueryResponse>
    {
        public long YaklasikMaliyetId { get; set; }
        public long? IsGrubuId { get; set; }
        public bool IncludeChildGroups { get; set; } = false;
        public string Mahal { get; set; } = "";
        public bool? IsSatinalmaGonderildi { get; set; }
    }
}