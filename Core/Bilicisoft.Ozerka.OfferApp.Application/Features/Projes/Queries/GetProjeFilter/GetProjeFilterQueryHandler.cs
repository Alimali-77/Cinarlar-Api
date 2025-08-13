using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeFilter
{
    public class GetProjeFilterQueryHandler : IRequestHandler<GetProjeFilterQueryRequest, GetProjeFilterQueryResponse>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;

        public GetProjeFilterQueryHandler(IProjeService projeService, IMapper mapper)
        {
            _projeService = projeService;
            _mapper = mapper;
        }

        public async Task<GetProjeFilterQueryResponse> Handle(GetProjeFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, projes) = await _projeService.GetFilterAsync(
                request.Page, request.Size, request.Query, request.MusteriId, request.SirketId,
                request.Ulke, request.Il, request.Durum, cancellationToken);

            var mappedData = _mapper.Map<List<ProjeListVM>>(projes);

            return new GetProjeFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}