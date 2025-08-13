using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Commands.CreateAltYukleniciSozlesme
{
    public class CreateAltYukleniciSozlesmeCommandHandler : IRequestHandler<CreateAltYukleniciSozlesmeCommandRequest, CreateAltYukleniciSozlesmeCommandResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;
        private readonly IMapper _mapper;

        public CreateAltYukleniciSozlesmeCommandHandler(IAltYukleniciSozlesmeService altYukleniciService, IMapper mapper)
        {
            _altYukleniciService = altYukleniciService;
            _mapper = mapper;
        }

        public async Task<CreateAltYukleniciSozlesmeCommandResponse> Handle(CreateAltYukleniciSozlesmeCommandRequest request, CancellationToken cancellationToken)
        {
            var altYukleniciSozlesme = _mapper.Map<AltYukleniciSozlesme>(request);
            var (isSuccess, id) = await _altYukleniciService.CreateAsync(altYukleniciSozlesme, cancellationToken);

            return new CreateAltYukleniciSozlesmeCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}