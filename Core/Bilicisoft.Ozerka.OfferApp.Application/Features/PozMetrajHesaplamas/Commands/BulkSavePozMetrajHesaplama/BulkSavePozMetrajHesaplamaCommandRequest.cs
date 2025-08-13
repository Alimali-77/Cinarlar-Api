// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\BulkSavePozMetrajHesaplama\BulkSavePozMetrajHesaplamaCommandRequest.cs
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.BulkSavePozMetrajHesaplama
{
    public class BulkSavePozMetrajHesaplamaCommandRequest : IRequest<BulkSavePozMetrajHesaplamaCommandResponse>
    {
        public long PozMetrajId { get; set; }
        public List<PozMetrajHesaplamaItem> Hesaplamalar { get; set; } = new();
    }

    public class PozMetrajHesaplamaItem
    {
        public string Aciklama { get; set; } = "";
        public decimal Adet { get; set; }
        public decimal Boy { get; set; }
        public decimal En { get; set; }
        public decimal Yukseklik { get; set; }
        public int Sira { get; set; }
    }
}