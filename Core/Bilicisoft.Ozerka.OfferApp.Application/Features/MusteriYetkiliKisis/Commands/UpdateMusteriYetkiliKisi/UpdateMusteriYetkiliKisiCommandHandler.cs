using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.UpdateMusteriYetkiliKisi
{
    public class UpdateMusteriYetkiliKisiCommandHandler : IRequestHandler<UpdateMusteriYetkiliKisiCommandRequest, UpdateMusteriYetkiliKisiCommandResponse>
    {
        private readonly IMusteriService _musteriService;
        private readonly IMapper _mapper;

        public UpdateMusteriYetkiliKisiCommandHandler(IMusteriService musteriService, IMapper mapper)
        {
            _musteriService = musteriService;
            _mapper = mapper;
        }

        public async Task<UpdateMusteriYetkiliKisiCommandResponse> Handle(UpdateMusteriYetkiliKisiCommandRequest request, CancellationToken cancellationToken)
        {
            var yetkiliKisi = _mapper.Map<MusteriYetkiliKisi>(request);
            var isSuccess = await _musteriService.UpdateMusteriYetkiliKisiAsync(yetkiliKisi, cancellationToken);

            return new UpdateMusteriYetkiliKisiCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
