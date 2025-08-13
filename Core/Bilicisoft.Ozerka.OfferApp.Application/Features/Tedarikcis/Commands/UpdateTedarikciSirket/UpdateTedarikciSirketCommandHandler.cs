
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Tedarikcis/Commands/UpdateTedarikciSirket/UpdateTedarikciSirketCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.UpdateTedarikciSirket
{
    public class UpdateTedarikciSirketCommandHandler : IRequestHandler<UpdateTedarikciSirketCommandRequest, SingleResponse<UpdateTedarikciSirketCommandResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;

        public UpdateTedarikciSirketCommandHandler(ISirketTedarikciService sirketTedarikciService)
        {
            _sirketTedarikciService = sirketTedarikciService;
        }

        public async Task<SingleResponse<UpdateTedarikciSirketCommandResponse>> Handle(UpdateTedarikciSirketCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _sirketTedarikciService.UpdateBulkAsync(
                request.TedarikciId,
                false, // isSirket = false
                request.SirketIds,
                cancellationToken);

            if (!result)
            {
                return new SingleErrorResponse<UpdateTedarikciSirketCommandResponse>().Fail("Tedarikçi-Şirket ilişkileri güncellenemedi.", 500);
            }

            return new SingleSuccessResponse<UpdateTedarikciSirketCommandResponse>().Success(new() { IsUpdated = true });
        }
    }
}