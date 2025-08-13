// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Queries\GetPozMetrajsByYaklasikMaliyetId\GetPozMetrajsByYaklasikMaliyetIdQueryHandler.cs (UPDATED)
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajsByYaklasikMaliyetId
{
    public class GetPozMetrajsByYaklasikMaliyetIdQueryHandler : IRequestHandler<GetPozMetrajsByYaklasikMaliyetIdQueryRequest, GetPozMetrajsByYaklasikMaliyetIdQueryResponse>
    {
        private readonly IPozMetrajService _pozMetrajService;
        private readonly IMapper _mapper;

        public GetPozMetrajsByYaklasikMaliyetIdQueryHandler(IPozMetrajService pozMetrajService, IMapper mapper)
        {
            _pozMetrajService = pozMetrajService;
            _mapper = mapper;
        }

        public async Task<GetPozMetrajsByYaklasikMaliyetIdQueryResponse> Handle(GetPozMetrajsByYaklasikMaliyetIdQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var filterModel = new PozMetrajFilterModel
                {
                    YaklasikMaliyetId = request.YaklasikMaliyetId,
                    IsGrubuId = request.IsGrubuId,
                    IncludeChildGroups = request.IncludeChildGroups,
                    Mahal = request.Mahal,
                    IsSatinalmaGonderildi = request.IsSatinalmaGonderildi
                };

                var pozMetrajlar = await _pozMetrajService.GetPozMetrajsAsync(filterModel, cancellationToken);

                if (pozMetrajlar == null || !pozMetrajlar.Any())
                {
                    return new GetPozMetrajsByYaklasikMaliyetIdQueryResponse
                    {
                        pozMetrajlar = new List<PozMetrajVM>()
                    };
                }

                var mappedData = _mapper.Map<List<PozMetrajVM>>(pozMetrajlar);

                return new GetPozMetrajsByYaklasikMaliyetIdQueryResponse
                {
                    pozMetrajlar = mappedData
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Handler exception: {ex.Message}");
                return new GetPozMetrajsByYaklasikMaliyetIdQueryResponse
                {
                    pozMetrajlar = new List<PozMetrajVM>()
                };
            }
        }
    }
}