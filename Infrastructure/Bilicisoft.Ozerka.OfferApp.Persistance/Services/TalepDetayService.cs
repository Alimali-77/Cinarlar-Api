using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDetays;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepDetays;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepDetayService : ITalepDetayService
    {
        //private readonly ITalepService _talepService;
        private readonly UserManager<User> _userManager;
        private readonly ITalepDetayReadRepository _talepDetayReadRepository;
        private readonly IUnitOfWork _unitOfWork;
        public (long id, string userName) _adminUser { get; set; }
        public TalepDetayService(
            //ITalepService talepService,
            IClientUtility clientUtility,
            UserManager<User> userManager, ITalepDetayReadRepository talepDetayReadRepository, IUnitOfWork unitOfWork)
        {
            //_talepService = talepService;
            _talepDetayReadRepository = talepDetayReadRepository;
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _adminUser = clientUtility.GetAdminUser();
        }

        public async Task<TalepDetay> SetTalepDetayAsync(EnumTalepDetay enumTalepDetay, EnumTalepDurum enumTalepDurum, long ekleyenId)
        {
            string _aciklama = BaseEnum.GetEnumTalepDetayName(enumTalepDetay);
            TalepDetay model = new TalepDetay
            {
                Aciklama = _aciklama,
                EnumTalepDurum = enumTalepDurum,
                EkleyenId = ekleyenId
            };
            return await Task.FromResult(model);
        }

        public async Task<TalepDetay> SetTalepDetayAsync(string aciklama, EnumTalepDurum enumTalepDurum, long ekleyenId)
        {
            TalepDetay model = new TalepDetay
            {
                Aciklama = aciklama,
                EnumTalepDurum = enumTalepDurum,
                EkleyenId = ekleyenId
            };
            return await Task.FromResult(model);
        }

        public async Task<List<TalepDetayListVM>> GetsByTalepIdAsync(long talepId, long ustTalepId, CancellationToken cancellationToken)
        {
            var _userQuery = _userManager.Users.AsNoTracking();
            var _talepDetayQuery = _talepDetayReadRepository.Query.AsNoTracking().Where(x => x.TalepId == talepId || x.TalepId == ustTalepId);

            var datas = await _talepDetayQuery.Join(
                    _userQuery,
                    t => t.EkleyenId,
                    u => u.Id,
                    (t, u) => new TalepDetayListVM
                    {
                        Aciklama = t.Aciklama,
                        AdSoyad = u.AdSoyad,
                        EnumTalepDurum = t.EnumTalepDurum,
                        Tarih = t.EklemeTarih
                    })
                .OrderByDescending(o => o.Tarih)
                .ToListAsync(cancellationToken);
            return datas;
        }

        public async Task<(int totalCount, List<TalepDetayBildirimListVM> datas)> GetTalepDetaysBildirimAsync(CancellationToken cancellationToken)
        {
            // ToDo - Rollere göre işlem yapılacak burada - Yetkisi yoksa bu ekran olmasın.
            // Son 5 gün içerisinde gelen bildirimlerin kısıtlanması işlemi
            DateTime endDate = DateTime.Now;
            DateTime firstDate = endDate.AddDays(-5);

            var _isUzman = true;
            var _isMudurOrUstYonetici = false;

            User? _user = await _userManager.Users.Where(x => x.Id == _adminUser.id).FirstOrDefaultAsync();
            var _userRoles = await _userManager.GetRolesAsync(_user);

            var _userQuery = _userManager.Users.AsNoTracking();

            var _talepDetayQuery = _talepDetayReadRepository.Query.AsNoTracking()
                .Where(x => x.EklemeTarih.Date >= firstDate.Date && x.EklemeTarih.Date <= endDate.Date);

            if (_userRoles.Any(a => a == "SatinAlmaUzman"))
            {
                _talepDetayQuery = _talepDetayQuery.Where(x => x.Talep.TalepUsers.Any(a => a.UserId == _adminUser.id));
            }
            else if (_userRoles.Any(a => a == "SatinAlmaMudur") || _userRoles.Any(a => a == "UstYonetici"))
            {
                _talepDetayQuery = _talepDetayQuery.Where(x => x.Durum == CommonStatus.Active);
            }
            else if (_userRoles.Any(a => a == "Kullanici"))
            {
                _talepDetayQuery = _talepDetayQuery.Where(x => x.Talep.Talep1.EkleyenId == _adminUser.id);
            }
            else
            {
                return (0, new List<TalepDetayBildirimListVM>());
            }

            int totalCount = await _talepDetayQuery.CountAsync();

            var datas = await _talepDetayQuery.Join(
                    _userQuery,
                    t => t.EkleyenId,
                    u => u.Id,
                    (t, u) => new TalepDetayBildirimListVM
                    {
                        UstTalepId = t.Talep.UstTalepId,
                        IsTeklif = t.Talep.UstTalepId == null ? false : true,
                        TalepId = t.TalepId,
                        Aciklama = $"{t.Talep.EnumTalepTip.ToString()}-{t.Talep.No} - {t.Aciklama}",
                        AdSoyad = u.AdSoyad,
                        EnumTalepDurum = t.EnumTalepDurum,
                        Tarih = t.EklemeTarih
                    })
                .OrderByDescending(o => o.Tarih)
                .Take(25)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }
    }
}
