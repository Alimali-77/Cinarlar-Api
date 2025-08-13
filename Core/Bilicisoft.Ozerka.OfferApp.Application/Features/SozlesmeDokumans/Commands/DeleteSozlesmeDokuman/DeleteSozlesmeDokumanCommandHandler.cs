using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Commands.DeleteSozlesmeDokuman
{
    public class DeleteSozlesmeDokumanCommandHandler : IRequestHandler<DeleteSozlesmeDokumanCommandRequest, DeleteSozlesmeDokumanCommandResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;

        public DeleteSozlesmeDokumanCommandHandler(ISozlesmeService sozlesmeService)
        {
            _sozlesmeService = sozlesmeService;
        }

        public async Task<DeleteSozlesmeDokumanCommandResponse> Handle(DeleteSozlesmeDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _sozlesmeService.DeleteSozlesmeDokumanAsync(request.Id, cancellationToken);

            return new DeleteSozlesmeDokumanCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}