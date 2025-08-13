using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Commands.UpdateTedarikciDokumans
{
    public class UpdateTedarikciDokumansCommandHandler : IRequestHandler<UpdateTedarikciDokumansCommandRequest, SingleResponse<UpdateTedarikciDokumansCommandResponse>>
    {
        private readonly ITedarikciDokumanService _tedarikciDokumanService;
        public UpdateTedarikciDokumansCommandHandler(ITedarikciDokumanService tedarikciDokumanService)
        {
            _tedarikciDokumanService = tedarikciDokumanService;
        }

        public async Task<SingleResponse<UpdateTedarikciDokumansCommandResponse>> Handle(UpdateTedarikciDokumansCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _tedarikciDokumanService.UpdateAsync(request.Id, request.YetkiliIds);
            return new SingleSuccessResponse<UpdateTedarikciDokumansCommandResponse>().Success(new() { Result = result });
        }
    }
}
