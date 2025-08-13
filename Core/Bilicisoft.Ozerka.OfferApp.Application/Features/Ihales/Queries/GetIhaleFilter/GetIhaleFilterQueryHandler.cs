using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Queries.GetIhaleFilter
{

    public class GetIhaleFilterQueryHandler : IRequestHandler<GetIhaleFilterQueryRequest, GetIhaleFilterQueryResponse>
    {
        private readonly IIhaleService _ihaleService;
        private readonly IMapper _mapper;

        public GetIhaleFilterQueryHandler(IIhaleService ihaleService, IMapper mapper)
        {
            _ihaleService = ihaleService;
            _mapper = mapper;
        }

        public async Task<GetIhaleFilterQueryResponse> Handle(GetIhaleFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, ihales) = await _ihaleService.GetFilterAsync(
                request.Page, request.Size, request.ProjeId, request.Query,
                request.BaslangicTarihi, request.BitisTarihi, cancellationToken);

            var mappedData = _mapper.Map<List<IhaleListVM>>(ihales);

            return new GetIhaleFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}