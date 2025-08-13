using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeFilter
{
    public class GetAltYukleniciSozlesmeFilterQueryRequest : IRequest<GetAltYukleniciSozlesmeFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long? SozlesmeId { get; set; }
        public string Query { get; set; }
        public long? TedarikciId { get; set; }
        public bool? IsAktif { get; set; }
    }
}