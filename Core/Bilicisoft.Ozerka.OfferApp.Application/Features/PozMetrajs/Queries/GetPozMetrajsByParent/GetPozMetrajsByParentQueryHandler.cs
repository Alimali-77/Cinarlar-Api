// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Queries\GetPozMetrajsByParent\GetPozMetrajsByParentQueryHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajsByParent
{
    public class GetPozMetrajsByParentQueryHandler : IRequestHandler<GetPozMetrajsByParentQueryRequest, GetPozMetrajsByParentQueryResponse>
    {
        private readonly IPozMetrajService _pozMetrajService;
        private readonly IMapper _mapper;
        private readonly ILogger<GetPozMetrajsByParentQueryHandler> _logger;

        public GetPozMetrajsByParentQueryHandler(IPozMetrajService pozMetrajService, IMapper mapper, ILogger<GetPozMetrajsByParentQueryHandler> logger)
        {
            _pozMetrajService = pozMetrajService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<GetPozMetrajsByParentQueryResponse> Handle(GetPozMetrajsByParentQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var filterModel = new PozMetrajFilterModel
                {
                    EnumPozMetrajTuru = request.EnumPozMetrajTuru,
                    YaklasikMaliyetId = request.YaklasikMaliyetId,
                    AltYukleniciSozlesmeId = request.AltYukleniciSozlesmeId,
                    IsGrubuId = request.IsGrubuId,
                    IncludeChildGroups = request.IncludeChildGroups,
                    Mahal = request.Mahal,
                    IsSatinalmaGonderildi = request.IsSatinalmaGonderildi
                };

                var pozMetrajlar = await _pozMetrajService.GetPozMetrajsAsync(filterModel, cancellationToken);

                if (pozMetrajlar == null || !pozMetrajlar.Any())
                {
                    return new GetPozMetrajsByParentQueryResponse
                    {
                        PozMetrajlar = new List<PozMetrajVM>(),
                        IsSuccess = true
                    };
                }

                var mappedData = _mapper.Map<List<PozMetrajVM>>(pozMetrajlar);

                return new GetPozMetrajsByParentQueryResponse
                {
                    PozMetrajlar = mappedData,
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PozMetraj by parent");
                return new GetPozMetrajsByParentQueryResponse
                {
                    PozMetrajlar = new List<PozMetrajVM>(),
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}