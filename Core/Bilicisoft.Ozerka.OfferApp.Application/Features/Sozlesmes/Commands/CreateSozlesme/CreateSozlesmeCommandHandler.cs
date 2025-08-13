using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.CreateSozlesme
{
    public class CreateSozlesmeCommandHandler : IRequestHandler<CreateSozlesmeCommandRequest, CreateSozlesmeCommandResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;
        private readonly IMapper _mapper;

        public CreateSozlesmeCommandHandler(ISozlesmeService sozlesmeService, IMapper mapper)
        {
            _sozlesmeService = sozlesmeService;
            _mapper = mapper;
        }

        public async Task<CreateSozlesmeCommandResponse> Handle(CreateSozlesmeCommandRequest request, CancellationToken cancellationToken)
        {
            var sozlesme = _mapper.Map<Sozlesme>(request);
            var (isSuccess, id) = await _sozlesmeService.CreateAsync(sozlesme, cancellationToken);

            return new CreateSozlesmeCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}