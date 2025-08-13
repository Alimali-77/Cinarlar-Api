using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Dashboards;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepService : ITalepService
    {
        private readonly ITalepDetayService _talepDetayService;
        private readonly ITalepMalzemeService _talepMalzemeService;
        private readonly UserManager<User> _userManager;
        private readonly ITalepReadRepository _talepReadRepository;
        private readonly ITalepWriteRepository _talepWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public (long id, string userName) _adminUser { get; set; }
        public TalepService(
            ITalepDetayService talepDetayService,
            ITalepMalzemeService talepMalzemeService,
            UserManager<User> userManager,
            IClientUtility clientUtility,
            ITalepReadRepository talepReadRepository,
            ITalepWriteRepository talepWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _talepDetayService = talepDetayService;
            _talepMalzemeService = talepMalzemeService;
            _userManager = userManager;
            _talepReadRepository = talepReadRepository;
            _talepWriteRepository = talepWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
        }

        // Talep Silme - Taslak Durum
        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var talep = await _talepWriteRepository.Query.AsTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
            if (talep == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            talep.Durum = CommonStatus.Passive;
            int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return count == 0 ? false : true;
        }

        // Ana Talep Kontrol etme işlemi
        public async Task SetAnaTalepDurumControlAsync(long talepId, long currentTalepId)
        {
            var data = await _talepReadRepository.Query.AsTracking().Where(x => x.Id == talepId).Include(i => i.Taleps).FirstOrDefaultAsync();
            var count = data.Taleps.Where(x =>
                (x.EnumTalepDurum == EnumTalepDurum.TalepTamamlandi ||
                x.EnumTalepDurum == EnumTalepDurum.TalepRed) || x.Id == currentTalepId
            )
            .Count();
            if (data.Taleps.Count == count)
            {
                data.EnumTalepDurum = EnumTalepDurum.TalepTamamlandi;
            }
        }

        public async Task<TalepDashboardVM> GetDashboardAsync()
        {
            var datas = await _talepReadRepository.Query.AsNoTracking()
                .Where(x => x.UstTalepId != null && x.TalepUsers.Any(a => a.UserId == _adminUser.id))
                //.Include(i => i.TalepUsers.Where(x => x.UserId == _adminUser.id))
                .Select(s => new
                {
                    s.EnumTalepDurum,
                    s.EklemeTarih
                })
                .ToListAsync();

            TalepDashboardVM talepDashboardVM = new()
            {
                // TalepAtama,TalepOnay,TalepSatisPersonelOnay
                Bekleyen = datas.Count(x =>
                x.EnumTalepDurum == EnumTalepDurum.TalepAtama ||
                x.EnumTalepDurum == EnumTalepDurum.TalepOnay ||
                x.EnumTalepDurum == EnumTalepDurum.TalepSatisPersonelOnay),
                BugunAtanan = datas.Count(x => x.EnumTalepDurum == EnumTalepDurum.TalepAtama && x.EklemeTarih.Date == DateTime.Now.Date),
                Sonuclanan = datas.Count(x => x.EnumTalepDurum == EnumTalepDurum.TalepTamamlandi),
                TeslimatBekleyen = datas.Count(x => x.EnumTalepDurum == EnumTalepDurum.TalepTeklifSiparis)
            };

            return talepDashboardVM;
        }

        public async Task<List<long>> GetTalepTeklifsTalepIdsAsync(long _userId)
        {
            return await _talepReadRepository.Query.AsNoTracking().Where(x => x.EkleyenId == _userId).Select(s => s.Id).ToListAsync();
        }

        public async Task<(int totalCount, List<TalepsByTalepIdVM> datas)> GetTalepKontrolListAsync(int page, int size, CancellationToken cancellationToken)
        {
            // ToDo - Role eklenecek buraya ! / 3 rol

            User? _user = await _userManager.Users.Where(x => x.Id == _adminUser.id).FirstOrDefaultAsync();

            var _isDepoSorumlu = await IsRoleControlByUserIdAsync(_user, "DepoSorumlu");
            var _isSantiyeSef = await IsRoleControlByUserIdAsync(_user, "SantiyeSef");
            var _isPersonel = await IsRoleControlByUserIdAsync(_user, "Kullanici");

            var _userQuery = _userManager.Users.AsNoTracking();
            IQueryable<Talep> _dataQuery = _talepReadRepository.Query.AsNoTracking();
            _dataQuery = _dataQuery.Where(x => x.UstTalepId != null && x.EnumTalepDurum == EnumTalepDurum.TalepTeklifSiparis);

            if (_isSantiyeSef)
                _dataQuery = _dataQuery.Where(x => x.Santiye.UserId == _adminUser.id);
            else if (_isDepoSorumlu)
                _dataQuery = _dataQuery.Where(x => x.Depo.UserId == _adminUser.id);
            else if (_isPersonel)
                _dataQuery = _dataQuery.Where(x => x.Talep1.EkleyenId == _adminUser.id);
            else
                throw new BaseException(StatusCodes.Status401Unauthorized, "Yetkisiz erişim.");

            int totalCount = await _dataQuery.CountAsync();

            var datas = await _dataQuery.Join(
                    _userQuery,
                    t => t.GuncelleyenId == 0 ? t.EkleyenId : t.GuncelleyenId, // ToDo
                    u => u.Id,
                    (t, u) => new TalepsByTalepIdVM
                    {
                        TttNo = t.TalepTeklifs != null ? t.TalepTeklifs.Where(x => x.IsSelect == true).Select(tt => tt.TalepTeklifNo).FirstOrDefault() : "",
                        No = $"{t.TalepNo}",
                        EnumTalepTip = t.EnumTalepTip,
                        EklemeTarih = t.EklemeTarih,
                        Id = t.Id,
                        Ad = t.Ad,
                        EnumTalepDurum = t.EnumTalepDurum,
                        SonTarih = t.SonTarih,
                        Tarih = t.Tarih,
                        SonIslemYapan = u.AdSoyad,
                        TalepTeklifId = t.TalepTeklifs != null ? t.TalepTeklifs.Where(x => x.IsSelect == true).Select(tt => tt.Id).FirstOrDefault() : 0
                    })
                .OrderByDescending(x => x.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<(int totalCount, List<TalepsByTalepIdVM> datas)> GetTalepsByTalepIdAsync(int page, int size, long id, CancellationToken cancellationToken)
        {
            var _userQuery = _userManager.Users.AsNoTracking();
            IQueryable<Talep> _dataQuery = _talepReadRepository.Query.AsNoTracking();
            _dataQuery = _dataQuery.Where(x => x.UstTalepId == id);

            // seçili talep teklif ID getireceksin

            int totalCount = await _dataQuery.CountAsync();

            var datas = await _dataQuery.Join(
                    _userQuery,
                    t => t.EkleyenId,
                    u => u.Id,
                    (t, u) => new TalepsByTalepIdVM
                    {
                        TttNo = t.TalepTeklifs != null ? t.TalepTeklifs.Where(x => x.IsSelect == true).Select(tt => tt.TalepTeklifNo).FirstOrDefault() : "",
                        No = t.No,
                        EklemeTarih = t.EklemeTarih,
                        EnumTalepTip = t.EnumTalepTip,
                        Id = t.Id,
                        Ad = t.Ad,
                        EnumTalepDurum = t.EnumTalepDurum,
                        SonTarih = t.SonTarih,
                        Tarih = t.Tarih,
                        SonIslemYapan = u.AdSoyad,
                        TalepTeklifId = t.TalepTeklifs != null ? t.TalepTeklifs.Where(x => x.IsSelect == true).Select(tt => tt.Id).FirstOrDefault() : 0
                    }).ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        private async Task<bool> IsRoleControlByUserIdAsync(User user, string role)
        {

            if (user == null)
                return false;
            var _userRoles = await _userManager.GetRolesAsync(user);
            return _userRoles.Any(a => a == role);
        }

        //public async Task<TalepFilterSingleVM> GetFilterByIdAsync(long id, CancellationToken cancellationToken)
        //{
        //    IQueryable<Talep> _filterQuery = _talepReadRepository.Query.AsNoTracking();

        //    var _userQuery = _userManager.Users.AsNoTracking();

        //    _filterQuery = _filterQuery
        //        .Where(x => x.Id == id)
        //        .Include(i => i.Taleps)
        //        .Include(i => i.TalepMalzemes);

        //    var data = await _filterQuery.Join(
        //        _userQuery,
        //        t => t.EkleyenId,
        //        u => u.Id,
        //        (t, u) => new TalepFilterSingleVM
        //        {
        //            IsAltTalep =
        //            t.Taleps != null &&
        //            t.Taleps.Where(x => x.Durum == CommonStatus.Active).Count() != 0 ? true : false, // Alt talepleri var mı ?
        //            Id = t.Id,
        //            Ad = t.Ad,
        //            DepoId = (long)t.DepoId,
        //            DepoAd = t.Depo == null ? "-" : t.Depo.Ad,
        //            TeslimatYer = t.Depo != null && t.TeslimatYer == null ? t.Depo.Ad : t.TeslimatYer,
        //            TeslimatAdres = t.Depo != null && t.TeslimatAdres == null ? t.Depo.Adres : t.TeslimatAdres,
        //            TeslimatTelefon = t.Depo != null && t.TeslimatTelefon == null ? t.Depo.Telefon : t.TeslimatTelefon,
        //            //TeslimatYer = t.Depo == null || t.TeslimatYer == null ? "-" : t.Depo.Ad,
        //            //TeslimatAdres = t.Depo == null || t.TeslimatAdres == null ? "-" : t.Depo.Adres,
        //            //TeslimatTelefon = t.Depo == null || t.TeslimatTelefon == null ? "-" : t.Depo.Telefon,
        //            EnumTalepDurum = t.EnumTalepDurum,
        //            No = $"{t.No}-{t.TalepNo}",
        //            TeklifSonTarih = t.TeklifSonTarih,
        //            TeklifTarih = t.TeklifTarih,
        //            SantiyeAd = t.Santiye.Ad,
        //            SonTarih = t.SonTarih, //.ToString("dd.MM.yyyy"),
        //            TalepEdenPersonel = u.AdSoyad,
        //            //TeslimatAdres = t.TeslimatAdres,
        //            //TeslimatYer = t.TeslimatYer,
        //            //TeslimatTelefon = t.TeslimatTelefon,
        //            SirketId = t.SirketId,
        //            UstTalepId = t.UstTalepId,
        //            Tarih = t.Tarih // .ToString("dd.MM.yyyy"),
        //            //TalepMalzemes = t.TalepMalzemes.Select(tm => new TalepMalzemeListVM
        //            //{
        //            //    Aciklama = tm.Aciklama,
        //            //    Ad = tm.Aciklama,
        //            //    EnumBirim = tm.EnumBirim,
        //            //    EnumMalzemeDurum = tm.EnumMalzemeDurum,
        //            //    Miktar = tm.Miktar,
        //            //    MalzemeId = tm.MalzemeId,
        //            //    Kod = tm.Kod,
        //            //    Id = tm.Id,
        //            //    TalepId = tm.TalepId,
        //            //    UserId = tm.UserId == null ? 0 : tm.UserId,
        //            //    PersonelAdSoyad = tm.User == null ? "-" : tm.User.AdSoyad
        //            //}).ToList()
        //        })
        //        .FirstOrDefaultAsync(cancellationToken);
        //    return data;
        //}
        public async Task<TalepFilterSingleVM> GetFilterByIdAsync(long id, CancellationToken cancellationToken)
        {
            IQueryable<Talep> _filterQuery = _talepReadRepository.Query.AsNoTracking();
            var _userQuery = _userManager.Users.AsNoTracking();

            _filterQuery = _filterQuery
                .Where(x => x.Id == id)
                .Include(i => i.Taleps)
                .Include(i => i.TalepMalzemes);

            var data = await _filterQuery.Join(
                _userQuery,
                t => t.EkleyenId,
                u => u.Id,
                (t, u) => new TalepFilterSingleVM
                {
                    IsAltTalep = t.Taleps != null &&
                                 t.Taleps.Where(x => x.Durum == CommonStatus.Active).Count() != 0
                                   ? true : false,
                    Id = t.Id,
                    Ad = t.Ad,
                    DepoId = t.DepoId.HasValue ? t.DepoId.Value : 0,
                    DepoAd = t.Depo == null ? "-" : t.Depo.Ad,
                    TeslimatYer = t.TeslimatYer ?? (t.Depo != null ? t.Depo.Ad : "-"),
                    TeslimatAdres = t.TeslimatAdres ?? (t.Depo != null ? t.Depo.Adres : "-"),
                    TeslimatTelefon = t.TeslimatTelefon ?? (t.Depo != null ? t.Depo.Telefon : "-"),
                    EnumTalepDurum = t.EnumTalepDurum,
                    No = $"{t.No}-{t.TalepNo}",
                    TeklifSonTarih = t.TeklifSonTarih,
                    TeklifTarih = t.TeklifTarih,
                    SantiyeAd = t.Santiye.Ad,
                    SonTarih = t.SonTarih,
                    TalepEdenPersonel = u.AdSoyad,
                    SirketId = t.SirketId,    // This might be 0 for sub‐talep
                    UstTalepId = t.UstTalepId,
                    Tarih = t.Tarih
                }
            ).FirstOrDefaultAsync(cancellationToken);

            // ------------------------------------------------
            // ADD THIS PATCH: If it's an alt‐talep and .SirketId == 0,
            // then go fetch the parent's sirketId
            // ------------------------------------------------
            if (data != null && (data.SirketId == 0 || data.SirketId == null) && data.UstTalepId != null)
            {
                var parentSirketId = await _talepReadRepository.Query
                    .AsNoTracking()
                    .Where(x => x.Id == data.UstTalepId)
                    .Select(x => x.SirketId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (parentSirketId != null && parentSirketId > 0)
                {
                    data.SirketId = parentSirketId.Value;
                }
            }

            return data;
        }
        public async Task<(int totalCount, List<TalepFilterListVM> datas)> GetFilterAsync(int page, int size, string? query, bool isTeklif, TalepsSearchModel searchModel, CancellationToken cancellationToken)
        {
            User? _user = await _userManager.Users.Where(x => x.Id == _adminUser.id).FirstOrDefaultAsync();

            IQueryable<Talep> _filterQuery = _talepReadRepository.Query.AsNoTracking();

            var _isSatisGm = await IsRoleControlByUserIdAsync(_user, "SatinAlmaMudur");
            var _isUstYonetici = await IsRoleControlByUserIdAsync(_user, "UstYonetici");
            var _isSantiyeSef = await IsRoleControlByUserIdAsync(_user, "SantiyeSef");

            if (_isSatisGm) // Satis GM ise taslak durumu dışında hepsini görsün !
                if (!isTeklif)
                    _filterQuery = _filterQuery.Where(x => x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Taslak && x.UstTalepId == null);
                else
                    _filterQuery = _filterQuery.Where(x =>
                    x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Taslak &&
                    x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Talep &&
                    x.UstTalepId != null);
            else if (_isUstYonetici)
            {
                _filterQuery = _filterQuery.Where(x =>
                    x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Taslak &&
                    x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Talep &&
                    x.UstTalepId != null);
            }
            else if (_isSantiyeSef)
            {
                //_filterQuery = _filterQuery.Include(i => i.Santiye);
                _filterQuery = _filterQuery.Where(x =>
                    x.Santiye.UserId == _adminUser.id &&
                    //x.EnumTalepDurum == Domain.Enums.EnumTalepDurum.Taslak &&
                    //x.EnumTalepDurum == Domain.Enums.EnumTalepDurum.Talep &&
                    x.UstTalepId == null
                    );
            }
            else
            {
                var _isSatisPersonel = await IsRoleControlByUserIdAsync(_user, "SatinAlmaUzman");
                if (_isSatisPersonel)
                {
                    _filterQuery = _filterQuery.Where(x =>
                    x.EnumTalepDurum != Domain.Enums.EnumTalepDurum.Taslak &&
                    x.TalepUsers.Any(a => a.UserId == _adminUser.id) &&
                    x.UstTalepId != null
                    );
                }
                else
                    _filterQuery = _filterQuery.Where(x => (long)x.EkleyenId == (long)_adminUser.id); // ToDo
            }

            if (searchModel != null)
            {
                if (searchModel.Ad != null)
                    _filterQuery = _filterQuery.Where(x => x.Ad.ToLower().Contains(searchModel.Ad.ToLower()));
                if (searchModel.TalepTeklifNo != null)
                    _filterQuery = _filterQuery.Where(x => x.TalepTeklifs.Any(a => a.TalepTeklifNo == searchModel.TalepTeklifNo));
                if (searchModel.TalepNo != null)
                {
                    long.TryParse(searchModel.TalepNo, out long _resultTalepNo);
                    _filterQuery = _filterQuery.Where(x => x.TalepNo == _resultTalepNo); // Convert.ToSingle(searchModel.TalepNo));
                }
                if (searchModel.No != null)
                    _filterQuery = _filterQuery.Where(x => x.No == searchModel.No);
                if (searchModel.TeklifNo != null)
                    _filterQuery = _filterQuery.Where(x => x.Taleps.Any(a => a.TalepNo == searchModel.TeklifNo));
                if (searchModel.Durum != 0)
                {
                    if (searchModel.Durum != 1)
                        _filterQuery = _filterQuery.Where(x => x.EnumTalepDurum == (EnumTalepDurum)searchModel.Durum);
                }
                else
                {
                    _filterQuery = _filterQuery.Where(x => x.EnumTalepDurum != EnumTalepDurum.TalepRed &&
                       x.EnumTalepDurum != EnumTalepDurum.TalepTamamlandi
                       );
                }
                if (searchModel.SantiyeId != null && searchModel.SantiyeId != 0)
                    _filterQuery = _filterQuery.Where(x => x.SantiyeId == searchModel.SantiyeId);
                if (searchModel.DepoId != null && searchModel.DepoId != 0)
                    _filterQuery = _filterQuery.Where(x => x.DepoId == searchModel.DepoId);

                if (searchModel.Tarih != null && searchModel.SonTarih == null)
                    _filterQuery = _filterQuery.Where(x => x.EklemeTarih.Date >= searchModel.Tarih.Value.Date);
                if (searchModel.SonTarih != null && searchModel.Tarih == null)
                    _filterQuery = _filterQuery.Where(x => x.EklemeTarih.Date <= searchModel.SonTarih.Value.Date);
                if (searchModel.SonTarih != null && searchModel.Tarih != null)
                    _filterQuery = _filterQuery.Where(x =>
                    x.EklemeTarih.Date >= searchModel.Tarih.Value.Date &&
                    x.EklemeTarih.Date <= searchModel.SonTarih.Value.Date);
            }

            int totalCount = await _filterQuery.CountAsync();

            var _userQuery = _userManager.Users.AsNoTracking();

            _filterQuery = _filterQuery
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .Include(i => i.Santiye)
                .Include(i => i.Depo)
                .Include(i => i.TalepTeklifs)
                .Include(i => i.TalepTedarikcis);

            _filterQuery = _filterQuery.OrderByDescending(o => o.EklemeTarih);

            var datas = await _filterQuery.Join(
                _userQuery,
                t => t.EkleyenId,
                u => u.Id,
                (t, u) => new TalepFilterListVM
                {
                    EnumTalepTip = t.EnumTalepTip,
                    Id = t.Id,
                    Ad = t.Ad,
                    DepoAd = t.Depo == null ? "-" : t.Depo.Ad,
                    EnumTalepDurum = t.EnumTalepDurum,
                    No = t.No,
                    TalepNo = $"{t.TalepNo}",
                    SantiyeAd = t.Santiye.Ad,
                    SonTarih = t.SonTarih,
                    TalepEdenPersonel = u.AdSoyad,
                    Tarih = t.Tarih,
                    GelenTeklif = t.TalepTeklifs != null ? t.TalepTeklifs.Count() : 0,
                    TedarikciSayi = t.TalepTedarikcis != null ? t.TalepTedarikcis.Count() : 0,
                    AltTaleps = t.Taleps.Select(tt => new TalepFilterAltTalepListVM
                    {
                        TalepNo = $"{tt.TalepNo}",
                        EnumTalepDurum = tt.EnumTalepDurum
                    }).ToList()
                })
                .ToListAsync();
            #region ESKI
            //var datas = await _filterQuery
            //    .Skip(page * size)
            //    .Take(size)
            //    .Include(i => i.Santiye)
            //    .Include(i => i.Depo)
            //    .ToListAsync();
            #endregion
            return (totalCount, datas);
        }

        public async Task<(bool result, long id)> CreateAsync(Talep model, CancellationToken cancellationToken)
        {
            //model.Guid = $"{Guid.NewGuid().ToString()}-{Guid.NewGuid().ToString()}";
            (bool result, Talep entity) result = new();
            try
            {
                //var _NO = await _talepReadRepository.Query.AsNoTracking().MaxAsync(m => m.TalepNo);
                //model.TalepNo = (_NO + 1) == _NO ? (_NO + 1) + 1 : (_NO + 1);
                result = await _talepWriteRepository.InsertAsync(model, cancellationToken);

                TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(EnumTalepDetay.TalepCreated, model.EnumTalepDurum, _adminUser.id);
                model.TalepDetays = new List<TalepDetay>(); // ToDo - Talep eklendi.
                model.TalepDetays.Add(_talepDetay);

                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new Talep() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        public async Task<TalepSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var data = await _talepReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == id)
                .Include(i => i.TalepMalzemes)
                .Select(s => new TalepSingleVM
                {
                    Id = s.Id,
                    Aciklama = s.Aciklama,
                    Ad = s.Ad,
                    DepoId = s.DepoId,
                    EnumTalepDurum = s.EnumTalepDurum,
                    IsMail = s.IsMail,
                    IsSms = s.IsSms,
                    No = s.No,
                    SantiyeId = s.SantiyeId,
                    SirketId = s.SirketId,
                    SonTarih = s.SonTarih,
                    Tarih = s.Tarih,
                    TeslimatAdres = s.TeslimatAdres,
                    TeslimatYer = s.TeslimatYer,
                    EnumTalepTip = s.EnumTalepTip,
                    TalepMalzemes = s.TalepMalzemes.Select(tm => new TalepMalzemeSingleVM
                    {
                        Id = tm.Id,
                        Aciklama = tm.Aciklama,
                        Ad = tm.Ad,
                        Kod = tm.Kod,
                        EnumBirim = tm.EnumBirim,
                        EnumMalzemeDurum = tm.EnumMalzemeDurum,
                        MalzemeId = tm.MalzemeId,
                        Miktar = tm.Miktar,
                        TalepId = tm.TalepId
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);


            return data;
        }

        public async Task<bool> UpdateAsync(Talep model, CancellationToken cancellationToken)
        {
            bool result = false;
            try
            {
                result = await _talepWriteRepository.UpdateAsync(model);

                TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(
                    model.EnumTalepDurum == EnumTalepDurum.Talep ? EnumTalepDetay.TalepDone : EnumTalepDetay.TalepUpdated,
                    model.EnumTalepDurum, _adminUser.id);
                model.TalepDetays = new List<TalepDetay>(); // ToDo - Talep güncellendi. / Talep yapıldı.
                model.TalepDetays.Add(_talepDetay);

                if (result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result = false;
                throw;
            }
            return result;
        }

        public async Task<bool> UpdateAsync(long id, TalepTeklifUpdateModel model, CancellationToken cancellationToken)
        {
            bool result = false;
            Talep? talep = await _talepReadRepository.Query.AsTracking()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync(cancellationToken);
            try
            {
                if (talep == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
                talep.TeslimatAdres = model.TeslimatAdres;
                talep.TeslimatYer = model.TeslimatYer;
                talep.TeslimatTelefon = model.TeslimatTelefon;
                talep.TeklifTarih = model.TeklifTarih;
                talep.TeklifSonTarih = model.TeklifSonTarih;
                talep.SirketId = model.SirketId;
                //talep.EnumTalepTip = model.enu
                // result = await _talepWriteRepository.UpdateAsync(model);
                #region Teklif Detay
                TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(EnumTalepDetay.TalepTeklifUpdated, talep.EnumTalepDurum, _adminUser.id);
                talep.TalepDetays = new List<TalepDetay>(); // ToDo - Talep Teklif bilgileri güncellendi.
                talep.TalepDetays.Add(_talepDetay);
                #endregion
                int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
                result = true;
            }
            catch (Exception ex)
            {
                result = false;
                throw;
            }
            return result;
        }

        public async Task<(bool result, List<TalepTeklifTedarikciVM> datas, string talepAd)> CreateTalepTedarikcisAsync(long talepId, List<TalepTedarikciListVM> tedarikcis, bool isTeklifEkle, string aciklama, CancellationToken cancellationToken)
        {
            List<TalepTeklifTedarikciVM> _result = new();
            bool result = false;
            Talep? talep = await _talepReadRepository.Query.AsTracking()
                .Where(x => x.Id == talepId)
                .Include(i => i.TalepTedarikcis)
                .FirstOrDefaultAsync(cancellationToken);
            try
            {
                if (talep == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");

                if (talep.TalepTedarikcis == null)
                    talep.TalepTedarikcis = new List<TalepTedarikci>();

                foreach (var item in tedarikcis)
                {
                    #region TEDARİKÇİ KONTROL VARDI - KALDIRDIM !
                    //if (!talep.TalepTedarikcis.Any(x => x.TedarikciId == item.Id))
                    //{
                    //    talep.TalepTedarikcis.Add(new()
                    //    {
                    //        TalepGuid = talep.TalepGuid,
                    //        TalepId = talep.Id,
                    //        TedarikciGuid = item.TedarikciGuid,
                    //        TedarikciId = item.Id,
                    //        EkleyenId = _adminUser.id
                    //    });

                    //    _result.Add(new()
                    //    {
                    //        Ad = item.Ad,
                    //        Email = item.Email,
                    //        TalepGuid = talep.TalepGuid,
                    //        TedarikciGuid = item.TedarikciGuid
                    //    });
                    //    talep.EnumTalepDurum = Domain.Enums.EnumTalepDurum.TalepOnay;
                    //}
                    #endregion
                    talep.TalepTedarikcis.Add(new()
                    {
                        TalepGuid = talep.TalepGuid,
                        TalepId = talep.Id,
                        TedarikciGuid = item.TedarikciGuid,
                        TedarikciId = item.Id,
                        EkleyenId = _adminUser.id
                    });

                    _result.Add(new()
                    {
                        Ad = item.Ad,
                        Email = item.Email,
                        TalepGuid = talep.TalepGuid,
                        TedarikciGuid = item.TedarikciGuid
                    });
                    if (!isTeklifEkle)
                        talep.EnumTalepDurum = Domain.Enums.EnumTalepDurum.TalepOnay;
                }

                TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(aciklama, talep.EnumTalepDurum, _adminUser.id);
                talep.TalepDetays = new List<TalepDetay>(); // ToDo - Talep tedarikçilere gönderildi.
                talep.TalepDetays.Add(_talepDetay);

                int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
                result = true;
            }
            catch (Exception ex)
            {
                result = false;
                throw;
            }
            return (result, _result, talep.Ad);
        }

        public async Task<TalepTeklifSingleVM> GetTalepTeklifByTedarikciGuidAndTalepGuidAsync(string talepGuid, string tedarikciGuid, CancellationToken cancellationToken)
        {
            // Include Santiye in the query to make sure we have santiye details
            Talep? talep = await _talepReadRepository.Query
                .AsNoTracking()
                .Include(i => i.TalepTedarikcis)
                    .ThenInclude(i => i.Tedarikci)
                .Include(i => i.TalepDokumans.Where(x => x.IsFirmaGorsun))
                .Include(i => i.Sirket)
                .Include(i => i.Santiye)  // Make sure to include Santiye 
                .Include(i => i.Depo)     // Include Depo for teslimat info fallback
                .Where(x =>
                    x.TalepGuid == talepGuid &&
                    x.TalepTedarikcis.Any(tt =>
                        tt.TedarikciGuid == tedarikciGuid
                        && tt.TalepGuid == talepGuid))
                .FirstOrDefaultAsync(cancellationToken);

            // Error handling remains the same
            if (talep == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");

            if (talep.TeklifSonTarih.HasValue && talep.TeklifSonTarih.Value.Date < DateTime.Now.Date)
                throw new BaseException(StatusCodes.Status510NotExtended, "Başvuru süresi geçmiştir.");

            if (talep.EnumTalepDurum == EnumTalepDurum.TalepSatisUstYonetici ||
                talep.EnumTalepDurum == EnumTalepDurum.TalepSatisMudurOnay ||
                talep.EnumTalepDurum == EnumTalepDurum.TalepSatisPersonelOnay ||
                talep.EnumTalepDurum == EnumTalepDurum.TalepTeklifSiparis ||
                talep.EnumTalepDurum == EnumTalepDurum.TalepTamamlandi)
            {
                throw new BaseException(StatusCodes.Status510NotExtended, "Başvuru süresi geçmiştir.");
            }

            var _tedarikci = talep.TalepTedarikcis
                .FirstOrDefault(x => x.TedarikciGuid == tedarikciGuid);

            if (_tedarikci == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");

            // NEW CODE: Handle alt-Talep records by fetching parent Sirket if needed
            if ((talep.SirketId == null || talep.SirketId == 0) && talep.UstTalepId.HasValue)
            {
                var parentTalep = await _talepReadRepository.Query
                    .AsNoTracking()
                    .Include(i => i.Sirket)
                    .Where(x => x.Id == talep.UstTalepId.Value)
                    .FirstOrDefaultAsync(cancellationToken);

                if (parentTalep != null && parentTalep.SirketId.HasValue && parentTalep.SirketId > 0)
                {
                    talep.SirketId = parentTalep.SirketId;
                    // If parent has a Sirket but current talep doesn't, use the parent's Sirket
                    if (talep.Sirket == null && parentTalep.Sirket != null)
                    {
                        talep.Sirket = parentTalep.Sirket;
                    }
                }
            }

            var _talepMalzemes = await _talepMalzemeService
                .GetTalepMalzemesByIdAsync(talep.Id, cancellationToken);

            // Create a default Sirket object if not available
            var defaultSirket = new
            {
                Ad = "Bilgi Bulunamadı",
                Adres = "Bilgi Bulunamadı",
                VergiDaire = "Bilgi Bulunamadı",
                VergiNo = "Bilgi Bulunamadı"
            };

            // Improved result mapping with better fallbacks
            TalepTeklifSingleVM resultVM = new()
            {
                // Company (Sirket) details with fallbacks
                SirketAd = talep.Sirket?.Ad ?? defaultSirket.Ad,
                SirketAdres = talep.Sirket?.Adres ?? defaultSirket.Adres,
                SirketVergiDaire = talep.Sirket?.VergiDaire ?? defaultSirket.VergiDaire,
                SirketVergiNo = talep.Sirket?.VergiNo ?? defaultSirket.VergiNo,

                // Tedarikci details
                TedarikciAd = _tedarikci.Tedarikci?.Ad ?? "",

                // Teslimat details - use direct properties first, then fall back to Depo
                TeslimatAdres = !string.IsNullOrEmpty(talep.TeslimatAdres) ? talep.TeslimatAdres : (talep.Depo?.Adres ?? ""),
                TeslimatTelefon = !string.IsNullOrEmpty(talep.TeslimatTelefon) ? talep.TeslimatTelefon : (talep.Depo?.Telefon ?? ""),
                TeslimatYer = !string.IsNullOrEmpty(talep.TeslimatYer) ? talep.TeslimatYer : (talep.Depo?.Ad ?? ""),

                // Date details - use the talep's original dates if TeklifTarih/TeklifSonTarih are null
                Tarih = talep.TeklifTarih ?? talep.Tarih,
                SonTarih = talep.TeklifSonTarih ?? talep.SonTarih,

                // Add Santiye details for fallback
                SantiyeAd = talep.Santiye?.Ad ?? "",
                SantiyeAdres = talep.Santiye?.Adres ?? "",

                // Other standard fields
                IsNakliye = false,  // defaulted
                TalepId = talep.Id,
                TedarikciId = _tedarikci.TedarikciId,
                TeslimTarih = DateTime.Now,

                // Documents
                TalepDokumans = talep.TalepDokumans != null && talep.TalepDokumans.Count > 0
                    ? talep.TalepDokumans.Select(s => new TalepTeklifDokumanListVM
                    {
                        Ad = s.Ad,
                        Path = s.Path
                    }).ToList()
                    : new List<TalepTeklifDokumanListVM>(),

                // Initialize empty malzeme list
                TalepMalzemes = new List<TalepTeklifMalzemeListVM>()
            };

            // Populate malzeme items
            foreach (var item in _talepMalzemes)
            {
                // Initialize each malzeme item
                resultVM.TalepMalzemes.Add(new TalepTeklifMalzemeListVM
                {
                    Aciklama = item.Aciklama ?? "",
                    AciklamaTedarikci = "",
                    BirimFiyat = 0,
                    EnumBirim = item.EnumBirim,
                    EnumOdemeSekli = EnumOdemeSekli.Nakit,
                    EnumVade = EnumVade.Iki,
                    EnumKdv = EnumKdv.Kdv0,
                    Kdv = 0,
                    Ad = item.Ad ?? "",
                    Marka = "",
                    Miktar = item.Miktar,
                    TalepMalzemeId = item.Id,
                    TalepTeklifId = 0,
                    ToplamFiyat = 0,
                    UstTalepId = item.TalepId,
                    EnumParaBirim = EnumParaBirim.TL
                });
            }

            return resultVM;
        }

        public async Task<bool> CheckTalepAsync(long talepId, EnumTalepDurum enumTalepDurum, string? aciklama, CancellationToken cancellationToken)
        {
            int count = 0;
            try
            {
                var talep = await _talepWriteRepository.Query.AsTracking()
                .Where(x => x.Id == talepId)
                .FirstOrDefaultAsync();
                if (talep == null)
                    throw new BaseException(StatusCodes.Status500InternalServerError, "Kayıt bulunamadı.");
                talep.EnumTalepDurum = enumTalepDurum;
                var _aciklama = BaseEnum.GetEnumTalepDurumName(enumTalepDurum);
                TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(
                    aciklama != null ? $"{_aciklama} - {aciklama}" : _aciklama,
                    talep.EnumTalepDurum,
                    _adminUser.id);
                talep.TalepDetays = new List<TalepDetay>(); // ToDo - Talep güncellendi.
                talep.TalepDetays.Add(_talepDetay);
                count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception)
            {
                count = 0;
                throw;
            }
            return count != 0 ? true : false;
        }
    }
}
