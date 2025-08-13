using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.DeleteMusteriYetkiliKisi
{
    public class DeleteMusteriYetkiliKisiCommandHandler : IRequestHandler<DeleteMusteriYetkiliKisiCommandRequest, DeleteMusteriYetkiliKisiCommandResponse>
    {
        private readonly IMusteriService _musteriService;

        public DeleteMusteriYetkiliKisiCommandHandler(IMusteriService musteriService)
        {
            _musteriService = musteriService;
        }

        public async Task<DeleteMusteriYetkiliKisiCommandResponse> Handle(DeleteMusteriYetkiliKisiCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _musteriService.DeleteMusteriYetkiliKisiAsync(request.Id, cancellationToken);

            return new DeleteMusteriYetkiliKisiCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}