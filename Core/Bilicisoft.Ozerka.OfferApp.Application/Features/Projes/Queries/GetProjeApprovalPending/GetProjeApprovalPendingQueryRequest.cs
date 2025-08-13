using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeApprovalPending
{
    public class GetProjeApprovalPendingQueryRequest : IRequest<GetProjeApprovalPendingQueryResponse>
    {
        public long UserId { get; set; }
        public EnumProjeOnayTuru OnayTuru { get; set; }
    }
}