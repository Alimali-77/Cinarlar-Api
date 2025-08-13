using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.UpdateIlce
{
    public class UpdateIlceCommandHandler : IRequestHandler<UpdateIlceCommandRequest, UpdateIlceCommandResponse>
    {
        private readonly IIlceService _ilceService;
        private readonly IMapper _mapper;

        public UpdateIlceCommandHandler(IIlceService ilceService, IMapper mapper)
        {
            _ilceService = ilceService;
            _mapper = mapper;
        }

        public async Task<UpdateIlceCommandResponse> Handle(UpdateIlceCommandRequest request, CancellationToken cancellationToken)
        {
            var ilce = _mapper.Map<Ilce>(request);
            var isSuccess = await _ilceService.UpdateAsync(ilce, cancellationToken);

            return new UpdateIlceCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}