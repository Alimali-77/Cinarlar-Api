// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\DeletePozMetrajHesaplama\DeletePozMetrajHesaplamaCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.DeletePozMetrajHesaplama
{
    public class DeletePozMetrajHesaplamaCommandHandler : IRequestHandler<DeletePozMetrajHesaplamaCommandRequest, DeletePozMetrajHesaplamaCommandResponse>
    {
        private readonly IPozMetrajHesaplamaService _pozMetrajHesaplamaService;

        public DeletePozMetrajHesaplamaCommandHandler(IPozMetrajHesaplamaService pozMetrajHesaplamaService)
        {
            _pozMetrajHesaplamaService = pozMetrajHesaplamaService;
        }

        public async Task<DeletePozMetrajHesaplamaCommandResponse> Handle(DeletePozMetrajHesaplamaCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var isSuccess = await _pozMetrajHesaplamaService.DeleteAsync(request.Id, cancellationToken);

                return new DeletePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = isSuccess
                };
            }
            catch (Exception ex)
            {
                return new DeletePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}