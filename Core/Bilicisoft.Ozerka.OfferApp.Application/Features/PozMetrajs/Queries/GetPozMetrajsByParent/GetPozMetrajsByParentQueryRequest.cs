// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Queries\GetPozMetrajsByParent\GetPozMetrajsByParentQueryRequest.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajsByParent
{
    public class GetPozMetrajsByParentQueryRequest : IRequest<GetPozMetrajsByParentQueryResponse>
    {
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; }
        public long? YaklasikMaliyetId { get; set; }
        public long? AltYukleniciSozlesmeId { get; set; }
        public long? IsGrubuId { get; set; }
        public bool IncludeChildGroups { get; set; } = false;
        public string Mahal { get; set; } = "";
        public bool? IsSatinalmaGonderildi { get; set; }
    }
}