using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayKontrols;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepMalzemeDetayKontrolService
    {
        Task<List<TalepMalzemeDetayStokKontrolListDTO>> GetTalepMalzemesBySiparisIdAsync(long siparisId);
        Task<List<TalepMalzemeDetayKontrolListDTO>> GetsAsync(long siparisId, CancellationToken cancellationToken);
    }
}
