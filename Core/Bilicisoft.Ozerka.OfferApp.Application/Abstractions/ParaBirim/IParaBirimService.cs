using Bilicisoft.Ozerka.OfferApp.Application.DTOs.ParaBirims;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.ParaBirim
{
    public interface IParaBirimService
    {
        //Task<List<ParaBirimListVM>> GetCurrentParaBirimsAsync(bool isTest);
        //Task<List<ParaBirimListVM>> GetCurrentParaBirimsAsync();
        Task<(List<ParaBirimListVM> datas, string text)> GetCurrentParaBirimsAsync();
        Task<(double birimFiyat, double tutar)> ConvertTutarAsync(List<ParaBirimListVM> paraBirims, EnumParaBirim enumParaBirim, double miktar, double birimFiyat);
    }
}
