using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriById
{
    public class GetMusteriByIdQueryHandler : IRequestHandler<GetMusteriByIdQueryRequest, GetMusteriByIdQueryResponse>
    {
        private readonly IMusteriService _musteriService;
        private readonly IMapper _mapper;

        public GetMusteriByIdQueryHandler(IMusteriService musteriService, IMapper mapper)
        {
            _musteriService = musteriService;
            _mapper = mapper;
        }

        public async Task<GetMusteriByIdQueryResponse> Handle(GetMusteriByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var musteri = await _musteriService.GetByIdAsync(request.Id, cancellationToken);
            return _mapper.Map<GetMusteriByIdQueryResponse>(musteri);
        }
    }
}