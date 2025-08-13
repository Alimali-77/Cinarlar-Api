using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CheckTalep
{
    public class CheckTalepCommandHandler : IRequestHandler<CheckTalepCommandRequest, SingleResponse<CheckTalepCommandResponse>>
    {
        private readonly ITalepService _talepService;
        public CheckTalepCommandHandler(ITalepService talepService)
        {
            _talepService = talepService;
        }

        public async Task<SingleResponse<CheckTalepCommandResponse>> Handle(CheckTalepCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepService.CheckTalepAsync(request.TalepId, request.EnumTalepDurum, request.Aciklama, cancellationToken);
            return new SingleSuccessResponse<CheckTalepCommandResponse>().Success(new() { Result = result });
        }
    }
}
