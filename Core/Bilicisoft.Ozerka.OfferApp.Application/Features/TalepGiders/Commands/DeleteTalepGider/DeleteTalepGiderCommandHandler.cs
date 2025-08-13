using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Commands.DeleteTalepGider
{
    public class DeleteTalepGiderCommandHandler : IRequestHandler<DeleteTalepGiderCommandRequest, SingleResponse<DeleteTalepGiderCommandResponse>>
    {
        private readonly ITalepGiderService _talepGiderService;
        private readonly IMapper _mapper;
        public DeleteTalepGiderCommandHandler(
            ITalepGiderService talepGiderService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepGiderService = talepGiderService;
        }

        public async Task<SingleResponse<DeleteTalepGiderCommandResponse>> Handle(DeleteTalepGiderCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepGiderService.DeleteAsync(request.Id, cancellationToken);
            return new SingleSuccessResponse<DeleteTalepGiderCommandResponse>().Success(new() { Result = result });
        }
    }
}
