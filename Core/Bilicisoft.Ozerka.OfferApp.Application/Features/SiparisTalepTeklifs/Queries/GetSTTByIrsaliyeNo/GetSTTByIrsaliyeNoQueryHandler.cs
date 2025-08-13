using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTByIrsaliyeNo
{
    public class GetSTTByIrsaliyeNoQueryHandler : IRequestHandler<GetSTTByIrsaliyeNoQueryRequest, SingleResponse<GetSTTByIrsaliyeNoQueryResponse>>
    {
        private readonly ISiparisTalepTeklifService _siparisTalepTeklifService;
        private readonly IMapper _mapper;
        public GetSTTByIrsaliyeNoQueryHandler(
            ISiparisTalepTeklifService siparisTalepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _siparisTalepTeklifService = siparisTalepTeklifService;
        }

        public async Task<SingleResponse<GetSTTByIrsaliyeNoQueryResponse>> Handle(GetSTTByIrsaliyeNoQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _siparisTalepTeklifService.GetByIrsaliyeNoAsync(request.IrsaliyeNo,request.TalepTeklifId, cancellationToken);
            var mapData = _mapper.Map<GetSTTByIrsaliyeNoQueryResponse>(data);
            return new SingleSuccessResponse<GetSTTByIrsaliyeNoQueryResponse>().Success(mapData);
        }
    }
}
