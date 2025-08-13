using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTekliTalepFilter;
using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTeklifTalepFilter
{
    public class GetTeklifTalepFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTeklifTalepFilterQueryResponse>>
    {
        public bool IsSelect { get; set; } = false;
        public long TedarikciId { get; set; } = 0;
        public long TalepId { get; set; }
        public long SantiyeId { get; set; } = 0;
        public long DepoId { get; set; } = 0;
    }
}
