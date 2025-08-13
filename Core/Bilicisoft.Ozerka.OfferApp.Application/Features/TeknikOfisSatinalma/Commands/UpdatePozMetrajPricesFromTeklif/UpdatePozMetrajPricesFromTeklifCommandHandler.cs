using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Commands.UpdatePozMetrajPricesFromTeklif
{
    public class UpdatePozMetrajPricesFromTeklifCommandHandler : IRequestHandler<UpdatePozMetrajPricesFromTeklifCommandRequest, UpdatePozMetrajPricesFromTeklifCommandResponse>
    {
        private readonly ITeknikOfisSatinalmaService _teknikOfisSatinalmaService;

        public UpdatePozMetrajPricesFromTeklifCommandHandler(ITeknikOfisSatinalmaService teknikOfisSatinalmaService)
        {
            _teknikOfisSatinalmaService = teknikOfisSatinalmaService;
        }

        public async Task<UpdatePozMetrajPricesFromTeklifCommandResponse> Handle(UpdatePozMetrajPricesFromTeklifCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _teknikOfisSatinalmaService.UpdatePozMetrajPricesFromTeklifAsync(
                request.TalepTeklifId, cancellationToken);

            return new UpdatePozMetrajPricesFromTeklifCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
