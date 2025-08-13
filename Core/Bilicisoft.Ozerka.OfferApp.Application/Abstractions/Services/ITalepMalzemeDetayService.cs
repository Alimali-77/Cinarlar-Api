namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepMalzemeDetayService
    {
        Task<bool> SiparisMalzemeControlByTalepTeklifIdAsync(long talepTeklifId);
        Task<bool> UpdateAsync(long id, double gelenMiktar, long siparisId, CancellationToken cancellationToken);
        Task<bool> UpdateRangeAsync(List<long> oldIds, List<long> ids, CancellationToken cancellationToken);
    }
}
