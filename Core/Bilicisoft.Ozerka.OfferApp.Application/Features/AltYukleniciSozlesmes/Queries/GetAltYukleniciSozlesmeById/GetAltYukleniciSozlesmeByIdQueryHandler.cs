using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeById
{
    public class GetAltYukleniciSozlesmeByIdQueryHandler : IRequestHandler<GetAltYukleniciSozlesmeByIdQueryRequest, GetAltYukleniciSozlesmeByIdQueryResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;
        private readonly IMapper _mapper;

        public GetAltYukleniciSozlesmeByIdQueryHandler(IAltYukleniciSozlesmeService altYukleniciService, IMapper mapper)
        {
            _altYukleniciService = altYukleniciService;
            _mapper = mapper;
        }

        public async Task<GetAltYukleniciSozlesmeByIdQueryResponse> Handle(GetAltYukleniciSozlesmeByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var altYukleniciSozlesmeDetail = await _altYukleniciService.GetAltYukleniciSozlesmeDetailAsync(request.Id, cancellationToken);

            return new GetAltYukleniciSozlesmeByIdQueryResponse
            {
                AltYukleniciSozlesme = altYukleniciSozlesmeDetail
            };
        }
    }
}