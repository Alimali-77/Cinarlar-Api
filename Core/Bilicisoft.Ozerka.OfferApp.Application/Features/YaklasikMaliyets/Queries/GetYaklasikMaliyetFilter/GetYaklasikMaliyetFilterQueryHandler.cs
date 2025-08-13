using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetFilter
{
    public class GetYaklasikMaliyetFilterQueryHandler : IRequestHandler<GetYaklasikMaliyetFilterQueryRequest, GetYaklasikMaliyetFilterQueryResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;
        private readonly IMapper _mapper;

        public GetYaklasikMaliyetFilterQueryHandler(IYaklasikMaliyetService yaklasikMaliyetService, IMapper mapper)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
            _mapper = mapper;
        }

        public async Task<GetYaklasikMaliyetFilterQueryResponse> Handle(GetYaklasikMaliyetFilterQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // Validate page/size
                if (request.Page <= 0) request.Page = 1;
                if (request.Size <= 0) request.Size = 10;

                var (totalCount, maliyetler) = await _yaklasikMaliyetService.GetFilterAsync(
                    request.Page, request.Size, request.ProjeId, request.Query, cancellationToken);

                var mappedData = maliyetler != null ?
                    _mapper.Map<List<YaklasikMaliyetListVM>>(maliyetler) :
                    new List<YaklasikMaliyetListVM>();

                return new GetYaklasikMaliyetFilterQueryResponse
                {
                    TotalCount = totalCount,
                    Datas = mappedData
                };
            }
            catch (Exception)
            {
                return new GetYaklasikMaliyetFilterQueryResponse
                {
                    TotalCount = 0,
                    Datas = new List<YaklasikMaliyetListVM>()
                };
            }
        }
    }
}