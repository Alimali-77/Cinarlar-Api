// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\YaklasikMaliyets\Queries\GetYaklasikMaliyetById\GetYaklasikMaliyetByIdQueryHandler.cs (FIXED)
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetById
{
    public class GetYaklasikMaliyetByIdQueryHandler : IRequestHandler<GetYaklasikMaliyetByIdQueryRequest, GetYaklasikMaliyetByIdQueryResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;
        private readonly IPozMetrajService _pozMetrajService; 
        private readonly IMapper _mapper;

        public GetYaklasikMaliyetByIdQueryHandler(
            IYaklasikMaliyetService yaklasikMaliyetService,
            IPozMetrajService pozMetrajService, 
            IMapper mapper)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
            _pozMetrajService = pozMetrajService;
            _mapper = mapper;
        }

        public async Task<GetYaklasikMaliyetByIdQueryResponse> Handle(GetYaklasikMaliyetByIdQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var yaklasikMaliyet = await _yaklasikMaliyetService.GetByIdAsync(request.Id, cancellationToken);

                if (yaklasikMaliyet == null)
                {
                    return new GetYaklasikMaliyetByIdQueryResponse
                    {
                        YaklasikMaliyet = null
                    };
                }

                //  Use IPozMetrajService with correct filter model
                var pozMetrajFilterModel = new PozMetrajFilterModel
                {
                    YaklasikMaliyetId = request.Id,
                    IsGrubuId = null,
                    IncludeChildGroups = false,
                    Mahal = "",
                    IsSatinalmaGonderildi = null
                };

                // Use _pozMetrajService instead of _yaklasikMaliyetService
                var pozMetrajEntities = await _pozMetrajService.GetPozMetrajsAsync(pozMetrajFilterModel, cancellationToken);
                var digerGiderler = await _yaklasikMaliyetService.GetDigerGidersAsync(request.Id, null, cancellationToken);

                var detail = _mapper.Map<YaklasikMaliyetDetailVM>(yaklasikMaliyet);

                //  Map PozMetraj entities to VMs
                detail.PozMetrajlar = pozMetrajEntities != null ?
                    _mapper.Map<List<PozMetrajVM>>(pozMetrajEntities) :
                    new List<PozMetrajVM>();

                detail.DigerGiderler = digerGiderler != null ?
                    _mapper.Map<List<DigerGiderVM>>(digerGiderler) :
                    new List<DigerGiderVM>();

                return new GetYaklasikMaliyetByIdQueryResponse
                {
                    YaklasikMaliyet = detail
                };
            }
            catch (Exception)
            {
                return new GetYaklasikMaliyetByIdQueryResponse
                {
                    YaklasikMaliyet = null
                };
            }
        }
    }
}