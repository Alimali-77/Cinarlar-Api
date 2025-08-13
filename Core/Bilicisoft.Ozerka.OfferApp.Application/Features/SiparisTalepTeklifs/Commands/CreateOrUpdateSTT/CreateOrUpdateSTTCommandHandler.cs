using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Email;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Commands.CreateOrUpdateSTT
{
    public class CreateOrUpdateSTTCommandHandler : IRequestHandler<CreateOrUpdateSTTCommandRequest, SingleResponse<CreateOrUpdateSTTCommandResponse>>
    {
        private readonly ISiparisTalepTeklifService _siparisTalepTeklifService;
        private readonly IMapper _mapper;
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IEmailService _emailService;
        public CreateOrUpdateSTTCommandHandler(
            IEmailService emailService,
            ITalepTeklifService talepTeklifService,
            ISiparisTalepTeklifService siparisTalepTeklifService,
            IMapper mapper)
        {
            _emailService = emailService;
            _talepTeklifService = talepTeklifService;
            _mapper = mapper;
            _siparisTalepTeklifService = siparisTalepTeklifService;
        }

        public async Task<SingleResponse<CreateOrUpdateSTTCommandResponse>> Handle(CreateOrUpdateSTTCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<SiparisTalepTeklif>(request);
            var data = await _siparisTalepTeklifService.CreateOrUpdateAsync(mapModel,request.IsDurum, cancellationToken);
            // Ödeme Yapıldı Maili !
            //if (request.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.OdemeYapildi)
            //{
            //    // mail at
            //    //var _tedarikciBilgi = await _talepTeklifService.SelectTalepTeklifTedarikciByIdAsync(request.TalepTeklifId, cancellationToken);
            //    //bool result = await _emailService.SendTedarikciOdemeMail(_tedarikciBilgi);
            //}
            return new SingleSuccessResponse<CreateOrUpdateSTTCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
