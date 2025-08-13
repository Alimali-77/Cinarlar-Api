using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Commands.UploadIhaleDokuman
{

    public class UploadIhaleDokumanCommandHandler : IRequestHandler<UploadIhaleDokumanCommandRequest, UploadIhaleDokumanCommandResponse>
    {
        private readonly IIhaleService _ihaleService;

        public UploadIhaleDokumanCommandHandler(IIhaleService ihaleService)
        {
            _ihaleService = ihaleService;
        }

        public async Task<UploadIhaleDokumanCommandResponse> Handle(UploadIhaleDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            var (isSuccess, id) = await _ihaleService.UploadIhaleDokumanAsync(
                request.IhaleId, request.File, request.DokumanTuru, cancellationToken);

            return new UploadIhaleDokumanCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}