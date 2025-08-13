using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDetays;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITalepDetayService
    {
        Task<(int totalCount, List<TalepDetayBildirimListVM> datas)> GetTalepDetaysBildirimAsync(CancellationToken cancellationToken);
        Task<List<TalepDetayListVM>> GetsByTalepIdAsync(long talepId,long ustTalepId, CancellationToken cancellationToken);
        Task<TalepDetay> SetTalepDetayAsync(string aciklama, EnumTalepDurum enumTalepDurum, long ekleyenId);
        Task<TalepDetay> SetTalepDetayAsync(EnumTalepDetay enumTalepDetay, EnumTalepDurum enumTalepDurum, long ekleyenId);
    }
}
