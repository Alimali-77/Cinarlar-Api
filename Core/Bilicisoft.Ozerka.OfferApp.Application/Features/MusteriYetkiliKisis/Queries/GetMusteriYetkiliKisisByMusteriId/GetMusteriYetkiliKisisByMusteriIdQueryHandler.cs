using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Queries.GetMusteriYetkiliKisisByMusteriId
{
    public class GetMusteriYetkiliKisisByMusteriIdQueryHandler : IRequestHandler<GetMusteriYetkiliKisisByMusteriIdQueryRequest, List<GetMusteriYetkiliKisisByMusteriIdQueryResponse>>
    {
        private readonly IMusteriService _musteriService;
        private readonly IMapper _mapper;

        public GetMusteriYetkiliKisisByMusteriIdQueryHandler(IMusteriService musteriService, IMapper mapper)
        {
            _musteriService = musteriService;
            _mapper = mapper;
        }

        public async Task<List<GetMusteriYetkiliKisisByMusteriIdQueryResponse>> Handle(GetMusteriYetkiliKisisByMusteriIdQueryRequest request, CancellationToken cancellationToken)
        {
            var yetkiliKisis = await _musteriService.GetMusteriYetkiliKisisAsync(request.MusteriId, cancellationToken);
            return _mapper.Map<List<GetMusteriYetkiliKisisByMusteriIdQueryResponse>>(yetkiliKisis);
        }
    }
}