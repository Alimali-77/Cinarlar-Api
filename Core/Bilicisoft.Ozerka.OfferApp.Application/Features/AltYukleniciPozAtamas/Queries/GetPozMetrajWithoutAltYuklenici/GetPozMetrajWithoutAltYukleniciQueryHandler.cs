using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Queries.GetPozMetrajWithoutAltYuklenici
{
    public class GetPozMetrajWithoutAltYukleniciQueryHandler : IRequestHandler<GetPozMetrajWithoutAltYukleniciQueryRequest, GetPozMetrajWithoutAltYukleniciQueryResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;
        private readonly IMapper _mapper;

        public GetPozMetrajWithoutAltYukleniciQueryHandler(IAltYukleniciSozlesmeService altYukleniciService, IMapper mapper)
        {
            _altYukleniciService = altYukleniciService;
            _mapper = mapper;
        }

        public async Task<GetPozMetrajWithoutAltYukleniciQueryResponse> Handle(GetPozMetrajWithoutAltYukleniciQueryRequest request, CancellationToken cancellationToken)
        {
            var pozMetrajlar = await _altYukleniciService.GetPozMetrajWithoutAltYukleniciAsync(request.ProjeId, cancellationToken);
            var mappedData = _mapper.Map<List<PozMetrajWithoutAltYukleniciVM>>(pozMetrajlar);

            return new GetPozMetrajWithoutAltYukleniciQueryResponse
            {
                PozMetrajlar = mappedData
            };
        }
    }
}
