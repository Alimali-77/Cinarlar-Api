using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Commands.AssignPozToAltYuklenici
{
    public class AssignPozToAltYukleniciCommandHandler : IRequestHandler<AssignPozToAltYukleniciCommandRequest, AssignPozToAltYukleniciCommandResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;

        public AssignPozToAltYukleniciCommandHandler(IAltYukleniciSozlesmeService altYukleniciService)
        {
            _altYukleniciService = altYukleniciService;
        }

        public async Task<AssignPozToAltYukleniciCommandResponse> Handle(AssignPozToAltYukleniciCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _altYukleniciService.AssignPozToAltYukleniciAsync(
                request.AltYukleniciSozlesmeId, request.PozMetrajIds, cancellationToken);

            return new AssignPozToAltYukleniciCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
