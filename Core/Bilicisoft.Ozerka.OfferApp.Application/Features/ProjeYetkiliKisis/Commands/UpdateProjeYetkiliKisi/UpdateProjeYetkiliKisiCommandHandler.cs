using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.UpdateProjeYetkiliKisi
{
    public class UpdateProjeYetkiliKisiCommandHandler : IRequestHandler<UpdateProjeYetkiliKisiCommandRequest, UpdateProjeYetkiliKisiCommandResponse>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;

        public UpdateProjeYetkiliKisiCommandHandler(IProjeService projeService, IMapper mapper)
        {
            _projeService = projeService;
            _mapper = mapper;
        }

        public async Task<UpdateProjeYetkiliKisiCommandResponse> Handle(UpdateProjeYetkiliKisiCommandRequest request, CancellationToken cancellationToken)
        {
            var yetkiliKisi = _mapper.Map<ProjeYetkiliKisi>(request);
            var isSuccess = await _projeService.UpdateProjeYetkiliKisiAsync(yetkiliKisi, cancellationToken);

            return new UpdateProjeYetkiliKisiCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}