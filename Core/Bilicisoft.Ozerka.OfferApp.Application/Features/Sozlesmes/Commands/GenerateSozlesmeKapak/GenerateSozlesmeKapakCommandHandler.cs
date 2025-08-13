using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.GenerateSozlesmeKapak
{

    public class GenerateSozlesmeKapakCommandHandler : IRequestHandler<GenerateSozlesmeKapakCommandRequest, GenerateSozlesmeKapakCommandResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;

        public GenerateSozlesmeKapakCommandHandler(ISozlesmeService sozlesmeService)
        {
            _sozlesmeService = sozlesmeService;
        }

        public async Task<GenerateSozlesmeKapakCommandResponse> Handle(GenerateSozlesmeKapakCommandRequest request, CancellationToken cancellationToken)
        {
            var kapakBytes = await _sozlesmeService.GenerateSozlesmeKapakAsync(request.SozlesmeId, cancellationToken);

            return new GenerateSozlesmeKapakCommandResponse
            {
                IsSuccess = kapakBytes != null && kapakBytes.Length > 0,
                KapakBytes = kapakBytes
            };
        }
    }
}