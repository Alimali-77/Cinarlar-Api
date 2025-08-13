using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.CreateMusteriYetkiliKisi
{
    public class CreateMusteriYetkiliKisiCommandRequest : IRequest<CreateMusteriYetkiliKisiCommandResponse>
    {
        public long MusteriId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Unvan { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Notlar { get; set; }
        public bool IsAktif { get; set; } = true;
    }
}
