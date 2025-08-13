using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.DeleteKategori
{
    public class DeleteKategoriCommandHandler : IRequestHandler<DeleteKategoriCommandRequest, SingleResponse<DeleteKategoriCommandResponse>>
    {
        private readonly IKategoriService _kategoriService;
        public DeleteKategoriCommandHandler(IKategoriService kategoriService)
        {
            _kategoriService = kategoriService;
        }

        public async Task<SingleResponse<DeleteKategoriCommandResponse>> Handle(DeleteKategoriCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _kategoriService.DeleteAsync(request.Id, cancellationToken);
            return new SingleSuccessResponse<DeleteKategoriCommandResponse>().Success(new() { Result = result });
        }
    }
}
