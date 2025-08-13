using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareById
{
    public class GetIdareByIdQueryRequest : IRequest<SingleResponse<GetIdareByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
