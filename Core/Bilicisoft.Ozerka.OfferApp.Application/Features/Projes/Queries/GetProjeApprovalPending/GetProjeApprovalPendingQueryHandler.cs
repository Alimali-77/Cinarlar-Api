using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeApprovalPending
{

    public class GetProjeApprovalPendingQueryHandler : IRequestHandler<GetProjeApprovalPendingQueryRequest, GetProjeApprovalPendingQueryResponse>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;

        public GetProjeApprovalPendingQueryHandler(IProjeService projeService, IMapper mapper)
        {
            _projeService = projeService;
            _mapper = mapper;
        }

        public async Task<GetProjeApprovalPendingQueryResponse> Handle(GetProjeApprovalPendingQueryRequest request, CancellationToken cancellationToken)
        {
            var projes = await _projeService.GetProjeApprovalPendingAsync(
                request.UserId, request.OnayTuru, cancellationToken);

            return new GetProjeApprovalPendingQueryResponse
            {
                Projes = _mapper.Map<List<ProjeApprovalPendingVM>>(projes)
            };
        }
    }
}