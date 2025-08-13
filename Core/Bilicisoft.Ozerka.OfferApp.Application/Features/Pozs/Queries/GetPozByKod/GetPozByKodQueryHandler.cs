using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozById;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozByKod
{
    public class GetPozByKodQueryHandler : IRequestHandler<GetPozByKodQueryRequest, GetPozByKodQueryResponse>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public GetPozByKodQueryHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<GetPozByKodQueryResponse> Handle(GetPozByKodQueryRequest request, CancellationToken cancellationToken)
        {
            var poz = await _pozService.GetByKodAsync(request.PozNo, request.PozKitabiId, cancellationToken);

            if (poz == null)
            {
                return new GetPozByKodQueryResponse
                {
                    Poz = null,
                    IsFound = false,
                    Message = "Belirtilen kod ile poz bulunamadı."
                };
            }

            var mappedData = _mapper.Map<PozListVM>(poz);

            return new GetPozByKodQueryResponse
            {
                Poz = mappedData,
                IsFound = true,
                Message = "Poz başarıyla bulundu."
            };
        }
    }
}