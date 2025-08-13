using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ilces;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlceFilter
{
    public class GetIlceFilterQueryHandler : IRequestHandler<GetIlceFilterQueryRequest, GetIlceFilterQueryResponse>
    {
        private readonly IIlceService _ilceService;
        private readonly IMapper _mapper;

        public GetIlceFilterQueryHandler(IIlceService ilceService, IMapper mapper)
        {
            _ilceService = ilceService;
            _mapper = mapper;
        }

        public async Task<GetIlceFilterQueryResponse> Handle(GetIlceFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, ilces) = await _ilceService.GetFilterAsync(
                request.Page, request.Size, request.Query, request.SehirId, cancellationToken);
            var mappedData = _mapper.Map<List<IlceListVM>>(ilces);
            return new GetIlceFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}