// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Queries/GetSirketDropdown/GetSirketDropdownQueryHandler.cs

using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketDropdown
{
    public class GetSirketDropdownQueryHandler
        : IRequestHandler<GetSirketDropdownQueryRequest, ListResponse<GetSirketDropdownQueryResponse>>
    {
        private readonly ISirketService _sirketService;
        private readonly IMapper _mapper;

        public GetSirketDropdownQueryHandler(ISirketService sirketService, IMapper mapper)
        {
            _sirketService = sirketService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetSirketDropdownQueryResponse>> Handle(
            GetSirketDropdownQueryRequest request,
            CancellationToken cancellationToken)
        {
            List<SirketListDropdownVM> datas = await _sirketService.GetSirketsByDropdownAsync(cancellationToken);
            List<GetSirketDropdownQueryResponse> mapDatas = _mapper.Map<List<GetSirketDropdownQueryResponse>>(datas);

            return new ListSuccessResponse<GetSirketDropdownQueryResponse>().Success(mapDatas);
        }
    }
}
