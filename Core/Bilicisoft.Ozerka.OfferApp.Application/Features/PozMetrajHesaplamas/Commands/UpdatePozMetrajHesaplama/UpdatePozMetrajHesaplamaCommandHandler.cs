// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\UpdatePozMetrajHesaplama\UpdatePozMetrajHesaplamaCommandHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.UpdatePozMetrajHesaplama
{
    public class UpdatePozMetrajHesaplamaCommandHandler : IRequestHandler<UpdatePozMetrajHesaplamaCommandRequest, UpdatePozMetrajHesaplamaCommandResponse>
    {
        private readonly IPozMetrajHesaplamaService _pozMetrajHesaplamaService;
        private readonly IMapper _mapper;

        public UpdatePozMetrajHesaplamaCommandHandler(IPozMetrajHesaplamaService pozMetrajHesaplamaService, IMapper mapper)
        {
            _pozMetrajHesaplamaService = pozMetrajHesaplamaService;
            _mapper = mapper;
        }

        public async Task<UpdatePozMetrajHesaplamaCommandResponse> Handle(UpdatePozMetrajHesaplamaCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var model = _mapper.Map<PozMetrajHesaplamaUpdateModel>(request);
                var isSuccess = await _pozMetrajHesaplamaService.UpdateAsync(model, cancellationToken);

                return new UpdatePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = isSuccess
                };
            }
            catch (Exception ex)
            {
                return new UpdatePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}