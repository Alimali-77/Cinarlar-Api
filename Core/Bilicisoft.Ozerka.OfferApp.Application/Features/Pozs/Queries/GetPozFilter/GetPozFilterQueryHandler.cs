using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozFilter
{
    public class GetPozFilterQueryHandler : IRequestHandler<GetPozFilterQueryRequest, GetPozFilterQueryResponse>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public GetPozFilterQueryHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<GetPozFilterQueryResponse> Handle(GetPozFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var filterModel = new PozFilterModel
            {
                Page = request.Page,
                Size = request.Size,
                PozKitabiId = request.PozKitabiId,
                IsGrubuId = request.IsGrubuId,
                IncludeChildGroups = request.IncludeChildGroups,
                Query = request.Query
            };

            var (totalCount, pozs) = await _pozService.GetFilterAsync(filterModel, cancellationToken);
            var mappedData = _mapper.Map<List<PozListVM>>(pozs);

            return new GetPozFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}