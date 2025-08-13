// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\CreatePozMetrajHesaplama\CreatePozMetrajHesaplamaCommandHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.CreatePozMetrajHesaplama
{
    public class CreatePozMetrajHesaplamaCommandHandler : IRequestHandler<CreatePozMetrajHesaplamaCommandRequest, CreatePozMetrajHesaplamaCommandResponse>
    {
        private readonly IPozMetrajHesaplamaService _pozMetrajHesaplamaService;
        private readonly IMapper _mapper;

        public CreatePozMetrajHesaplamaCommandHandler(IPozMetrajHesaplamaService pozMetrajHesaplamaService, IMapper mapper)
        {
            _pozMetrajHesaplamaService = pozMetrajHesaplamaService;
            _mapper = mapper;
        }

        public async Task<CreatePozMetrajHesaplamaCommandResponse> Handle(CreatePozMetrajHesaplamaCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<PozMetrajHesaplamaCreateModel>(request);
                var (isSuccess, id) = await _pozMetrajHesaplamaService.CreateAsync(model, cancellationToken);

                return new CreatePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = isSuccess,
                    Id = id
                };
            }
            catch (Exception ex)
            {
                return new CreatePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}