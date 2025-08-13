using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeById
{
    public class GetSozlesmeByIdQueryHandler : IRequestHandler<GetSozlesmeByIdQueryRequest, GetSozlesmeByIdQueryResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;
        private readonly IMapper _mapper;

        public GetSozlesmeByIdQueryHandler(ISozlesmeService sozlesmeService, IMapper mapper)
        {
            _sozlesmeService = sozlesmeService;
            _mapper = mapper;
        }

        public async Task<GetSozlesmeByIdQueryResponse> Handle(GetSozlesmeByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var sozlesme = await _sozlesmeService.GetByIdAsync(request.Id, cancellationToken);
            var dokumanlar = await _sozlesmeService.GetSozlesmeDokumansAsync(request.Id, cancellationToken);

            var sozlesmeDetail = _mapper.Map<SozlesmeDetailVM>(sozlesme);
            sozlesmeDetail.Dokumanlar = _mapper.Map<List<SozlesmeDokumanVM>>(dokumanlar);

            return new GetSozlesmeByIdQueryResponse
            {
                Sozlesme = sozlesmeDetail
            };
        }
    }
}