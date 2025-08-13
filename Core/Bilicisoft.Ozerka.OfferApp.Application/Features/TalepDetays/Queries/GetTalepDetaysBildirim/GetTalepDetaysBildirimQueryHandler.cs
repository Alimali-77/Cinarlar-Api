using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetaysBildirim
{
    public class GetTalepDetaysBildirimQueryHandler : IRequestHandler<GetTalepDetaysBildirimQueryRequest, SingleResponse<GetTalepDetaysBildirimQueryResponse>>
    {
        private readonly ITalepDetayService _talepDetayService;
        private readonly IMapper _mapper;
        public GetTalepDetaysBildirimQueryHandler(ITalepDetayService talepDetayService, IMapper mapper)
        {
            _talepDetayService = talepDetayService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetTalepDetaysBildirimQueryResponse>> Handle(GetTalepDetaysBildirimQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepDetayService.GetTalepDetaysBildirimAsync(cancellationToken);
            return new SingleSuccessResponse<GetTalepDetaysBildirimQueryResponse>().Success(new() { TalepDetays = data.datas, TotalCount = data.totalCount });
        }
    }
}
