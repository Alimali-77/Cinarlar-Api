// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\IhaleService.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IhaleDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ihales;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class IhaleService : IIhaleService
    {
        private readonly IIhaleReadRepository _ihaleReadRepository;
        private readonly IIhaleWriteRepository _ihaleWriteRepository;
        private readonly IIhaleDokumanReadRepository _ihaleDokumanReadRepository;
        private readonly IIhaleDokumanWriteRepository _ihaleDokumanWriteRepository;
        private readonly IDokumanWriteRepository _dokumanWriteRepository;
        private readonly IProjeReadRepository _projeReadRepository;

        public IhaleService(
            IIhaleReadRepository ihaleReadRepository,
            IIhaleWriteRepository ihaleWriteRepository,
            IIhaleDokumanReadRepository ihaleDokumanReadRepository,
            IIhaleDokumanWriteRepository ihaleDokumanWriteRepository,
            IDokumanWriteRepository dokumanWriteRepository,
            IProjeReadRepository projeReadRepository)
        {
            _ihaleReadRepository = ihaleReadRepository;
            _ihaleWriteRepository = ihaleWriteRepository;
            _ihaleDokumanReadRepository = ihaleDokumanReadRepository;
            _ihaleDokumanWriteRepository = ihaleDokumanWriteRepository;
            _dokumanWriteRepository = dokumanWriteRepository;
            _projeReadRepository = projeReadRepository;
        }

        public bool ValidateYillikOdenekDilimleri(string yillikOdenekDilimleriJson)
        {
            if (string.IsNullOrWhiteSpace(yillikOdenekDilimleriJson))
                return true;

            try
            {
                var dilimler = JsonSerializer.Deserialize<List<YillikOdenekDilimi>>(yillikOdenekDilimleriJson);
                if (dilimler == null || !dilimler.Any())
                    return true;

                var toplamOran = dilimler.Sum(d => d.Oran);
                return toplamOran <= 100;
            }
            catch
            {
                return false;
            }
        }

        public bool ValidatePercentageFields(EnumAvansDurumu avansDurumu, decimal? avanYuzdesi)
        {
            // If avans is "Var", percentage must be provided and valid
            if (avansDurumu == EnumAvansDurumu.Var)
            {
                if (!avanYuzdesi.HasValue || avanYuzdesi < 0 || avanYuzdesi > 100)
                    return false;
            }

            return true;
        }

        public bool ValidateIsDeneyimOrani(decimal isDeneyimOrani)
        {
            return isDeneyimOrani >= 0 && isDeneyimOrani <= 100;
        }

        public bool ValidateDovizKur(EnumDovizTuru dovizTuru, decimal kur)
        {
            if (dovizTuru == EnumDovizTuru.TRY)
            {
                return kur == 1.0M;
            }
            else
            {
                return kur > 0;
            }
        }

        public decimal GetDefaultKurForDoviz(EnumDovizTuru dovizTuru)
        {
            return dovizTuru == EnumDovizTuru.TRY ? 1.0M : 0.0M;
        }

        public string GetDovizTuruDisplayName(EnumDovizTuru dovizTuru)
        {
            return dovizTuru switch
            {
                EnumDovizTuru.TRY => "TRY",
                EnumDovizTuru.USD => "USD",
                EnumDovizTuru.EUR => "EUR",
                EnumDovizTuru.GBP => "GBP",
                _ => dovizTuru.ToString()
            };
        }

        public async Task<(int totalCount, List<Ihale> datas)> GetFilterAsync(
            int page, int size, long? projeId, string query,
            DateTime? baslangicTarihi, DateTime? bitisTarihi, CancellationToken cancellationToken)
        {
            if (page <= 0) page = 1;
            if (size <= 0) size = 10;

            var filteredQuery = _ihaleReadRepository.GetAll(false)
                .Include(i => i.Proje)
                .ThenInclude(p => p.Musteri)
                .Where(i => i.Durum == CommonStatus.Active);

            if (projeId.HasValue && projeId.Value > 0)
            {
                filteredQuery = filteredQuery.Where(i => i.ProjeId == projeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                filteredQuery = filteredQuery.Where(i =>
                    i.IsinAdi.ToLower().Contains(query) ||
                    i.IhaleyiYapanIdare.ToLower().Contains(query) ||
                    i.IhaleKayitNo.ToLower().Contains(query) ||
                    i.IsinYeri.ToLower().Contains(query) ||
                    (i.Proje != null && i.Proje.ProjeAdi.ToLower().Contains(query)) ||
                    (i.Proje != null && i.Proje.Musteri != null && i.Proje.Musteri.Unvan.ToLower().Contains(query)));
            }

            if (baslangicTarihi.HasValue)
            {
                filteredQuery = filteredQuery.Where(i => i.IhaleTarihi >= baslangicTarihi.Value);
            }

            if (bitisTarihi.HasValue)
            {
                filteredQuery = filteredQuery.Where(i => i.IhaleTarihi <= bitisTarihi.Value);
            }

            var totalCount = await filteredQuery.CountAsync(cancellationToken);
            var datas = await filteredQuery
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<Ihale> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            if (id <= 0)
                return null;

            var ihale = await _ihaleReadRepository.GetWhere(i => i.Id == id && i.Durum == CommonStatus.Active)
                .Include(i => i.Proje)
                .ThenInclude(p => p.Musteri)
                .Include(i => i.IhaleDokumans)
                .ThenInclude(d => d.Dokuman)
                .FirstOrDefaultAsync(cancellationToken);

            return ihale;
        }

        public async Task<(bool result, long id, string message)> CreateAsync(Ihale model, CancellationToken cancellationToken)
        {
            if (model == null || model.ProjeId <= 0)
                return (false, 0, "Geçersiz ihale bilgileri");

            // Validate YillikOdenekDilimleri
            if (!string.IsNullOrWhiteSpace(model.YillikOdenekDilimleri))
            {
                if (!ValidateYillikOdenekDilimleri(model.YillikOdenekDilimleri))
                    return (false, 0, "Yıllık ödenek dilimleri toplamı 100%'ü geçemez");
            }

            // Validate percentage fields
            if (!ValidatePercentageFields(model.EnumAvansDurumu, model.AvanYuzdesi))
                return (false, 0, "Avans yüzde değeri geçersiz");

            // Validate Is Deneyim Orani
            if (!ValidateIsDeneyimOrani(model.IsDeneyimOrani))
                return (false, 0, "İş deneyim oranı 0-100 arasında olmalıdır");

            // Validate Doviz and Kur
            if (!ValidateDovizKur(model.EnumDovizTuru, model.Kur))
                return (false, 0, model.EnumDovizTuru == EnumDovizTuru.TRY
                    ? "TRY için kur değeri 1.0 olmalıdır"
                    : "Döviz kuru 0'dan büyük olmalıdır");

            // Validate that the project exists
            var proje = await _projeReadRepository.GetWhere(p => p.Id == model.ProjeId && p.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (proje == null)
                return (false, 0, "Proje bulunamadı");

            // Check if the project is approved
            if (proje.EnumProjeDurum != EnumProjeDurum.Onaylandi)
                return (false, 0, "Proje onaylanmamış durumda");

            // Set default kur if TRY is selected
            if (model.EnumDovizTuru == EnumDovizTuru.TRY)
            {
                model.Kur = 1.0M;
            }

            // Clear percentage values if corresponding enum is "Yok"
            if (model.EnumAvansDurumu == EnumAvansDurumu.Yok)
                model.AvanYuzdesi = null;

            model.Durum = CommonStatus.Active;
            model.EklemeTarih = DateTime.Now;

            (bool result, Ihale entity) = await _ihaleWriteRepository.InsertAsync(model, cancellationToken);

            if (result)
            {
                await _ihaleWriteRepository.SaveAsync();
                return (true, entity.Id, "İhale başarıyla oluşturuldu");
            }

            return (false, 0, "İhale oluşturulurken bir hata oluştu");
        }

        public async Task<(bool result, string message)> UpdateAsync(Ihale model, CancellationToken cancellationToken)
        {
            if (model == null || model.Id <= 0)
                return (false, "Geçersiz ihale bilgileri");

            // Validate YillikOdenekDilimleri
            if (!string.IsNullOrWhiteSpace(model.YillikOdenekDilimleri))
            {
                if (!ValidateYillikOdenekDilimleri(model.YillikOdenekDilimleri))
                    return (false, "Yıllık ödenek dilimleri toplamı 100%'ü geçemez");
            }

            // Validate percentage fields
            if (!ValidatePercentageFields(model.EnumAvansDurumu, model.AvanYuzdesi))
                return (false, "Avans yüzde değeri geçersiz");

            // Validate Is Deneyim Orani
            if (!ValidateIsDeneyimOrani(model.IsDeneyimOrani))
                return (false, "İş deneyim oranı 0-100 arasında olmalıdır");

            // Validate Doviz and Kur
            if (!ValidateDovizKur(model.EnumDovizTuru, model.Kur))
                return (false, model.EnumDovizTuru == EnumDovizTuru.TRY
                    ? "TRY için kur değeri 1.0 olmalıdır"
                    : "Döviz kuru 0'dan büyük olmalıdır");

            var existingIhale = await _ihaleReadRepository.GetWhere(i => i.Id == model.Id && i.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingIhale == null)
                return (false, "İhale bulunamadı");

            // Set default kur if TRY is selected
            if (model.EnumDovizTuru == EnumDovizTuru.TRY)
            {
                model.Kur = 1.0M;
            }

            // Update all fields
            existingIhale.IsinAdi = model.IsinAdi;
            existingIhale.IhaleKayitNo = model.IhaleKayitNo ?? string.Empty;
            existingIhale.IhaleTarihi = model.IhaleTarihi;
            existingIhale.IhaleyiYapanIdare = model.IhaleyiYapanIdare;
            existingIhale.IsinYeri = model.IsinYeri ?? string.Empty;
            existingIhale.EnumSozlesmeTuru = model.EnumSozlesmeTuru;
            existingIhale.SozlesmeyeGoreIsinSuresi = model.SozlesmeyeGoreIsinSuresi;
            existingIhale.EnumDovizTuru = model.EnumDovizTuru;
            existingIhale.Kur = model.Kur;
            existingIhale.EnumAvansDurumu = model.EnumAvansDurumu;
            existingIhale.AvanYuzdesi = model.EnumAvansDurumu == EnumAvansDurumu.Var ? model.AvanYuzdesi : null;
            existingIhale.EnumFiyatFarki = model.EnumFiyatFarki;
            existingIhale.ItirazSikayetBedeli = model.ItirazSikayetBedeli;
            existingIhale.IsinNiteligi = model.IsinNiteligi ?? string.Empty;
            existingIhale.CalisilmayanDonemAraligi = model.CalisilmayanDonemAraligi ?? string.Empty;
            existingIhale.ToplamInsaatAlaniM2 = model.ToplamInsaatAlaniM2;
            existingIhale.YillikOdenekDilimleri = model.YillikOdenekDilimleri ?? string.Empty;
            existingIhale.EnumOrtakDurumu = model.EnumOrtakDurumu;
            existingIhale.BenzerIsGrubu = model.BenzerIsGrubu ?? string.Empty;
            existingIhale.IsDeneyimOrani = model.IsDeneyimOrani;

            existingIhale.IsAktif = model.IsAktif;
            existingIhale.Notlar = model.Notlar ?? string.Empty;
            existingIhale.GuncellemeTarih = DateTime.Now;

            bool result = await _ihaleWriteRepository.UpdateAsync(existingIhale);

            if (result)
            {
                await _ihaleWriteRepository.SaveAsync();
                return (true, "İhale başarıyla güncellendi");
            }

            return (false, "İhale güncellenirken bir hata oluştu");
        }

        public async Task<List<IhaleDokuman>> GetIhaleDokumansAsync(long ihaleId, CancellationToken cancellationToken)
        {
            if (ihaleId <= 0)
                return new List<IhaleDokuman>();

            var ihaleDokumans = await _ihaleDokumanReadRepository
                .GetWhere(d => d.IhaleId == ihaleId && d.Durum == CommonStatus.Active)
                .Include(d => d.Dokuman)
                .ToListAsync(cancellationToken);

            return ihaleDokumans ?? new List<IhaleDokuman>();
        }

        public async Task<(bool result, long id)> UploadIhaleDokumanAsync(
            long ihaleId, IFormFile file, EnumIhaleDokumanTuru dokumanTuru,
            CancellationToken cancellationToken)
        {
            if (ihaleId <= 0 || file == null || file.Length == 0)
                return (false, 0);

            // Check if ihale exists
            var ihale = await _ihaleReadRepository.GetWhere(i => i.Id == ihaleId && i.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (ihale == null)
                return (false, 0);

            // Read file content
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, cancellationToken);
            byte[] fileData = memoryStream.ToArray();

            // Create dokuman
            var dokuman = new Dokuman
            {
                Ad = file.FileName,
                Type = file.ContentType,
                Base64String = Convert.ToBase64String(fileData),
                Durum = CommonStatus.Active,
                EklemeTarih = DateTime.Now
            };

            (bool dokumanResult, Dokuman dokumanEntity) = await _dokumanWriteRepository.InsertAsync(dokuman, cancellationToken);

            if (!dokumanResult)
                return (false, 0);

            await _dokumanWriteRepository.SaveAsync();

            // Create ihale dokuman
            var ihaleDokuman = new IhaleDokuman
            {
                IhaleId = ihaleId,
                DokumanId = dokumanEntity.Id,
                EnumIhaleDokumanTuru = dokumanTuru,
                Durum = CommonStatus.Active,
                EklemeTarih = DateTime.Now
            };

            (bool ihaleDokumanResult, IhaleDokuman ihaleDokumanEntity) =
                await _ihaleDokumanWriteRepository.InsertAsync(ihaleDokuman, cancellationToken);

            if (ihaleDokumanResult)
            {
                await _ihaleDokumanWriteRepository.SaveAsync();
                return (true, ihaleDokumanEntity.Id);
            }

            return (false, 0);
        }

        public async Task<bool> DeleteIhaleDokumanAsync(long id, CancellationToken cancellationToken)
        {
            if (id <= 0)
                return false;

            var ihaleDokuman = await _ihaleDokumanReadRepository.GetWhere(d => d.Id == id && d.Durum == CommonStatus.Active)
                .FirstOrDefaultAsync(cancellationToken);

            if (ihaleDokuman == null)
                return false;

            ihaleDokuman.Durum = CommonStatus.Deactive;
            ihaleDokuman.GuncellemeTarih = DateTime.Now;

            bool result = await _ihaleDokumanWriteRepository.UpdateAsync(ihaleDokuman);

            if (result)
                await _ihaleDokumanWriteRepository.SaveAsync();

            return result;
        }
    }
}