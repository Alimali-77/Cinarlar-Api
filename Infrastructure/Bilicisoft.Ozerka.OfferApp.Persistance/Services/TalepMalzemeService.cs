using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Taleps;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepMalzemeService : ITalepMalzemeService
    {
        private readonly ITalepDetayService _talepDetayService;
        private readonly ITalepWriteRepository _talepWriteRepository;
        private readonly ITalepMalzemeReadRepository _talepMalzemeReadRepository;
        private readonly ITalepMalzemeWriteRepository _talepMalzemeWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<User> _userManager;
        public (long id, string userName) _adminUser { get; set; }
        public TalepMalzemeService(
            ITalepDetayService talepDetayService,
            ITalepWriteRepository talepWriteRepository,
            IClientUtility clientUtility,
            UserManager<User> userManager,
            ITalepMalzemeReadRepository talepMalzemeReadRepository,
            ITalepMalzemeWriteRepository talepMalzemeWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _talepDetayService = talepDetayService;
            _talepWriteRepository = talepWriteRepository;
            _talepMalzemeReadRepository = talepMalzemeReadRepository;
            _talepMalzemeWriteRepository = talepMalzemeWriteRepository;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _adminUser = clientUtility.GetAdminUser();
        }

        private async Task<bool> IsRoleSatisGmByUserIdAsync(long userId)
        {
            User? _user = await _userManager.Users.Where(x => x.Id == userId).FirstOrDefaultAsync();
            if (_user == null)
                return false;
            var _userRoles = await _userManager.GetRolesAsync(_user);
            return _userRoles.Any(a => a == "SatinAlmaMudur" || a == "UstYonetici");
        }

        // Talep - Alt Talep control metodu
        private async Task<(bool isAltTalep, Talep talep)> ControlDenemeAsync(long talepId, long userId)
        {
            // 1. Alt Talep var mı ?
            var _altTaleps = await _talepWriteRepository.Query.AsTracking()
                .Where(x => x.UstTalepId == talepId)
                .Include(i => i.TalepUsers)
                .ToListAsync();
            if (_altTaleps.Count != 0)
            {
                // 2. Alt talep varsa, bu user ın alt talebi var mı ?
                var _cntrl = _altTaleps.Where(x => x.TalepUsers.Any(a => a.UserId == userId)).FirstOrDefault();
                if (_cntrl != null)
                {
                    // alt taleplerde yetkili bu adam
                    return (false, _cntrl);
                }
                else
                {
                    // Alt talep oluşturabilir.
                    return (true, new());
                }
            }
            else
            {
                // Alt talep oluşturabilir.
                return (true, new());
            }
        }

        public async Task<bool> AssignTalepMalzemesAsync(long talepId, bool isAssign, List<long> talepMalzemeIds, long userId, CancellationToken cancellationToken)
        {
            Talep? _talep = await _talepWriteRepository.Query.AsTracking()
                .Where(x => x.Id == talepId)
                .Include(i => i.TalepUsers)
                .FirstOrDefaultAsync();

            try
            {
                Talep _altTalep = new();
                (bool result, Talep talep) _altTalepResult = new();
                var _controlAltTalep = await ControlDenemeAsync(talepId, userId);
                if (isAssign && _controlAltTalep.isAltTalep)
                {
                    var _NO = await _talepWriteRepository.Query.AsNoTracking().MaxAsync(m => m.TalepNo);
                    // Atama işlemi ise, yeni talep oluştur.
                    _altTalep = new Talep()
                    {
                        TalepNo = (_NO + 1) == _NO ? (_NO + 1) + 1 : (_NO + 1),
                        EnumTalepTip = _talep.EnumTalepTip,
                        TalepGuid = $"{Guid.NewGuid().ToString()}-{Guid.NewGuid().ToString()}",
                        Ad = _talep.Ad,
                        Aciklama = _talep.Aciklama,
                        DepoId = _talep.DepoId,
                        Durum = _talep.Durum,
                        EnumTalepDurum = EnumTalepDurum.TalepAtama,
                        EkleyenId = _talep.EkleyenId,
                        IsMail = _talep.IsMail,
                        IsSms = _talep.IsSms,
                        SantiyeId = _talep.SantiyeId,
                        No = _talep.No,
                        SonTarih = _talep.SonTarih,
                        Tarih = _talep.Tarih,
                        UstTalepId = _talep.Id
                    };
                    //_altTalep = _talep;
                    //_altTalep.UstTalepId = _talep.Id;
                    //_altTalep.Id = 0;
                    _altTalep.TalepUsers = new List<TalepUser>();

                    _altTalepResult = await _talepWriteRepository.InsertAsync(_altTalep);
                    int _count = await _unitOfWork.SaveChangesAsync();

                    //#region Talep Detay
                    //TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(EnumTalepDetay.TalepTeklifCreated, _altTalep.EnumTalepDurum, _adminUser.id);
                    //_altTalep.TalepDetays = new List<TalepDetay>(); // ToDo - Talep Teklif oluşturma.
                    //_altTalep.TalepDetays.Add(_talepDetay);
                    //#endregion

                }
                else if (isAssign && !_controlAltTalep.isAltTalep)
                {
                    _altTalep = _controlAltTalep.talep;
                    _altTalepResult = new() { result = true, talep = _altTalep };
                }
                else
                {

                }

                var _filterQuery = _talepMalzemeReadRepository.Query
                    .AsTracking(); // İzlenebilir entity

                _filterQuery = _filterQuery.Where(x => talepMalzemeIds.Any(a => a == x.Id));
                var datas = await _filterQuery.ToListAsync();
                foreach (var item in datas)
                {
                    if (isAssign)
                    {
                        item.AltTalepId = _altTalepResult.talep.Id;
                        item.UserId = userId;
                        item.EnumMalzemeDurum = EnumMalzemeDurum.Atandi;
                    }
                    else
                        item.EnumMalzemeDurum = EnumMalzemeDurum.Red;
                }

                if (_talep != null && isAssign)
                {
                    //if (!_talep.TalepUsers.Any(a => a.UserId == userId))
                    //    _talep.TalepUsers.Add(new() { TalepId = _talep.Id, UserId = userId, EkleyenId = _adminUser.id });
                    if (!_altTalep.TalepUsers.Any(a => a.UserId == userId))
                    {
                        _altTalep.TalepUsers.Add(new() { TalepId = _altTalepResult.talep.Id, UserId = userId, EkleyenId = _adminUser.id });
                        #region Talep Detay
                        TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(EnumTalepDetay.TalepAssign, _altTalep.EnumTalepDurum, _adminUser.id);
                        _altTalep.TalepDetays = new List<TalepDetay>(); // ToDo - Talep atandı.
                        _altTalep.TalepDetays.Add(_talepDetay);
                        #endregion
                    }
                }
            }

            catch (Exception ex)
            {

                throw;
            }

            int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return count == 0 ? false : true;
        }

        public async Task<(bool result, long id)> CreateAsync(TalepMalzeme model, string textMiktar, CancellationToken cancellationToken)
        {
            (bool result, TalepMalzeme entity) result = new();
            // float !
            double s11 = double.Parse(textMiktar, CultureInfo.GetCultureInfo("tr-TR"));
            string formattedResult = s11.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
            double s1 = double.Parse(formattedResult, CultureInfo.GetCultureInfo("tr-TR"));
            model.Miktar = s1;

            try
            {
                result = await _talepMalzemeWriteRepository.InsertAsync(model, cancellationToken);
                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new TalepMalzeme() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        public async Task<(int totalCount, List<TalepMalzeme> datas)> GetFilterAsync(int page, int size, int talepId, CancellationToken cancellationToken)
        {
            IQueryable<TalepMalzeme> filterQuery = _talepMalzemeReadRepository.Query.AsNoTracking();
            filterQuery = filterQuery.Where(x => x.TalepId == talepId);
            int totalCount = await filterQuery.CountAsync();
            var datas = await filterQuery
                .Skip(page * size)
                .Take(size)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<(int totalCount, List<TalepMalzemeListVM> datas)> GetTalepMalzemesByTalepIdAsync(int page, int size, long talepId, bool isAll, bool isTeklif, CancellationToken cancellationToken)
        {
            IQueryable<TalepMalzeme> filterQuery = _talepMalzemeReadRepository.Query.AsNoTracking();
            var _isAll = await IsRoleSatisGmByUserIdAsync(_adminUser.id);
            if (!_isAll)
            {
                filterQuery = filterQuery.Where(x => x.AltTalepId == talepId);
                filterQuery = filterQuery.Where(x => x.UserId == _adminUser.id);
            }
            else
            {
                if (isTeklif)
                    filterQuery = filterQuery.Where(x => x.AltTalepId == talepId); // ToDo - eskiden - filterQuery = filterQuery.Where(x => x.TalepId == talepId); 
                else
                    filterQuery = filterQuery.Where(x => x.TalepId == talepId);
            }
            int totalCount = await filterQuery.CountAsync();
            var datas = await filterQuery
                .Skip(page * size)
                .Take(size)
                .Select(tm => new TalepMalzemeListVM
                {
                    Aciklama = tm.Aciklama,
                    Ad = tm.Ad,
                    EnumBirim = tm.EnumBirim,
                    EnumMalzemeDurum = tm.EnumMalzemeDurum,
                    Miktar = tm.Miktar,
                    MalzemeId = tm.MalzemeId,
                    Kod = tm.Kod,
                    Id = tm.Id,
                    TalepId = tm.TalepId,
                    UserId = tm.UserId == null ? 0 : tm.UserId,
                    PersonelAdSoyad = tm.User == null ? "-" : tm.User.AdSoyad
                })
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<bool> UpdateAsync(TalepMalzeme model, string textMiktar, CancellationToken cancellationToken)
        {
            bool result = false;
            try
            {
                // float !
                double s11 = double.Parse(textMiktar, CultureInfo.GetCultureInfo("tr-TR"));
                string formattedResult = s11.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
                double s1 = double.Parse(formattedResult, CultureInfo.GetCultureInfo("tr-TR"));
                model.Miktar = s1;

                // 9.578.400.000,49
                // 9.578.400.000,491
                // 35,698

                result = await _talepMalzemeWriteRepository.UpdateAsync(model);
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

        public async Task<List<long>> GetTalepKategorisByTalepIdAsync(long talepId, CancellationToken cancellationToken)
        {
            var talepMalzemeKategoris = await _talepMalzemeReadRepository.Query.AsNoTracking()
                .Where(x => x.AltTalepId == talepId)
                .Include(i => i.Malzeme)
                .Select(s => s.Malzeme.KategoriId)
                .ToListAsync();

            return talepMalzemeKategoris.Distinct().ToList();
        }

        public async Task<List<TalepMalzeme>> GetTalepMalzemesByIdAsync(long talepId, CancellationToken cancellationToken)
        {
            var datas = await _talepMalzemeReadRepository.Query.AsNoTracking()
                .Where(x => x.AltTalepId == talepId && x.EnumMalzemeDurum != EnumMalzemeDurum.Red)
                .ToListAsync(cancellationToken);
            return datas;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            bool result = true;
            try
            {
                var talepMalzeme = await _talepMalzemeWriteRepository.Query.AsNoTracking().Where(x => x.Id == id).FirstOrDefaultAsync();
                if (talepMalzeme == null)
                    throw new NotImplementedException();
                result = await _talepMalzemeWriteRepository.RemoveAsync(id);
                int count = await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception e)
            {
                result = false;
                throw;
            }
            return result;
        }

    }
}
