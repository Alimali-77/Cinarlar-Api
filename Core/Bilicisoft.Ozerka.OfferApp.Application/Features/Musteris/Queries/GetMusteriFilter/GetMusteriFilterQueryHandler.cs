using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Musteris;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriFilter
{
    public class GetMusteriFilterQueryHandler : IRequestHandler<GetMusteriFilterQueryRequest, GetMusteriFilterQueryResponse>
    {
        private readonly IMusteriService _musteriService;
        private readonly IMapper _mapper;

        public GetMusteriFilterQueryHandler(IMusteriService musteriService, IMapper mapper)
        {
            _musteriService = musteriService;
            _mapper = mapper;
        }

        public async Task<GetMusteriFilterQueryResponse> Handle(GetMusteriFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, musteris) = await _musteriService.GetFilterAsync(
                request.Page, request.Size, request.Query, cancellationToken);
            var mappedData = _mapper.Map<List<MusteriListVM>>(musteris);
            return new GetMusteriFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}