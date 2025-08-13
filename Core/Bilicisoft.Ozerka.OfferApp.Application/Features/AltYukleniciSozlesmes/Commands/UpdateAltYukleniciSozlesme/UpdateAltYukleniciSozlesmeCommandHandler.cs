using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Commands.UpdateAltYukleniciSozlesme
{
    public class UpdateAltYukleniciSozlesmeCommandHandler : IRequestHandler<UpdateAltYukleniciSozlesmeCommandRequest, UpdateAltYukleniciSozlesmeCommandResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;
        private readonly IMapper _mapper;

        public UpdateAltYukleniciSozlesmeCommandHandler(IAltYukleniciSozlesmeService altYukleniciService, IMapper mapper)
        {
            _altYukleniciService = altYukleniciService;
            _mapper = mapper;
        }

        public async Task<UpdateAltYukleniciSozlesmeCommandResponse> Handle(UpdateAltYukleniciSozlesmeCommandRequest request, CancellationToken cancellationToken)
        {
            var altYukleniciSozlesme = _mapper.Map<AltYukleniciSozlesme>(request);
            var isSuccess = await _altYukleniciService.UpdateAsync(altYukleniciSozlesme, cancellationToken);

            return new UpdateAltYukleniciSozlesmeCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}