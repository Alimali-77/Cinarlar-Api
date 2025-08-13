using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Commands.DeleteTedarikciSube
{
    public class DeleteTedarikciSubeCommandHandler : IRequestHandler<DeleteTedarikciSubeCommandRequest, SingleResponse<DeleteTedarikciSubeCommandResponse>>
    {
        private readonly ITedarikciSubeService _tedarikciSubeService;
        public DeleteTedarikciSubeCommandHandler(
            ITedarikciSubeService tedarikciSubeService)
        {
            _tedarikciSubeService = tedarikciSubeService;
        }

        public async Task<SingleResponse<DeleteTedarikciSubeCommandResponse>> Handle(DeleteTedarikciSubeCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _tedarikciSubeService.DeleteAsync(request.Id);
            return new SingleSuccessResponse<DeleteTedarikciSubeCommandResponse>().Success(new() { Result = result });
        }
    }
}
