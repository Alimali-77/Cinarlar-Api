using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ils;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlFilter
{
    public class GetIlFilterQueryHandler : IRequestHandler<GetIlFilterQueryRequest, GetIlFilterQueryResponse>
    {
        private readonly IIlService _ilService;
        private readonly IMapper _mapper;

        public GetIlFilterQueryHandler(IIlService ilService, IMapper mapper)
        {
            _ilService = ilService;
            _mapper = mapper;
        }

        public async Task<GetIlFilterQueryResponse> Handle(GetIlFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, ils) = await _ilService.GetFilterAsync(
                request.Page, request.Size, request.Query, cancellationToken);
            var mappedData = _mapper.Map<List<IlListVM>>(ils);
            return new GetIlFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}