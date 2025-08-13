using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuFilter
{
    public class GetIsGrubuFilterQueryHandler : IRequestHandler<GetIsGrubuFilterQueryRequest, GetIsGrubuFilterQueryResponse>
    {
        private readonly IIsGrubuService _isGrubuService;
        private readonly IMapper _mapper;

        public GetIsGrubuFilterQueryHandler(IIsGrubuService isGrubuService, IMapper mapper)
        {
            _isGrubuService = isGrubuService;
            _mapper = mapper;
        }

        public async Task<GetIsGrubuFilterQueryResponse> Handle(GetIsGrubuFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, datas) = await _isGrubuService.GetFilterAsync(request.Page, request.Size, request.SearchModel, cancellationToken);
            var mappedData = _mapper.Map<List<IsGrubuListVM>>(datas);

            return new GetIsGrubuFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}