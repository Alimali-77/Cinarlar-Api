// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\Ihales\Commands\CreateIhale\CreateIhaleCommandRequest.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.CreateIhale
{
    public class CreateIhaleCommandRequest : IRequest<CreateIhaleCommandResponse>
    {
        public long ProjeId { get; set; }
        public string IsinAdi { get; set; }
        public string IhaleKayitNo { get; set; }
        public DateTime IhaleTarihi { get; set; }
        public string IhaleyiYapanIdare { get; set; }
        public string IsinYeri { get; set; }
        public EnumSozlesmeTuru EnumSozlesmeTuru { get; set; }
        public int SozlesmeyeGoreIsinSuresi { get; set; }
        public EnumDovizTuru EnumDovizTuru { get; set; } = EnumDovizTuru.TRY;
        public decimal Kur { get; set; } = 1.0M;
        public EnumAvansDurumu EnumAvansDurumu { get; set; }
        public decimal? AvanYuzdesi { get; set; }
        public EnumFiyatFarki EnumFiyatFarki { get; set; }
        public decimal ItirazSikayetBedeli { get; set; }
        public string IsinNiteligi { get; set; }
        public string CalisilmayanDonemAraligi { get; set; }
        public decimal ToplamInsaatAlaniM2 { get; set; }
        public string YillikOdenekDilimleri { get; set; }
        public EnumOrtakDurumu EnumOrtakDurumu { get; set; }
        public string BenzerIsGrubu { get; set; }
        public decimal IsDeneyimOrani { get; set; } = 100.0M;

        public bool IsAktif { get; set; } = true;
        public string Notlar { get; set; }
    }
}