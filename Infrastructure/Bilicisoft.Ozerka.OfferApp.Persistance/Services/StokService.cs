using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Stoks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Stoks;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class StokService : IStokService
    {
        private readonly IStokReadRepository _stokReadRepository;
        private readonly IStokWriteRepository _stokWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public StokService(IStokReadRepository stokReadRepository, IStokWriteRepository stokWriteRepository, IUnitOfWork unitOfWork)
        {
            _stokReadRepository = stokReadRepository;
            _stokWriteRepository = stokWriteRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TalepMalzemeDepoStokVM>> GetStokDetayByDepoIdAndMalzemeIdAsync(long malzemeId, long depoId, CancellationToken cancellationToken)
        {
            //&& x.DepoId == depoId
            var _filterQuery = _stokReadRepository.Query.AsNoTracking()
                .Where(x => x.MalzemeId == malzemeId);
            if (depoId != 0)
                _filterQuery = _filterQuery.Where(x => x.DepoId == depoId);

            var stoks = await _filterQuery
                .Select(s => new TalepMalzemeDepoStokVM
                {
                    EnumBirim = s.EnumBirim,
                    DepoAd = s.Depo.Ad,
                    MalzemeAd = s.Malzeme.Ad,
                    MalzemeKod = s.Malzeme.Kod,
                    Miktar = s.Miktar
                })
                .ToListAsync(cancellationToken);
            if (stoks.Count == 0)
                return new List<TalepMalzemeDepoStokVM>();
            return stoks;
        }

        // Bunun adını değiştir.
        public async Task<List<DepoMalzemeStokDetay>> GetStokByDepoIdAndMalzemeIdAsync(long malzemeId, long depoId, CancellationToken cancellationToken)
        {
            var stok = await _stokReadRepository.Query.AsNoTracking()
                .Where(x => x.MalzemeId == malzemeId && x.DepoId == depoId)
                .Include(i => i.DepoMalzemeStokDetays)
                .FirstOrDefaultAsync(cancellationToken);
            if (stok == null)
                return new List<DepoMalzemeStokDetay>();
            return stok.DepoMalzemeStokDetays.OrderByDescending(o => o.EklemeTarih).ToList();
        }

        // StokDepoListVM - Page List - depoId
        public async Task<(int totalCount, List<StokDepoListVM> datas)> GetFilterByDepoIdAsync(int page, int size, long depoId, CancellationToken cancellationToken)
        {
            IQueryable<DepoMalzemeStok> query = _stokReadRepository.Query.AsNoTracking();
            query = query.Where(x => x.DepoId == depoId);
            int totalCount = await query.CountAsync();
            var datas = await query
                .OrderBy(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                //.Include(i => i.Kategori)
                .Include(i => i.Malzeme)
                .ThenInclude(t => t.Kategori)
                .Select(s => new StokDepoListVM
                {
                    Id = s.Id,
                    MalzemeId = s.Malzeme.Id,
                    BirimAd = s.EnumBirim.ToString(),
                    KategoriAd = s.Malzeme.Kategori.Ad,
                    MalzemeAd = s.Malzeme.Ad,
                    MalzemeKod = s.Malzeme.Kod,
                    Miktar = s.Miktar,
                    Tarih = s.EklemeTarih
                })
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<(bool result, long id)> CreateAsync(DepoMalzemeStok model, CancellationToken cancellationToken)
        {
            // İş Kuralı - Eğer stok varsa miktarı güncelle ( detay tablosuna da yaz ), yoksa ekle !
            (bool result, DepoMalzemeStok entity) result = new();
            try
            {
                var currentStok = await _stokReadRepository.Query
                    .AsTracking()
                    .Where(x => x.MalzemeId == model.MalzemeId && x.DepoId == model.DepoId)
                    //.Include(i => i.DepoMalzemeStokDetays)
                    .FirstOrDefaultAsync();
                if (currentStok == null)
                {
                    result = await _stokWriteRepository.InsertAsync(model, cancellationToken);
                    if (result.result)
                        await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    currentStok.DepoMalzemeStokDetays = new List<DepoMalzemeStokDetay>();
                    currentStok.DepoMalzemeStokDetays.Add(new()
                    {
                        Aciklama = $"Yeni değer, {currentStok.Miktar + model.Miktar} / Eski değer, {currentStok.Miktar}",
                        EnumStokTur = Domain.Enums.EnumStokTur.Giris
                    });
                    currentStok.Miktar += model.Miktar;
                    int count = await _unitOfWork.SaveChangesAsync();
                    if (count != 0)
                    {
                        result.result = true;
                        result.entity = new DepoMalzemeStok() { Id = currentStok.Id };
                    }
                }
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new DepoMalzemeStok() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        public async Task<bool> StokOperationAsync(List<TalepMalzemeDetayStokKontrolListDTO> datas, long depoId)
        {
            // İş Kuralı - Eğer stok varsa miktarı güncelle ( detay tablosuna da yaz ), yoksa ekle !
            bool result = true;
            try
            {
                var _ids = datas.Select(s => s.MalzemeId).ToList();
                var depoStoks = await _stokWriteRepository.Query.AsTracking()
                    .Where(x => x.DepoId == depoId && _ids.Any(a => a == x.MalzemeId))
                    .ToListAsync();

                foreach (var item in datas)
                {
                    var _control = depoStoks.Where(x => x.MalzemeId == item.MalzemeId).FirstOrDefault();
                    if (_control != null)
                    {
                        string formattedResultMiktar = item.Miktar.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
                        double _miktar = double.Parse(formattedResultMiktar, CultureInfo.GetCultureInfo("tr-TR"));

                        string formattedResultCurrent = _control.Miktar.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
                        double _current = double.Parse(formattedResultCurrent, CultureInfo.GetCultureInfo("tr-TR"));

                        // update
                        _control.DepoMalzemeStokDetays = new List<DepoMalzemeStokDetay>();
                        _control.DepoMalzemeStokDetays.Add(new()
                        {
                            Aciklama = $"Talep sonrası, Yeni değer, {_current + _miktar} / Eski değer, {_control.Miktar}",
                            EnumStokTur = Domain.Enums.EnumStokTur.Giris
                        });

                        _control.Miktar = _miktar + _current;

                        //_control.Miktar += item.Miktar;
                    }
                    else
                    {
                        string formattedResultMiktar = item.Miktar.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
                        double _miktar = double.Parse(formattedResultMiktar, CultureInfo.GetCultureInfo("tr-TR"));
                        // add
                        DepoMalzemeStok createdDepoMalzemeStok = new DepoMalzemeStok()
                        {
                            Aciklama = "",
                            Ad = item.Ad,
                            MalzemeId = item.MalzemeId,
                            DepoId = depoId,
                            EnumBirim = item.EnumBirim,
                            EnumStokTip = Domain.Enums.EnumStokTip.Sarf,
                            MiktarTur = 0,
                            Miktar = _miktar, //item.Miktar,
                            DepoMalzemeStokDetays = new List<DepoMalzemeStokDetay>() { new()
                                {
                                    Aciklama = $"Talep sonrası, Yeni değer, {item.Miktar} / Eski değer, 0",
                                    EnumStokTur = Domain.Enums.EnumStokTur.Giris
                                }
                            }
                        };
                        await _stokWriteRepository.InsertAsync(createdDepoMalzemeStok);
                    }
                }

            }
            catch (Exception ex)
            {
                result = false;
                throw;
            }
            return result;
        }
    }
}
