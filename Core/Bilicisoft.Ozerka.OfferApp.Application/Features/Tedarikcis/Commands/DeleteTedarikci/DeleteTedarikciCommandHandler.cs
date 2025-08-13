using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.DeleteTedarikci
{
    public class DeleteTedarikciCommandHandler : IRequestHandler<DeleteTedarikciCommandRequest, SingleResponse<DeleteTedarikciCommandResponse>>
    {
        private readonly ITedarikciService _tedarikciService;

        public DeleteTedarikciCommandHandler(ITedarikciService tedarikciService)
        {
            _tedarikciService = tedarikciService;
        }

        public async Task<SingleResponse<DeleteTedarikciCommandResponse>> Handle(DeleteTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _tedarikciService.DeleteAsync(request.Id);

            return new SingleSuccessResponse<DeleteTedarikciCommandResponse>().Success(new() { Result = result });
        }
    }
}