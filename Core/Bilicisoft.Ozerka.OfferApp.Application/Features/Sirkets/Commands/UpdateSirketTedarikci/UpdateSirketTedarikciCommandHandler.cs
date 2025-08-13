using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.UpdateSirketTedarikci
{
    public class UpdateSirketTedarikciCommandHandler : IRequestHandler<UpdateSirketTedarikciCommandRequest, SingleResponse<UpdateSirketTedarikciCommandResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;

        public UpdateSirketTedarikciCommandHandler(ISirketTedarikciService sirketTedarikciService)
        {
            _sirketTedarikciService = sirketTedarikciService;
        }

        public async Task<SingleResponse<UpdateSirketTedarikciCommandResponse>> Handle(UpdateSirketTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _sirketTedarikciService.UpdateBulkAsync(
                request.SirketId,
                true, // isSirket = true
                request.TedarikciIds,
                cancellationToken);

            if (!result)
            {
                return new SingleErrorResponse<UpdateSirketTedarikciCommandResponse>().Fail("Şirket-Tedarikci ilişkileri güncellenemedi.", 500);
            }

            return new SingleSuccessResponse<UpdateSirketTedarikciCommandResponse>().Success(new() { IsUpdated = true });
        }
    }
}