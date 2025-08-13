using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Musteris;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Musteris;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.MusteriYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class MusteriService : IMusteriService
    {
        private readonly IMusteriReadRepository _musteriReadRepository;
        private readonly IMusteriWriteRepository _musteriWriteRepository;
        private readonly IMusteriYetkiliKisiReadRepository _musteriYetkiliKisiReadRepository;
        private readonly IMusteriYetkiliKisiWriteRepository _musteriYetkiliKisiWriteRepository;

        public MusteriService(
            IMusteriReadRepository musteriReadRepository,
            IMusteriWriteRepository musteriWriteRepository,
            IMusteriYetkiliKisiReadRepository musteriYetkiliKisiReadRepository,
            IMusteriYetkiliKisiWriteRepository musteriYetkiliKisiWriteRepository)
        {
            _musteriReadRepository = musteriReadRepository;
            _musteriWriteRepository = musteriWriteRepository;
            _musteriYetkiliKisiReadRepository = musteriYetkiliKisiReadRepository;
            _musteriYetkiliKisiWriteRepository = musteriYetkiliKisiWriteRepository;
        }

        public async Task<(int totalCount, List<Musteri> datas)> GetFilterAsync(
            int page, int size, string query, CancellationToken cancellationToken)
        {
            var filteredQuery = _musteriReadRepository.GetAll(false)
                .Where(m => m.Durum == CommonStatus.Active);

            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                filteredQuery = filteredQuery.Where(m =>
                    m.Unvan.ToLower().Contains(query) ||
                    m.KisaAd.ToLower().Contains(query) ||
                    (m.VergiTCNo != null && m.VergiTCNo.Contains(query)) ||
                    (m.VergiDairesi != null && m.VergiDairesi.ToLower().Contains(query)) ||
                    m.Telefon.Contains(query) ||
                    m.Email.ToLower().Contains(query) ||
                    (m.Il != null && m.Il.ToLower().Contains(query)) ||
                    (m.Ilce != null && m.Ilce.ToLower().Contains(query)) ||
                    (m.IlNavigation != null && m.IlNavigation.SehirName.ToLower().Contains(query)) ||
                    (m.IlceNavigation != null && m.IlceNavigation.IlceName.ToLower().Contains(query)));
            }

            var totalCount = await filteredQuery.CountAsync(cancellationToken);
            var datas = await filteredQuery
                .Include(m => m.IlNavigation)
                .Include(m => m.IlceNavigation)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<Musteri> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var musteri = await _musteriReadRepository.GetWhere(m => m.Id == id)
                .Include(m => m.IlNavigation)
                .Include(m => m.IlceNavigation)
                .FirstOrDefaultAsync(cancellationToken);

            return musteri;
        }

        public async Task<(bool result, long id)> CreateAsync(Musteri model, CancellationToken cancellationToken)
        {
            // Clean up location data based on country
            if (model.Ulke?.ToLower() == "türkiye" || model.Ulke?.ToLower() == "turkey")
            {
                // For Turkey - use IDs and clear string fields
                model.Il = null;
                model.Ilce = null;
            }
            else
            {
                // For other countries - use strings and clear ID fields
                model.IlId = null;
                model.IlceId = null;
            }

            model.Durum = CommonStatus.Active;
            model.EklemeTarih = DateTime.Now;

            (bool result, Musteri entity) = await _musteriWriteRepository.InsertAsync(model, cancellationToken);

            if (result)
            {
                await _musteriWriteRepository.SaveAsync();
                return (true, entity.Id);
            }

            return (false, 0);
        }

        public async Task<bool> UpdateAsync(Musteri model, CancellationToken cancellationToken)
        {
            var existingMusteri = await _musteriReadRepository.GetWhere(m => m.Id == model.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingMusteri == null)
                return false;

            existingMusteri.EnumMusteriTur = model.EnumMusteriTur;
            existingMusteri.IsTuzel = model.IsTuzel;
            existingMusteri.Unvan = model.Unvan;
            existingMusteri.KisaAd = model.KisaAd;
            existingMusteri.VergiTCNo = model.VergiTCNo;
            existingMusteri.VergiDairesi = model.VergiDairesi;
            existingMusteri.WebAdres = model.WebAdres;
            existingMusteri.Telefon = model.Telefon;
            existingMusteri.Email = model.Email;
            existingMusteri.Ulke = model.Ulke;

            // Handle Turkey vs Other countries logic
            if (model.Ulke?.ToLower() == "türkiye" || model.Ulke?.ToLower() == "turkey")
            {
                existingMusteri.IlId = model.IlId;
                existingMusteri.IlceId = model.IlceId;
                existingMusteri.Il = null;
                existingMusteri.Ilce = null;
            }
            else
            {
                existingMusteri.Il = model.Il;
                existingMusteri.Ilce = model.Ilce;
                existingMusteri.IlId = null;
                existingMusteri.IlceId = null;
            }

            existingMusteri.Adres = model.Adres;
            existingMusteri.IsEpostaGonderim = model.IsEpostaGonderim;
            existingMusteri.IsSmsGonderim = model.IsSmsGonderim;
            existingMusteri.GSMSirketi = model.GSMSirketi;
            existingMusteri.GuncellemeTarih = DateTime.Now;

            bool result = await _musteriWriteRepository.UpdateAsync(existingMusteri);

            if (result)
                await _musteriWriteRepository.SaveAsync();

            return result;
        }

        public async Task<List<MusteriDropdownVM>> GetMusterisDropdownAsync(CancellationToken cancellationToken)
        {
            var musteris = await _musteriReadRepository
                .GetWhere(m => m.Durum == CommonStatus.Active)
                .Select(m => new MusteriDropdownVM
                {
                    Id = m.Id,
                    Unvan = m.Unvan
                })
                .OrderBy(m => m.Unvan)
                .ToListAsync(cancellationToken);

            return musteris;
        }

        public async Task<List<MusteriYetkiliKisi>> GetMusteriYetkiliKisisAsync(long musteriId, CancellationToken cancellationToken)
        {
            var yetkiliKisis = await _musteriYetkiliKisiReadRepository
                .GetWhere(y => y.MusteriId == musteriId && y.Durum == CommonStatus.Active)
                .ToListAsync(cancellationToken);

            return yetkiliKisis;
        }

        public async Task<(bool result, long id)> CreateMusteriYetkiliKisiAsync(MusteriYetkiliKisi model, CancellationToken cancellationToken)
        {
            model.Durum = CommonStatus.Active;
            model.EklemeTarih = DateTime.Now;

            (bool result, MusteriYetkiliKisi entity) = await _musteriYetkiliKisiWriteRepository.InsertAsync(model, cancellationToken);

            if (result)
            {
                await _musteriYetkiliKisiWriteRepository.SaveAsync();
                return (true, entity.Id);
            }

            return (false, 0);
        }

        public async Task<bool> UpdateMusteriYetkiliKisiAsync(MusteriYetkiliKisi model, CancellationToken cancellationToken)
        {
            var existingYetkiliKisi = await _musteriYetkiliKisiReadRepository
                .GetWhere(y => y.Id == model.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (existingYetkiliKisi == null)
                return false;

            existingYetkiliKisi.Ad = model.Ad;
            existingYetkiliKisi.Soyad = model.Soyad;
            existingYetkiliKisi.Unvan = model.Unvan;
            existingYetkiliKisi.Telefon = model.Telefon;
            existingYetkiliKisi.Email = model.Email;
            existingYetkiliKisi.Notlar = model.Notlar;
            existingYetkiliKisi.IsAktif = model.IsAktif;
            existingYetkiliKisi.GuncellemeTarih = DateTime.Now;

            bool result = await _musteriYetkiliKisiWriteRepository.UpdateAsync(existingYetkiliKisi);

            if (result)
                await _musteriYetkiliKisiWriteRepository.SaveAsync();

            return result;
        }

        public async Task<bool> DeleteMusteriYetkiliKisiAsync(long id, CancellationToken cancellationToken)
        {
            var yetkiliKisi = await _musteriYetkiliKisiReadRepository
                .GetWhere(y => y.Id == id)
                .FirstOrDefaultAsync(cancellationToken);

            if (yetkiliKisi == null)
                return false;

            yetkiliKisi.Durum = CommonStatus.Deactive;
            yetkiliKisi.GuncellemeTarih = DateTime.Now;

            bool result = await _musteriYetkiliKisiWriteRepository.UpdateAsync(yetkiliKisi);

            if (result)
                await _musteriYetkiliKisiWriteRepository.SaveAsync();

            return result;
        }
    }
}