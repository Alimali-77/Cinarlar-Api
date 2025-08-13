using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeById
{
    public class GetSantiyeByIdQueryRequest : IRequest<SingleResponse<GetSantiyeByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
