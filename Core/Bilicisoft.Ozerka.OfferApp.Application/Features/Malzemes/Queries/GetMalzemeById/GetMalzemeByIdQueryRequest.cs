using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeById
{
    public class GetMalzemeByIdQueryRequest : IRequest<SingleResponse<GetMalzemeByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
