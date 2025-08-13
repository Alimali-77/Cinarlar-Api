using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Commands.UploadSozlesmeDokuman
{

    public class UploadSozlesmeDokumanCommandHandler : IRequestHandler<UploadSozlesmeDokumanCommandRequest, UploadSozlesmeDokumanCommandResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;

        public UploadSozlesmeDokumanCommandHandler(ISozlesmeService sozlesmeService)
        {
            _sozlesmeService = sozlesmeService;
        }

        public async Task<UploadSozlesmeDokumanCommandResponse> Handle(UploadSozlesmeDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            var (isSuccess, id) = await _sozlesmeService.UploadSozlesmeDokumanAsync(
                request.SozlesmeId, request.File, request.DokumanTuru, cancellationToken);

            return new UploadSozlesmeDokumanCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}