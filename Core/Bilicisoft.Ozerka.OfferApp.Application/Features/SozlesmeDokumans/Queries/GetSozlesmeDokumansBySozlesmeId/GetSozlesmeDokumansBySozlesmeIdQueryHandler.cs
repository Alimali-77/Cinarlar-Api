using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Queries.GetSozlesmeDokumansBySozlesmeId
{
    public class GetSozlesmeDokumansBySozlesmeIdQueryHandler : IRequestHandler<GetSozlesmeDokumansBySozlesmeIdQueryRequest, GetSozlesmeDokumansBySozlesmeIdQueryResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;
        private readonly IMapper _mapper;

        public GetSozlesmeDokumansBySozlesmeIdQueryHandler(ISozlesmeService sozlesmeService, IMapper mapper)
        {
            _sozlesmeService = sozlesmeService;
            _mapper = mapper;
        }

        public async Task<GetSozlesmeDokumansBySozlesmeIdQueryResponse> Handle(GetSozlesmeDokumansBySozlesmeIdQueryRequest request, CancellationToken cancellationToken)
        {
            var dokumanlar = await _sozlesmeService.GetSozlesmeDokumansAsync(request.SozlesmeId, cancellationToken);
            var mappedData = _mapper.Map<List<SozlesmeDokumanVM>>(dokumanlar);

            return new GetSozlesmeDokumansBySozlesmeIdQueryResponse
            {
                Dokumanlar = mappedData
            };
        }
    }
}