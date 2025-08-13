using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.CreateDigerGider
{
    public class CreateDigerGiderCommandHandler : IRequestHandler<CreateDigerGiderCommandRequest, CreateDigerGiderCommandResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;
        private readonly IMapper _mapper;

        public CreateDigerGiderCommandHandler(IYaklasikMaliyetService yaklasikMaliyetService, IMapper mapper)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
            _mapper = mapper;
        }

        public async Task<CreateDigerGiderCommandResponse> Handle(CreateDigerGiderCommandRequest request, CancellationToken cancellationToken)
        {
            var digerGider = _mapper.Map<DigerGider>(request);
            var (isSuccess, id) = await _yaklasikMaliyetService.CreateDigerGiderAsync(digerGider, cancellationToken);

            return new CreateDigerGiderCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}