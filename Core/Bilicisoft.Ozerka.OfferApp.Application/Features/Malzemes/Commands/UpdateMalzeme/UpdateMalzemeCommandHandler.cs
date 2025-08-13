using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.UpdateMalzeme
{
    public class UpdateMalzemeCommandHandler : IRequestHandler<UpdateMalzemeCommandRequest, SingleResponse<UpdateMalzemeCommandResponse>>
    {
        private readonly IMalzemeService _malzemeService;
        private readonly IMapper _mapper;
        public UpdateMalzemeCommandHandler(IMalzemeService malzemeService, IMapper mapper)
        {
            _malzemeService = malzemeService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateMalzemeCommandResponse>> Handle(UpdateMalzemeCommandRequest request, CancellationToken cancellationToken)
        {
            Malzeme malzeme = _mapper.Map<Malzeme>(request);
            bool result = await _malzemeService.UpdateAsync(malzeme, cancellationToken);
            return new SingleSuccessResponse<UpdateMalzemeCommandResponse>().Success(new() { Result = result });
        }
    }
}
