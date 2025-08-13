using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Queries.GetIhaleById
{
    public class GetIhaleByIdQueryHandler : IRequestHandler<GetIhaleByIdQueryRequest, GetIhaleByIdQueryResponse>
    {
        private readonly IIhaleService _ihaleService;
        private readonly IMapper _mapper;

        public GetIhaleByIdQueryHandler(IIhaleService ihaleService, IMapper mapper)
        {
            _ihaleService = ihaleService;
            _mapper = mapper;
        }

        public async Task<GetIhaleByIdQueryResponse> Handle(GetIhaleByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var ihale = await _ihaleService.GetByIdAsync(request.Id, cancellationToken);

            if (ihale == null)
            {
                return new GetIhaleByIdQueryResponse
                {
                    Ihale = null
                };
            }

            var dokumanlar = await _ihaleService.GetIhaleDokumansAsync(request.Id, cancellationToken);

            var ihaleDetail = _mapper.Map<IhaleDetailVM>(ihale);
            ihaleDetail.Dokumanlar = dokumanlar != null
                ? _mapper.Map<List<IhaleDokumanVM>>(dokumanlar)
                : new List<IhaleDokumanVM>();

            return new GetIhaleByIdQueryResponse
            {
                Ihale = ihaleDetail
            };
        }
    }
}