using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoMalzemeById
{
    public class GetDepoMalzemeByIdRequest : IRequest<ListResponse<GetDepoMalzemeByIdResponse>>
    {
        public long DepoId { get; set; }
        public long MalzemeId { get; set; }
    }
}
