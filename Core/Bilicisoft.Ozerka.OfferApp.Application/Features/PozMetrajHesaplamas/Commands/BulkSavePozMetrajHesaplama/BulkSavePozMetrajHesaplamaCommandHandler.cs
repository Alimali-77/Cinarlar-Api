// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\BulkSavePozMetrajHesaplama\BulkSavePozMetrajHesaplamaCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.BulkSavePozMetrajHesaplama
{
    public class BulkSavePozMetrajHesaplamaCommandHandler : IRequestHandler<BulkSavePozMetrajHesaplamaCommandRequest, BulkSavePozMetrajHesaplamaCommandResponse>
    {
        private readonly IPozMetrajHesaplamaService _pozMetrajHesaplamaService;

        public BulkSavePozMetrajHesaplamaCommandHandler(IPozMetrajHesaplamaService pozMetrajHesaplamaService)
        {
            _pozMetrajHesaplamaService = pozMetrajHesaplamaService;
        }

        public async Task<BulkSavePozMetrajHesaplamaCommandResponse> Handle(BulkSavePozMetrajHesaplamaCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplamalar = request.Hesaplamalar.Select(h => new PozMetrajHesaplamaCreateModel
                {
                    PozMetrajId = request.PozMetrajId,
                    Aciklama = h.Aciklama ?? "",
                    Adet = h.Adet,
                    Boy = h.Boy,
                    En = h.En,
                    Yukseklik = h.Yukseklik,
                    Sira = h.Sira
                }).ToList();

                var isSuccess = await _pozMetrajHesaplamaService.BulkSaveAsync(request.PozMetrajId, hesaplamalar, cancellationToken);
                
                //  Get the calculated miktar after saving
                var calculatedMiktar = isSuccess ? 
                    await _pozMetrajHesaplamaService.CalculateTotalMiktarAsync(request.PozMetrajId, cancellationToken) : 0;

                return new BulkSavePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = isSuccess,
                    CalculatedMiktar = calculatedMiktar,
                    ErrorMessage = isSuccess ? "" : "Hesaplamalar kaydedilirken hata oluştu"
                };
            }
            catch (Exception ex)
            {
                return new BulkSavePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    CalculatedMiktar = 0,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}