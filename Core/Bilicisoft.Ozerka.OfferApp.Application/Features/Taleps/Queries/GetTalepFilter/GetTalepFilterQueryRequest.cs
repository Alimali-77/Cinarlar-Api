using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepFilter
{
    public class GetTalepFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTalepFilterQueryResponse>>
    {
        public bool IsTeklif { get; set; } = false;
        public TalepsSearchModel? Model { get; set; }
    }
}
