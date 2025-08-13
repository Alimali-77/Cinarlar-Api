using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeApprovalPending
{
    public class GetProjeApprovalPendingQueryResponse
    {
        public List<ProjeApprovalPendingVM> Projes { get; set; }
    }
}