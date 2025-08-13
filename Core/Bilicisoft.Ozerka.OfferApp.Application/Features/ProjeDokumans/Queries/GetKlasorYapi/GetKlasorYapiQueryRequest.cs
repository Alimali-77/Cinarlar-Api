using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Queries.GetKlasorYapi
{
    public class GetKlasorYapiQueryRequest : IRequest<GetKlasorYapiQueryResponse>
    {
        public long ProjeId { get; set; }
    }
}