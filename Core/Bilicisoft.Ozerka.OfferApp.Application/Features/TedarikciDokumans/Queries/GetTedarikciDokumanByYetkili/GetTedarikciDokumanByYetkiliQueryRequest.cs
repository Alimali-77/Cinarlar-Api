using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanByYetkili
{
    public class GetTedarikciDokumanByYetkiliQueryRequest : IRequest<ListResponse<GetTedarikciDokumanByYetkiliQueryResponse>>
    {
        public long Id { get; set; }
    }
}
