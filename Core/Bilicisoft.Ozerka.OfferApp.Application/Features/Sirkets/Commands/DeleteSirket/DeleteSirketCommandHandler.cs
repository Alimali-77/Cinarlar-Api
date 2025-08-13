
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Commands/DeleteSirket/DeleteSirketCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.DeleteSirket
{
    public class DeleteSirketCommandHandler : IRequestHandler<DeleteSirketCommandRequest, SingleResponse<DeleteSirketCommandResponse>>
    {
        private readonly ISirketService _sirketService;

        public DeleteSirketCommandHandler(ISirketService sirketService)
        {
            _sirketService = sirketService;
        }

        public async Task<SingleResponse<DeleteSirketCommandResponse>> Handle(DeleteSirketCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _sirketService.DeleteSirketAsync(request.Id);
            if (!result)
            {
                return new SingleErrorResponse<DeleteSirketCommandResponse>().Fail("Şirket silinemedi.", 400);
            }

            return new SingleSuccessResponse<DeleteSirketCommandResponse>().Success(new() { IsDeleted = true });
        }
    }
}