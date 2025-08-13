using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.UploadProjeDokuman
{
    public class UploadProjeDokumanCommandHandler : IRequestHandler<UploadProjeDokumanCommandRequest, UploadProjeDokumanCommandResponse>
    {
        private readonly IProjeDokumanService _projeDokumanService;

        public UploadProjeDokumanCommandHandler(IProjeDokumanService projeDokumanService)
        {
            _projeDokumanService = projeDokumanService;
        }

        public async Task<UploadProjeDokumanCommandResponse> Handle(UploadProjeDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            var (isSuccess, id) = await _projeDokumanService.UploadProjeDokumanAsync(
                request.ProjeId, request.File, request.DokumanTuru, request.KlasorYolu, cancellationToken);

            return new UploadProjeDokumanCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}