using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.CreateProjeYetkiliKisi
{
    public class CreateProjeYetkiliKisiCommandHandler : IRequestHandler<CreateProjeYetkiliKisiCommandRequest, CreateProjeYetkiliKisiCommandResponse>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;

        public CreateProjeYetkiliKisiCommandHandler(IProjeService projeService, IMapper mapper)
        {
            _projeService = projeService;
            _mapper = mapper;
        }

        public async Task<CreateProjeYetkiliKisiCommandResponse> Handle(CreateProjeYetkiliKisiCommandRequest request, CancellationToken cancellationToken)
        {
            var yetkiliKisi = _mapper.Map<ProjeYetkiliKisi>(request);
            var (isSuccess, id) = await _projeService.CreateProjeYetkiliKisiAsync(yetkiliKisi, cancellationToken);

            return new CreateProjeYetkiliKisiCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}