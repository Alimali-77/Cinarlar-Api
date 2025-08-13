using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeFilter
{

    public class GetSozlesmeFilterQueryHandler : IRequestHandler<GetSozlesmeFilterQueryRequest, GetSozlesmeFilterQueryResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;
        private readonly IMapper _mapper;

        public GetSozlesmeFilterQueryHandler(ISozlesmeService sozlesmeService, IMapper mapper)
        {
            _sozlesmeService = sozlesmeService;
            _mapper = mapper;
        }

        public async Task<GetSozlesmeFilterQueryResponse> Handle(GetSozlesmeFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, sozlesmes) = await _sozlesmeService.GetFilterAsync(
                request.Page, request.Size, request.ProjeId, request.Query,
                request.SirketId, request.TaserconId, cancellationToken);

            var mappedData = _mapper.Map<List<SozlesmeListVM>>(sozlesmes);

            return new GetSozlesmeFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}