using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.DeleteIl
{
    public class DeleteIlCommandHandler : IRequestHandler<DeleteIlCommandRequest, DeleteIlCommandResponse>
    {
        private readonly IIlService _ilService;

        public DeleteIlCommandHandler(IIlService ilService)
        {
            _ilService = ilService;
        }

        public async Task<DeleteIlCommandResponse> Handle(DeleteIlCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _ilService.DeleteAsync(request.Id, cancellationToken);

            return new DeleteIlCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}