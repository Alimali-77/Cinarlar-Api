using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.DeleteDigerGider
{

    public class DeleteDigerGiderCommandHandler : IRequestHandler<DeleteDigerGiderCommandRequest, DeleteDigerGiderCommandResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;

        public DeleteDigerGiderCommandHandler(IYaklasikMaliyetService yaklasikMaliyetService)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
        }

        public async Task<DeleteDigerGiderCommandResponse> Handle(DeleteDigerGiderCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _yaklasikMaliyetService.DeleteDigerGiderAsync(request.Id, cancellationToken);

            return new DeleteDigerGiderCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
