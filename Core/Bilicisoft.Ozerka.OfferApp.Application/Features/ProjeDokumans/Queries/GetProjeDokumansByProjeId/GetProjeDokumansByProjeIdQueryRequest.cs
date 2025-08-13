using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Queries.GetProjeDokumansByProjeId
{
    public class GetProjeDokumansByProjeIdQueryRequest : IRequest<GetProjeDokumansByProjeIdQueryResponse>
    {
        public long ProjeId { get; set; }
        public EnumProjeDokumanTuru? DokumanTuru { get; set; }
    }
}