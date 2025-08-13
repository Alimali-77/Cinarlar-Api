using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetays.Commands.UpdateRangeTMD
{
    public class UpdateRangeTMDCommandHandler : IRequestHandler<UpdateRangeTMDCommandRequest, SingleResponse<UpdateRangeTMDCommandResponse>>
    {
        private readonly ITalepMalzemeDetayService _talepMalzemeDetayService;
        public UpdateRangeTMDCommandHandler(ITalepMalzemeDetayService talepMalzemeDetayService)
        {
            _talepMalzemeDetayService = talepMalzemeDetayService;
        }

        public async Task<SingleResponse<UpdateRangeTMDCommandResponse>> Handle(UpdateRangeTMDCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepMalzemeDetayService.UpdateRangeAsync(request.OldIds, request.Ids, cancellationToken);
            return new SingleSuccessResponse<UpdateRangeTMDCommandResponse>().Success(new() { Result = result });
        }
    }
}
