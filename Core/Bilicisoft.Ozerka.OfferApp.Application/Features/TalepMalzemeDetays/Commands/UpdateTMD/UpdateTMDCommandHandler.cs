using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Commands
{
    public class UpdateTMDCommandHandler : IRequestHandler<UpdateTMDCommandRequest, SingleResponse<UpdateTMDCommandResponse>>
    {
        private readonly ITalepMalzemeDetayService _talepMalzemeDetayService;
        public UpdateTMDCommandHandler(
            ITalepMalzemeDetayService talepMalzemeDetayService)
        {
            _talepMalzemeDetayService = talepMalzemeDetayService;
        }

        public async Task<SingleResponse<UpdateTMDCommandResponse>> Handle(UpdateTMDCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepMalzemeDetayService.UpdateAsync(request.Id, request.GelenMiktar, request.SiparisId, cancellationToken);
            return new SingleSuccessResponse<UpdateTMDCommandResponse>().Success(new() { Result = result });
        }
    }
}
