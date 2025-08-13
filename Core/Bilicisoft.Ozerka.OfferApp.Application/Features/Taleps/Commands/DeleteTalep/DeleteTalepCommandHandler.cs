using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.DeleteTalep
{
    public class DeleteTalepCommandHandler : IRequestHandler<DeleteTalepCommandRequest, SingleResponse<DeleteTalepCommandResponse>>
    {
        private readonly ITalepService _talepService;
        public DeleteTalepCommandHandler(ITalepService talepService)
        {
            _talepService = talepService;
        }
        public async Task<SingleResponse<DeleteTalepCommandResponse>> Handle(DeleteTalepCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepService.DeleteAsync(request.Id, cancellationToken);
            return new SingleSuccessResponse<DeleteTalepCommandResponse>().Success(new() { Result = result });
        }
    }
}
