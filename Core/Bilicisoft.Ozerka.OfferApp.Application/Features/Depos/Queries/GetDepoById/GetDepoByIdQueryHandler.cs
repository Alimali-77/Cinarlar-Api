using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoById
{
    public class GetDepoByIdQueryHandler : IRequestHandler<GetDepoByIdQueryRequest, SingleResponse<GetDepoByIdQueryResponse>>
    {
        private readonly IDepoService _depoService;
        private readonly IMapper _mapper;
        public GetDepoByIdQueryHandler(IDepoService depoService, IMapper mapper)
        {
            _depoService = depoService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetDepoByIdQueryResponse>> Handle(GetDepoByIdQueryRequest request, CancellationToken cancellationToken)
        {
            Depo data = await _depoService.GetByIdAsync(request.Id, cancellationToken);
            var _sirkets = data.DepoSirkets.Select(s => s.Id).ToList();
            var _sirketsDropdown = data.DepoSirkets.Select(s => new SirketListDropdownVM { Id = s.Sirket.Id, Ad = $"{s.Sirket.Ad}" }).ToList();
            GetDepoByIdQueryResponse mapData = _mapper.Map<GetDepoByIdQueryResponse>(data);
            mapData.Sirkets = _sirkets;
            mapData.SirketsDropdown = _sirketsDropdown;
            return new SingleSuccessResponse<GetDepoByIdQueryResponse>().Success(mapData);
        }
    }
}
