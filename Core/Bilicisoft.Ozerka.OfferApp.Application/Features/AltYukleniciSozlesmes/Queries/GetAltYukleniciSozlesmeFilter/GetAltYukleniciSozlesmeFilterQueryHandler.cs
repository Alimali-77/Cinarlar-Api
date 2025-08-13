using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeFilter
{
    public class GetAltYukleniciSozlesmeFilterQueryHandler : IRequestHandler<GetAltYukleniciSozlesmeFilterQueryRequest, GetAltYukleniciSozlesmeFilterQueryResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;
        private readonly IMapper _mapper;

        public GetAltYukleniciSozlesmeFilterQueryHandler(IAltYukleniciSozlesmeService altYukleniciService, IMapper mapper)
        {
            _altYukleniciService = altYukleniciService;
            _mapper = mapper;
        }

        public async Task<GetAltYukleniciSozlesmeFilterQueryResponse> Handle(GetAltYukleniciSozlesmeFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var (totalCount, altYukleniciSozlesmes) = await _altYukleniciService.GetFilterAsync(
                request.Page, request.Size, request.SozlesmeId, request.Query,
                request.TedarikciId, request.IsAktif, cancellationToken);

            var mappedData = _mapper.Map<List<AltYukleniciSozlesmeListVM>>(altYukleniciSozlesmes);

            return new GetAltYukleniciSozlesmeFilterQueryResponse
            {
                TotalCount = totalCount,
                Datas = mappedData
            };
        }
    }
}