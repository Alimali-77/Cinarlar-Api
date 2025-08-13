using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.CreateSantiye
{
    public class CreateSantiyeCommandHandler : IRequestHandler<CreateSantiyeCommandRequest, SingleResponse<CreateSantiyeCommandResponse>>
    {
        private readonly ISantiyeService _santiyeService;
        private readonly IMapper _mapper;
        public CreateSantiyeCommandHandler(ISantiyeService santiyeService, IMapper mapper)
        {
            _santiyeService = santiyeService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<CreateSantiyeCommandResponse>> Handle(CreateSantiyeCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<Santiye>(request);
            var result = await _santiyeService.CreateAsync(mapModel, request.Sirkets, request.Idares, request.Users, cancellationToken);
            return new SingleSuccessResponse<CreateSantiyeCommandResponse>().Success(new() { Id = result.id, Result = result.result });
        }
    }
}
