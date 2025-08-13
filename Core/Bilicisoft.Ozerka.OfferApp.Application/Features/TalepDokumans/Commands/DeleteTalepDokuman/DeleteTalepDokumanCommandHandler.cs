using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Commands.DeleteTalepDokuman
{
    public class DeleteTalepDokumanCommandHandler : IRequestHandler<DeleteTalepDokumanCommandRequest, SingleResponse<DeleteTalepDokumanCommandResponse>>
    {
        private readonly ITalepDokumanService _talepDokumanService;
        public DeleteTalepDokumanCommandHandler(ITalepDokumanService talepDokumanService)
        {
            _talepDokumanService = talepDokumanService;
        }

        public async Task<SingleResponse<DeleteTalepDokumanCommandResponse>> Handle(DeleteTalepDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepDokumanService.DeleteAsync(request.Id, cancellationToken);
            return new SingleSuccessResponse<DeleteTalepDokumanCommandResponse>().Success(new() { Result = result });
        }
    }
}
