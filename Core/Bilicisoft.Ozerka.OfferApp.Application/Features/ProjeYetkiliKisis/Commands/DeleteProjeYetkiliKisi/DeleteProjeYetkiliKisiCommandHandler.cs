using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.DeleteProjeYetkiliKisi
{
    public class DeleteProjeYetkiliKisiCommandHandler : IRequestHandler<DeleteProjeYetkiliKisiCommandRequest, DeleteProjeYetkiliKisiCommandResponse>
    {
        private readonly IProjeService _projeService;

        public DeleteProjeYetkiliKisiCommandHandler(IProjeService projeService)
        {
            _projeService = projeService;
        }

        public async Task<DeleteProjeYetkiliKisiCommandResponse> Handle(DeleteProjeYetkiliKisiCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _projeService.DeleteProjeYetkiliKisiAsync(request.Id, cancellationToken);

            return new DeleteProjeYetkiliKisiCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}