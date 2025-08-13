using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoriById
{
    public class GetKategoriByIdQueryRequest : IRequest<SingleResponse<GetKategoriByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
