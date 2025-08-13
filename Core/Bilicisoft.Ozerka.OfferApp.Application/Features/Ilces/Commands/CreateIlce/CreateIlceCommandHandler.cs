using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.CreateIlce
{
    public class CreateIlceCommandHandler : IRequestHandler<CreateIlceCommandRequest, CreateIlceCommandResponse>
    {
        private readonly IIlceService _ilceService;
        private readonly IMapper _mapper;

        public CreateIlceCommandHandler(IIlceService ilceService, IMapper mapper)
        {
            _ilceService = ilceService;
            _mapper = mapper;
        }

        public async Task<CreateIlceCommandResponse> Handle(CreateIlceCommandRequest request, CancellationToken cancellationToken)
        {
            var ilce = _mapper.Map<Ilce>(request);
            var (isSuccess, id) = await _ilceService.CreateAsync(ilce, cancellationToken);

            return new CreateIlceCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}