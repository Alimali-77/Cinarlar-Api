using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.AssignTalepMalzeme
{
    public class AssignTalepMalzemeCommandHandler : IRequestHandler<AssignTalepMalzemeCommandRequest, SingleResponse<AssignTalepMalzemeCommandResponse>>
    {
        private readonly ITalepMalzemeService _talepMalzemeService;
        private readonly IMapper _mapper;
        public AssignTalepMalzemeCommandHandler(
            ITalepMalzemeService talepMalzemeService,
            IMapper mapper)
        {
            _talepMalzemeService = talepMalzemeService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<AssignTalepMalzemeCommandResponse>> Handle(AssignTalepMalzemeCommandRequest request, CancellationToken cancellationToken)
        {
            bool result = await _talepMalzemeService.AssignTalepMalzemesAsync(request.TalepId, request.IsAssign, request.TalepMalzemeIds, request.UserId, cancellationToken);
            return new SingleSuccessResponse<AssignTalepMalzemeCommandResponse>().Success(new() { Result = result });
        }
    }
}
