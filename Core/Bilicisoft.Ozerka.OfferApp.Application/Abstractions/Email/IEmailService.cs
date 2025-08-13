using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Email
{
    public interface IEmailService
    {
        Task<bool> SendSingleTedarikciMailAsync(TalepTeklifTedarikciVM tedarikci, string talepAd, bool isTeklifEkle, string? email);
        Task<bool> SendTedarikciOdemeMail(TalepTeklifSelectResultVM tedarikci);
        Task<bool> SendTedarikciMailAsync(TalepTeklifSelectResultVM tedarikci);
        Task<bool> SendTedarikcisMailAsync(List<TalepTeklifTedarikciVM> tedarikcis, string talepAd, bool isTeklifEkle, string? email);
        Task<bool> SendTedarikcisMailAsync(List<string> mails);
    }
}
