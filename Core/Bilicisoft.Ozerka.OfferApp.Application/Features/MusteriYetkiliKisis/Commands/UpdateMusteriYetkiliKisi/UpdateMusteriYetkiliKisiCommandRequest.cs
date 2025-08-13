using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.UpdateMusteriYetkiliKisi
{
    public class UpdateMusteriYetkiliKisiCommandRequest : IRequest<UpdateMusteriYetkiliKisiCommandResponse>
    {
        public long Id { get; set; }
        public long MusteriId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Unvan { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Notlar { get; set; }
        public bool IsAktif { get; set; }
    }
}