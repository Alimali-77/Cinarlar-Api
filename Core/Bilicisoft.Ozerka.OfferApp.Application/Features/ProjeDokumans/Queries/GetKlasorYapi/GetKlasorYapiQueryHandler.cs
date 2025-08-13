using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Queries.GetKlasorYapi
{
    public class GetKlasorYapiQueryHandler : IRequestHandler<GetKlasorYapiQueryRequest, GetKlasorYapiQueryResponse>
    {
        private readonly IProjeDokumanService _projeDokumanService;

        public GetKlasorYapiQueryHandler(IProjeDokumanService projeDokumanService)
        {
            _projeDokumanService = projeDokumanService;
        }

        public async Task<GetKlasorYapiQueryResponse> Handle(GetKlasorYapiQueryRequest request, CancellationToken cancellationToken)
        {
            var klasorler = await _projeDokumanService.GetKlasorYapiAsync(request.ProjeId, cancellationToken);

            return new GetKlasorYapiQueryResponse
            {
                Klasorler = klasorler
            };
        }
    }
}