using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Queries.GetDigerGidersByYaklasikMaliyetId
{
    public class GetDigerGidersByYaklasikMaliyetIdQueryHandler : IRequestHandler<GetDigerGidersByYaklasikMaliyetIdQueryRequest, GetDigerGidersByYaklasikMaliyetIdQueryResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;
        private readonly IMapper _mapper;

        public GetDigerGidersByYaklasikMaliyetIdQueryHandler(IYaklasikMaliyetService yaklasikMaliyetService, IMapper mapper)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
            _mapper = mapper;
        }

        public async Task<GetDigerGidersByYaklasikMaliyetIdQueryResponse> Handle(GetDigerGidersByYaklasikMaliyetIdQueryRequest request, CancellationToken cancellationToken)
        {
            var digerGiderler = await _yaklasikMaliyetService.GetDigerGidersAsync(
                request.YaklasikMaliyetId, request.GiderTuru ?? default, cancellationToken);

            var mappedData = _mapper.Map<List<DigerGiderVM>>(digerGiderler);

            return new GetDigerGidersByYaklasikMaliyetIdQueryResponse
            {
                DigerGiderler = mappedData
            };
        }
    }
}