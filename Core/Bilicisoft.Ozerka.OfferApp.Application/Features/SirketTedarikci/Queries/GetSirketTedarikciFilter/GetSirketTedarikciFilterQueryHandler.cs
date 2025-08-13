
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/SirketTedarikcis/Queries/GetSirketTedarikciFilter/GetSirketTedarikciFilterQueryHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciFilter
{
    public class GetSirketTedarikciFilterQueryHandler : IRequestHandler<GetSirketTedarikciFilterQueryRequest, PagedResponse<GetSirketTedarikciFilterQueryResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IMapper _mapper;

        public GetSirketTedarikciFilterQueryHandler(ISirketTedarikciService sirketTedarikciService, IMapper mapper)
        {
            _sirketTedarikciService = sirketTedarikciService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetSirketTedarikciFilterQueryResponse>> Handle(GetSirketTedarikciFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, datas) = await _sirketTedarikciService.GetFilterAsync(
                request.Page,
                request.Size,
                request.SirketId,
                request.TedarikciId,
                cancellationToken);

            var mappedData = _mapper.Map<List<GetSirketTedarikciFilterQueryResponse>>(datas);

            return new PagedSuccessResponse<GetSirketTedarikciFilterQueryResponse>().Success(mappedData, request.Page, request.Size, totalCount);
        }
    }
}