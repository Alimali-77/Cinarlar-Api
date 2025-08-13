using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.CreateMalzeme
{
    public class CreateMalzemeCommandHandler : IRequestHandler<CreateMalzemeCommandRequest, SingleResponse<CreateMalzemeCommandResponse>>
    {
        private readonly IMalzemeService _malzemeService;
        private readonly IMapper _mapper;
        public CreateMalzemeCommandHandler(IMalzemeService malzemeService, IMapper mapper)
        {
            _malzemeService = malzemeService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<CreateMalzemeCommandResponse>> Handle(CreateMalzemeCommandRequest request, CancellationToken cancellationToken)
        {
            Malzeme malzeme = _mapper.Map<Malzeme>(request);
            var result = await _malzemeService.CreateAsync(malzeme, cancellationToken);
            return new SingleSuccessResponse<CreateMalzemeCommandResponse>().Success(new() { Id = result.id, Result = result.result });
        }
    }
}
