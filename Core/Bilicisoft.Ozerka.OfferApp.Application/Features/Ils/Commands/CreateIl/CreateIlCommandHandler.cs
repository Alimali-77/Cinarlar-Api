using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.CreateIl
{
    public class CreateIlCommandHandler : IRequestHandler<CreateIlCommandRequest, CreateIlCommandResponse>
    {
        private readonly IIlService _ilService;
        private readonly IMapper _mapper;

        public CreateIlCommandHandler(IIlService ilService, IMapper mapper)
        {
            _ilService = ilService;
            _mapper = mapper;
        }

        public async Task<CreateIlCommandResponse> Handle(CreateIlCommandRequest request, CancellationToken cancellationToken)
        {
            var il = _mapper.Map<Il>(request);
            var (isSuccess, id) = await _ilService.CreateAsync(il, cancellationToken);

            return new CreateIlCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}