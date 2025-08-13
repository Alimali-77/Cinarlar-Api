using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Commands.DeleteTedarikciKisi
{
    public class DeleteTedarikciKisiCommandHandler : IRequestHandler<DeleteTedarikciKisiCommandRequest, SingleResponse<DeleteTedarikciKisiCommandResponse>>
    {
        private readonly ITedarikciKisiService _tedarikciKisiService;
        public DeleteTedarikciKisiCommandHandler(ITedarikciKisiService tedarikciKisiService)
        {
            _tedarikciKisiService = tedarikciKisiService;
        }

        public async Task<SingleResponse<DeleteTedarikciKisiCommandResponse>> Handle(DeleteTedarikciKisiCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _tedarikciKisiService.DeleteAsync(request.Id);
            return new SingleSuccessResponse<DeleteTedarikciKisiCommandResponse>().Success(new() { Result = result });
        }
    }
}
