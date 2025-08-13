using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Commands.RemovePozFromAltYuklenici
{
    public class RemovePozFromAltYukleniciCommandHandler : IRequestHandler<RemovePozFromAltYukleniciCommandRequest, RemovePozFromAltYukleniciCommandResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;

        public RemovePozFromAltYukleniciCommandHandler(IAltYukleniciSozlesmeService altYukleniciService)
        {
            _altYukleniciService = altYukleniciService;
        }

        public async Task<RemovePozFromAltYukleniciCommandResponse> Handle(RemovePozFromAltYukleniciCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _altYukleniciService.RemovePozFromAltYukleniciAsync(
                request.AltYukleniciPozAtamaId, cancellationToken);

            return new RemovePozFromAltYukleniciCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
