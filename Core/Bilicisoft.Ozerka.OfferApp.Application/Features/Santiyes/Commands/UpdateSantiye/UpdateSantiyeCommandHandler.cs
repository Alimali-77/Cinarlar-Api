using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.UpdateSantiye
{
    public class UpdateSantiyeCommandHandler : IRequestHandler<UpdateSantiyeCommandRequest, SingleResponse<UpdateSantiyeCommandResponse>>
    {
        private readonly ISantiyeService _santiyeService;
        private readonly IMapper _mapper;
        public UpdateSantiyeCommandHandler(ISantiyeService santiyeService, IMapper mapper)
        {
            _mapper = mapper;
            _santiyeService = santiyeService;
        }

        public async Task<SingleResponse<UpdateSantiyeCommandResponse>> Handle(UpdateSantiyeCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<Santiye>(request);
            bool result = await _santiyeService.UpdateAsync(mapModel, request.Sirkets, request.Idares, request.Users, cancellationToken);
            return new SingleSuccessResponse<UpdateSantiyeCommandResponse>().Success(new() { Result = result });
        }
    }
}
