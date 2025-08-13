using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Email;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Commands.SelectTalepTeklif
{
    public class SelectTalepTeklifCommandHandler : IRequestHandler<SelectTalepTeklifCommandRequest, SingleResponse<SelectTalepTeklifCommandResponse>>
    {
        private readonly IEmailService _emailService;
        private readonly ITalepTeklifService _talepTeklifService;
        public SelectTalepTeklifCommandHandler(
            IEmailService emailService,
            ITalepTeklifService talepTeklifService)
        {
            _emailService = emailService;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<SingleResponse<SelectTalepTeklifCommandResponse>> Handle(SelectTalepTeklifCommandRequest request, CancellationToken cancellationToken)
        {
            TalepTeklifSelectResultVM data = await _talepTeklifService.SelectTalepTeklifByIdAsync(request.Id, request.Aciklamas, cancellationToken);
            bool result = await _emailService.SendTedarikciMailAsync(data);
            return new SingleSuccessResponse<SelectTalepTeklifCommandResponse>().Success(new() { Result = result });
        }
    }
}
