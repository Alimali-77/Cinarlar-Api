using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Queries.GetAltYukleniciPozAtamasByAltYukleniciSozlesmeId
{
    public class GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryHandler : IRequestHandler<GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryRequest, GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;
        private readonly IMapper _mapper;

        public GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryHandler(IAltYukleniciSozlesmeService altYukleniciService, IMapper mapper)
        {
            _altYukleniciService = altYukleniciService;
            _mapper = mapper;
        }

        public async Task<GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryResponse> Handle(GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryRequest request, CancellationToken cancellationToken)
        {
            var pozAtamalar = await _altYukleniciService.GetAltYukleniciPozAtamasAsync(request.AltYukleniciSozlesmeId, cancellationToken);
            var mappedData = _mapper.Map<List<AltYukleniciPozAtamaListVM>>(pozAtamalar);

            return new GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryResponse
            {
                PozAtamalar = mappedData
            };
        }
    }
}
