using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Queries.GetProjeDokumansByProjeId
{
    public class GetProjeDokumansByProjeIdQueryHandler : IRequestHandler<GetProjeDokumansByProjeIdQueryRequest, GetProjeDokumansByProjeIdQueryResponse>
    {
        private readonly IProjeDokumanService _projeDokumanService;
        private readonly IMapper _mapper;

        public GetProjeDokumansByProjeIdQueryHandler(IProjeDokumanService projeDokumanService, IMapper mapper)
        {
            _projeDokumanService = projeDokumanService;
            _mapper = mapper;
        }

        public async Task<GetProjeDokumansByProjeIdQueryResponse> Handle(GetProjeDokumansByProjeIdQueryRequest request, CancellationToken cancellationToken)
        {
            var projeDokumans = await _projeDokumanService.GetProjeDokumansAsync(
                request.ProjeId, request.DokumanTuru, cancellationToken);

            var mappedData = _mapper.Map<List<DokumanVM>>(projeDokumans);

            return new GetProjeDokumansByProjeIdQueryResponse
            {
                Dokumanlar = mappedData
            };
        }
    }
}