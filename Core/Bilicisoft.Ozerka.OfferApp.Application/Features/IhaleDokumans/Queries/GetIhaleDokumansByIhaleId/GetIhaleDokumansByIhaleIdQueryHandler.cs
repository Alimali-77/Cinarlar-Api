using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Queries.GetIhaleDokumansByIhaleId
{
    public class GetIhaleDokumansByIhaleIdQueryHandler : IRequestHandler<GetIhaleDokumansByIhaleIdQueryRequest, GetIhaleDokumansByIhaleIdQueryResponse>
    {
        private readonly IIhaleService _ihaleService;
        private readonly IMapper _mapper;

        public GetIhaleDokumansByIhaleIdQueryHandler(IIhaleService ihaleService, IMapper mapper)
        {
            _ihaleService = ihaleService;
            _mapper = mapper;
        }

        public async Task<GetIhaleDokumansByIhaleIdQueryResponse> Handle(GetIhaleDokumansByIhaleIdQueryRequest request, CancellationToken cancellationToken)
        {
            var dokumanlar = await _ihaleService.GetIhaleDokumansAsync(request.IhaleId, cancellationToken);
            var mappedData = _mapper.Map<List<IhaleDokumanVM>>(dokumanlar);

            return new GetIhaleDokumansByIhaleIdQueryResponse
            {
                Dokumanlar = mappedData
            };
        }
    }
}
