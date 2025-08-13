using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.CreateMusteriYetkiliKisi
{
    public class CreateMusteriYetkiliKisiCommandHandler : IRequestHandler<CreateMusteriYetkiliKisiCommandRequest, CreateMusteriYetkiliKisiCommandResponse>
    {
        private readonly IMusteriService _musteriService;
        private readonly IMapper _mapper;

        public CreateMusteriYetkiliKisiCommandHandler(IMusteriService musteriService, IMapper mapper)
        {
            _musteriService = musteriService;
            _mapper = mapper;
        }

        public async Task<CreateMusteriYetkiliKisiCommandResponse> Handle(CreateMusteriYetkiliKisiCommandRequest request, CancellationToken cancellationToken)
        {
            var yetkiliKisi = _mapper.Map<MusteriYetkiliKisi>(request);
            var (isSuccess, id) = await _musteriService.CreateMusteriYetkiliKisiAsync(yetkiliKisi, cancellationToken);

            return new CreateMusteriYetkiliKisiCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}
