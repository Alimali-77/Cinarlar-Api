using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.DeleteTalepMalzeme
{
    public class DeleteTalepMalzemeCommandHandler : IRequestHandler<DeleteTalepMalzemeCommandRequest, SingleResponse<DeleteTalepMalzemeCommandResponse>>
    {
        private readonly ITalepMalzemeService _talepMalzemeService;
        public DeleteTalepMalzemeCommandHandler(ITalepMalzemeService talepMalzemeService)
        {
            _talepMalzemeService = talepMalzemeService;
        }

        public async Task<SingleResponse<DeleteTalepMalzemeCommandResponse>> Handle(DeleteTalepMalzemeCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepMalzemeService.DeleteAsync(request.Id, cancellationToken);
            return new SingleSuccessResponse<DeleteTalepMalzemeCommandResponse>().Success(new() { Result = result });
        }
    }
}
