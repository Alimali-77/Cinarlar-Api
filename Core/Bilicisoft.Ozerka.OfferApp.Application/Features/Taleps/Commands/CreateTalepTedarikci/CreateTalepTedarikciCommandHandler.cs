using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Email;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CreateTalepTedarikci
{
    public class CreateTalepTedarikciCommandHandler : IRequestHandler<CreateTalepTedarikciCommandRequest, SingleResponse<CreateTalepTedarikciCommandResponse>>
    {
        private readonly ITalepService _talepService; // talep teklif oluşturma
        private readonly ITedarikciService _tedarikciService; // tedarikçileri listeleme
        private readonly IEmailService _emailService; // email göndermek için
        public CreateTalepTedarikciCommandHandler(
            IEmailService emailService,
            ITalepService talepService,
            ITedarikciService tedarikciService)
        {
            _emailService = emailService;
            _talepService = talepService;
            _tedarikciService = tedarikciService;
        }

        public async Task<SingleResponse<CreateTalepTedarikciCommandResponse>> Handle(CreateTalepTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var _tedarikcis = await _tedarikciService.GetTedarikcisByIdsAsync(request.Tedarikcis); // Seçili olan tedarikçiler
            string _aciklama = "Tedarikçilere e-mail gönderildi. ";
            foreach (var item in _tedarikcis)
            {
                var _email = request.Email != null ? request.Email : item.Email;
                _aciklama += $"{item.Ad}({_email}) - ";
            }
            var _index = _aciklama.LastIndexOf("-");
            if (_index != -1)
                _aciklama = _aciklama.Substring(0, _index);
            var _talepTedarikciResult = await _talepService.CreateTalepTedarikcisAsync(request.TalepId, _tedarikcis, request.IsTeklifEkle, _aciklama, cancellationToken);

            var _emailResult = await _emailService.SendTedarikcisMailAsync(_talepTedarikciResult.datas, _talepTedarikciResult.talepAd, (request.Email != null ? true : false), request.Email);

            //foreach (var item in _talepTedarikciResult.datas)
            //{
            //    var _emailResult = await _emailService.SendSingleTedarikciMailAsync(
            //        item, 
            //        _talepTedarikciResult.talepAd, 
            //        (request.Email != null ? true : false), request.Email);
            //}

            return new SingleSuccessResponse<CreateTalepTedarikciCommandResponse>().Success(new() { Result = _emailResult });
        }
    }
}
