using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Queries.GetProjeYetkiliKisisByProjeId
{
    public class GetProjeYetkiliKisisByProjeIdQueryRequest : IRequest<List<GetProjeYetkiliKisisByProjeIdQueryResponse>>
    {
        public long ProjeId { get; set; }
    }
}