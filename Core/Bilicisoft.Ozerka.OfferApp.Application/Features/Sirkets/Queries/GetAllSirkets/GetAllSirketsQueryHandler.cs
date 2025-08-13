
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Queries/GetAllSirkets/GetAllSirketsQueryHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAllSirkets
{
    public class GetAllSirketsQueryHandler : IRequestHandler<GetAllSirketsQueryRequest, PagedResponse<GetAllSirketsQueryResponse>>
    {
        private readonly ISirketService _sirketService;
        private readonly IMapper _mapper;

        public GetAllSirketsQueryHandler(ISirketService sirketService, IMapper mapper)
        {
            _sirketService = sirketService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetAllSirketsQueryResponse>> Handle(GetAllSirketsQueryRequest request, CancellationToken cancellationToken)
        {
            var (data, totalCount) = await _sirketService.GetAllSirketsAsync(
                request.Keyword,
                request.Page,
                request.Size,
                request.TedarikciId,
                cancellationToken);

            var mappedData = _mapper.Map<List<GetAllSirketsQueryResponse>>(data);

            // Add TedarikciCount to each SirketListVM
            for (int i = 0; i < data.Count; i++)
            {
                mappedData[i].TedarikciCount = data[i].SirketTedarikcis?.Count ?? 0;
            }

            return new PagedSuccessResponse<GetAllSirketsQueryResponse>().Success(mappedData, request.Page, request.Size, totalCount);
        }
    }
}
