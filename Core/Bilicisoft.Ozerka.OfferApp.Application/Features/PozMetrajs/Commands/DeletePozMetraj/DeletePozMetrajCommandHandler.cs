// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\DeletePozMetraj\DeletePozMetrajCommandHandler.cs (UPDATED)
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.DeletePozMetraj
{
    public class DeletePozMetrajCommandHandler : IRequestHandler<DeletePozMetrajCommandRequest, DeletePozMetrajCommandResponse>
    {
        private readonly IPozMetrajService _pozMetrajService;

        public DeletePozMetrajCommandHandler(IPozMetrajService pozMetrajService)
        {
            _pozMetrajService = pozMetrajService;
        }

        public async Task<DeletePozMetrajCommandResponse> Handle(DeletePozMetrajCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var isSuccess = await _pozMetrajService.DeletePozMetrajAsync(request.Id, cancellationToken);

                return new DeletePozMetrajCommandResponse
                {
                    IsSuccess = isSuccess
                };
            }
            catch (Exception)
            {
                return new DeletePozMetrajCommandResponse
                {
                    IsSuccess = false
                };
            }
        }
    }
}