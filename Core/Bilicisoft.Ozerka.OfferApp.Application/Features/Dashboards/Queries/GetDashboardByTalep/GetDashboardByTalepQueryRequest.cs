using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Dashboards.Queries.GetDashboardByTalep
{
    public class GetDashboardByTalepQueryRequest : IRequest<SingleResponse<GetDashboardByTalepQueryResponse>>
    {
    }
}
