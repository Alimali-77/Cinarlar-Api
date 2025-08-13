// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\UpdatePozMetrajHesaplama\UpdatePozMetrajHesaplamaCommandRequest.cs
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.UpdatePozMetrajHesaplama
{
    public class UpdatePozMetrajHesaplamaCommandRequest : IRequest<UpdatePozMetrajHesaplamaCommandResponse>
    {
        public long Id { get; set; }
        public long PozMetrajId { get; set; }
        public string Aciklama { get; set; } = "";
        public decimal Adet { get; set; }
        public decimal Boy { get; set; }
        public decimal En { get; set; }
        public decimal Yukseklik { get; set; }
        public int Sira { get; set; }
    }
}