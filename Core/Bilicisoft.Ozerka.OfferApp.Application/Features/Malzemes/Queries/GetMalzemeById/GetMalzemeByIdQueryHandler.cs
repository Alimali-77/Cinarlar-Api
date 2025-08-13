using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeById
{
    public class GetMalzemeByIdQueryHandler : IRequestHandler<GetMalzemeByIdQueryRequest, SingleResponse<GetMalzemeByIdQueryResponse>>
    {
        private readonly IMalzemeService _malzemeService;
        private readonly IMapper _mapper;
        public GetMalzemeByIdQueryHandler(IMalzemeService malzemeService, IMapper mapper)
        {
            _malzemeService = malzemeService;
            _mapper = mapper;
        }
        public async Task<SingleResponse<GetMalzemeByIdQueryResponse>> Handle(GetMalzemeByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _malzemeService.GetByIdAsync(request.Id, cancellationToken);
            GetMalzemeByIdQueryResponse mapData = _mapper.Map<GetMalzemeByIdQueryResponse>(data.malzeme);
            mapData.UstKategoriId = data.ustKategoriId;

            // Set SirketAd if Sirket is not null
            if (data.malzeme.Sirket != null)
            {
                mapData.SirketAd = data.malzeme.Sirket.Ad;
            }

            return new SingleSuccessResponse<GetMalzemeByIdQueryResponse>().Success(mapData);
        }
    }
}