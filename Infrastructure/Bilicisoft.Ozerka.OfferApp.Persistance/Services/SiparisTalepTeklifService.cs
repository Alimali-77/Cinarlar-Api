using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.ParaBirim;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.X86;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class SiparisTalepTeklifService : ISiparisTalepTeklifService
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly ITalepService _talepService;
        private readonly IParaBirimService _paraBirimService;
        private readonly ITalepWriteRepository _talepWriteRepository;
        private readonly ITalepMalzemeDetayService _talepMalzemeDetayService;
        private readonly IStokService _stokService;
        private readonly ITalepMalzemeDetayKontrolService _talepMalzemeDetayKontrolService;
        private readonly UserManager<User> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISiparisTalepTeklifReadRepository _siparisTalepTeklifReadRepository;
        private readonly ISiparisTalepTeklifWriteRepository _siparisTalepTeklifWriteRepository;
        public (long id, string userName) _adminUser { get; set; }
        public SiparisTalepTeklifService(
            ITalepTeklifService talepTeklifService,
            ITalepService talepService,
            IParaBirimService paraBirimService,
            ITalepWriteRepository talepWriteRepository,
            ITalepMalzemeDetayService talepMalzemeDetayService,
            IStokService stokService,
            ITalepMalzemeDetayKontrolService talepMalzemeDetayKontrolService,
            UserManager<User> userManager,
            IClientUtility clientUtility,
            IUnitOfWork unitOfWork, ISiparisTalepTeklifWriteRepository siparisTalepTeklifWriteRepository, ISiparisTalepTeklifReadRepository siparisTalepTeklifReadRepository)
        {
            _talepTeklifService = talepTeklifService;
            _talepService = talepService;
            _paraBirimService = paraBirimService;
            _talepWriteRepository = talepWriteRepository;
            _talepMalzemeDetayService = talepMalzemeDetayService;
            _stokService = stokService;
            _talepMalzemeDetayKontrolService = talepMalzemeDetayKontrolService;
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _siparisTalepTeklifReadRepository = siparisTalepTeklifReadRepository;
            _siparisTalepTeklifWriteRepository = siparisTalepTeklifWriteRepository;
            _adminUser = clientUtility.GetAdminUser();
        }

        // Talep i çek, talep detay a veri bas ! - LOG u burada YAP !
        private async Task CreateSiparisTalepTeklifLogAsync(long talepId, EnumSiparisDurum enumSiparisDurum, string _aciklama, bool talepTamamlandi)
        {
            var talep = await _talepWriteRepository.Query.AsTracking()
                .Where(x => x.Id == talepId)
                .FirstOrDefaultAsync();
            if (talep == null)
                throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
            TalepDetay _talepDetay = new()
            {
                EkleyenId = _adminUser.id,
                Aciklama = $"{BaseEnum.GetEnumSiparisDurumName(enumSiparisDurum)} {_aciklama}", //  enumSiparisDurum.ToString(),
                EnumTalepDurum = talep.EnumTalepDurum
            };
            talep.TalepDetays = new List<TalepDetay>(); // ToDo - Talep sipariş
            talep.TalepDetays.Add(_talepDetay);
            if (talepTamamlandi)
            {
                TalepDetay _talepDetayTamamlandi = new()
                {
                    EkleyenId = _adminUser.id,
                    Aciklama = $"{EnumTalepDurum.TalepTamamlandi}", //  enumSiparisDurum.ToString(),
                    EnumTalepDurum = talep.EnumTalepDurum
                };
                talep.TalepDetays.Add(_talepDetayTamamlandi);
            }
        }

        public async Task<(bool result, long id)> CreateOrUpdateAsync(SiparisTalepTeklif model, bool isDurum, CancellationToken cancellationToken)
        {
            (bool result, long id) _result = new();
            try
            {
                int count = 0;
                var siparisTalepTeklif = await _siparisTalepTeklifReadRepository.Query.AsTracking()
                    .Where(x => x.Id == model.Id)
                    .Include(i => i.TalepTeklif)
                    .ThenInclude(t => t.Talep)
                    .Include(i => i.TalepTeklif)
                    .ThenInclude(t => t.TalepTeklifDokumans)
                    .FirstOrDefaultAsync();
                if (siparisTalepTeklif == null)
                {
                    // create
                    var control = await _siparisTalepTeklifReadRepository.Query.AsNoTracking()
                        .Where(x => x.IrsaliyeNo == model.IrsaliyeNo)
                        .FirstOrDefaultAsync();
                    if (control != null)
                        throw new BaseException(StatusCodes.Status500InternalServerError, "İrsaliye numarası mevcuttur.");

                    var createdResult = await _siparisTalepTeklifWriteRepository.InsertAsync(model, cancellationToken);
                    if (createdResult.result)
                    {
                        await CreateSiparisTalepTeklifLogAsync(model.TalepId, model.EnumSiparisDurum, "", false);
                        count = await _unitOfWork.SaveChangesAsync(cancellationToken);
                    }
                    _result.id = createdResult.entity.Id;
                }
                else
                {
                    // update
                    siparisTalepTeklif.IrsaliyeTarih = model.IrsaliyeTarih;
                    siparisTalepTeklif.IrsaliyeNo = model.IrsaliyeNo;
                    siparisTalepTeklif.EnumSiparisDurum = model.EnumSiparisDurum;
                    bool _talepTamamlandi = false;
                    // sistem analisti - müdür
                    string _logAciklama = "";
                    bool _logAciklamaControl = true;
                    if (isDurum == false &&
                        (model.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.FaturaBekleniyor || model.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.OnayBekleniyor))
                    {
                        if (siparisTalepTeklif.FaturaNo != model.FaturaNo || siparisTalepTeklif.FaturaTarih != model.FaturaTarih || siparisTalepTeklif.VadeGun != model.VadeGun)
                        {
                            _logAciklamaControl = true;
                            if (siparisTalepTeklif.FaturaNo != model.FaturaNo)
                                _logAciklama += "- Fatura Numarası";
                            if (siparisTalepTeklif.FaturaTarih != model.FaturaTarih)
                                _logAciklama += "- Fatura Tarih";
                            if (siparisTalepTeklif.VadeGun != model.VadeGun)
                                _logAciklama += "- Vade Gün";
                            _logAciklama += " - Bilgi güncellemesi yapıldı.";
                        }
                        else
                            _logAciklamaControl = false;
                        siparisTalepTeklif.FaturaNo = model.FaturaNo;
                        siparisTalepTeklif.FaturaTarih = model.FaturaTarih;
                        siparisTalepTeklif.VadeGun = model.VadeGun;
                    }

                    if (isDurum && model.EnumSiparisDurum == EnumSiparisDurum.FaturaTekrarBekleniyor)
                    {
                        // satın alma müdürü reddediyor
                        var _talepTeklifDokumans = siparisTalepTeklif.TalepTeklif.TalepTeklifDokumans.Where(x => x.IsFatura == true && x.SiparisId == model.Id).ToList();
                        foreach (var _talepTeklifDokuman in _talepTeklifDokumans)
                        {
                            _talepTeklifDokuman.Durum = CommonStatus.Deactive;
                        }
                    }

                    if (model.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.FinansBekliyor)
                    {
                        //siparisTalepTeklif.TalepTeklif.Talep.EnumTalepDurum = Domain.Enums.EnumTalepDurum.TalepTamamlandi;
                        // ToDo - Stok burada artacak !
                        var siparisTalepTeklifs = await _siparisTalepTeklifReadRepository.Query.AsTracking()
                            .Where(x =>
                                x.TalepTeklifId == model.TalepTeklifId
                            )
                            .ToListAsync();

                        // || x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.OdemeTamamlandi bunu kaldırdım buna gerek yok gibi !
                        var _sttControl = siparisTalepTeklifs
                            .Where(x =>
                            x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.FinansBekliyor ||
                            x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.OdemeListesi ||
                            x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.OdemeTamamlandi).Count();
                        // Kontrol Hatalı ! - Malzemelerde eksik yoksa Talep Tamamlandı OLSUN !
                        // Burayı DÜZELT !
                        // TalepTeklif ID ye göre malzemeleri kontrol et - boolean sonuç dön !

                        var _talepMalzemeControl = await _talepMalzemeDetayService.SiparisMalzemeControlByTalepTeklifIdAsync(model.TalepTeklifId);

                        var _siparisTalepTeklifControl = (_sttControl) == siparisTalepTeklifs.Count ? true : false;
                        if (_siparisTalepTeklifControl && !_talepMalzemeControl)
                        {
                            siparisTalepTeklif.TalepTeklif.Talep.EnumTalepDurum = Domain.Enums.EnumTalepDurum.TalepTamamlandi;
                            // Ana talep kontrol !
                            await _talepService.SetAnaTalepDurumControlAsync(
                                (long)siparisTalepTeklif.TalepTeklif.Talep.UstTalepId,
                                siparisTalepTeklif.TalepTeklif.Talep.Id);
                            _talepTamamlandi = true;
                        }

                        // Gelen malzemeler ile ilgili STOK arttırımı yap !
                        // TalepMalzemeDetayKontrols - siparisID ye göre MalzemeId ve değerleri listele !
                        var _talepMalzemeDetays = await _talepMalzemeDetayKontrolService.GetTalepMalzemesBySiparisIdAsync(model.Id);
                        var _depoId = siparisTalepTeklif.TalepTeklif.Talep.DepoId;
                        // Stok operasyonu yapacak metodu yaz !
                        var _res = await _stokService.StokOperationAsync(_talepMalzemeDetays, (long)_depoId);
                    }

                    //if(model.EnumSiparisDurum != siparisTalepTeklif.EnumSiparisDurum)

                    //if (siparisTalepTeklif.EnumSiparisDurum == model.EnumSiparisDurum)
                    //    _logAciklama += " - Bilgi güncellemesi yapıldı.";

                    if (_logAciklamaControl)
                        await CreateSiparisTalepTeklifLogAsync(model.TalepId, model.EnumSiparisDurum, _logAciklama, _talepTamamlandi); // Test edilecek - bu süreçler ! her logu doğru basıyor mu ?

                    count = await _unitOfWork.SaveChangesAsync(cancellationToken);
                    _result.id = model.Id;
                }
                _result.result = true;
            }
            catch (Exception)
            {
                _result.result = false;
                throw;
            }
            return _result;
        }

        public async Task<SiparisTalepTeklif> GetByIrsaliyeNoAsync(string irsaliyeNo, long talepTeklifId, CancellationToken cancellationToken)
        {
            SiparisTalepTeklif? siparisTalepTeklif = await _siparisTalepTeklifReadRepository.Query.AsNoTracking()
                .Where(x => x.IrsaliyeNo == irsaliyeNo && x.TalepTeklifId == talepTeklifId).FirstOrDefaultAsync(cancellationToken);

            // talep teklif e git !
            var _vadeAndOdemeSekli = await _talepTeklifService.GetTalepTeklifByVadeAndOdemeSekli(siparisTalepTeklif.TalepTeklifId);
            if (siparisTalepTeklif.VadeGun == 0)
                siparisTalepTeklif.VadeGun = _vadeAndOdemeSekli.vade;
            siparisTalepTeklif.Aciklama = _vadeAndOdemeSekli.odemeSekli;

            return siparisTalepTeklif;
        }

        // Muhasebe - Sipariş Kontrol Listeleme
        public async Task<(int totalCount, List<SiparisTalepTeklifKontrolListDTO> datas)> GetSiparisKontrolListAsync(int page, int size, CancellationToken cancellationToken)
        {
            var _dataQuery = _siparisTalepTeklifReadRepository.Query.AsNoTracking();
            var _isMuhasebe = false;
            var _isFinans = false;

            var _muhasebes = await _userManager.GetUsersInRoleAsync("Muhasebe");
            _isMuhasebe = _muhasebes.Any(x => x.Id == _adminUser.id);

            var _finanss = await _userManager.GetUsersInRoleAsync("Finans");
            _isFinans = _finanss.Any(x => x.Id == _adminUser.id);

            if (!_isMuhasebe && !_isFinans)
                throw new BaseException(StatusCodes.Status401Unauthorized, "Yetkisiz erişim.");

            if (_isMuhasebe)
            {
                _dataQuery = _dataQuery.Where(x =>
                x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.FaturaBekleniyor ||
                x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.FinansBekliyor);
            }
            if (_isFinans)
            {
                _dataQuery = _dataQuery.Where(x =>
                x.EnumSiparisDurum == EnumSiparisDurum.OdemeListesi ||
                x.EnumSiparisDurum == EnumSiparisDurum.OdemeTamamlandi);
            }

            int totalCount = await _dataQuery.CountAsync();
            var datas = await _dataQuery
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .Select(s => new SiparisTalepTeklifKontrolListDTO
                {
                    TalepId = s.TalepId,
                    Id = s.Id,
                    Ad = s.TalepTeklif.Talep.Ad,
                    EnumSiparisDurum = s.EnumSiparisDurum,
                    IrsaliyeNo = s.IrsaliyeNo,
                    TalepTeklifId = s.TalepTeklifId,
                    DepoAd = s.TalepTeklif.Talep.Depo == null ? "-" : s.TalepTeklif.Talep.Depo.Ad,
                    SantiyeAd = s.TalepTeklif.Talep.Santiye.Ad,
                    FaturaNo = s.FaturaNo,
                    TalepTeklifNo = s.TalepTeklif.TalepTeklifNo,
                    TedarikciAd = s.TalepTeklif.Tedarikci.Ad,
                    ToplamTutar = 0,
                    ToplamTutarKdv = 0,
                    FaturaTarih = s.FaturaTarih,
                    VadeGun = s.VadeGun,
                    Dokumans = s.TalepTeklif.TalepTeklifDokumans.Where(ttd => ttd.SiparisId == s.Id && ttd.Durum == CommonStatus.Active).Select(ttds => new SiparisTalepTeklifKontrolDokumanListDTO
                    {
                        Ad = ttds.Ad,
                        IsFatura = ttds.IsFatura,
                        IsIrsaliye = ttds.IsIrsaliye,
                        Path = ttds.Path
                    }).ToList(),
                    Malzemes = s.TalepTeklif.TalepMalzemeDetays.Select(tmd => new SiparisTalepTeklifKontrolMalzemeListDTO
                    {
                        Deger = tmd.TalepMalzemeDetayKontrols.Where(tmdk => tmdk.SiparisId == s.Id).OrderByDescending(o => o.EklemeTarih).FirstOrDefault() == null ? 0 : tmd.TalepMalzemeDetayKontrols.Where(tmdk => tmdk.SiparisId == s.Id).OrderByDescending(o => o.EklemeTarih).FirstOrDefault().YeniDeger -
                        tmd.TalepMalzemeDetayKontrols.Where(tmdk => tmdk.SiparisId == s.Id).OrderByDescending(o => o.EklemeTarih).FirstOrDefault().MevcutDeger,
                        BirimFiyat = tmd.BirimFiyat,
                        EnumParaBirim = tmd.EnumParaBirim,
                        Kdv = tmd.Kdv,
                        Miktar = tmd.Miktar
                    }).ToList()
                })
                .ToListAsync(cancellationToken);
            // Toplam Tutar ve Toplam Tutar KDV hesabı yap !

            var _paraBirims = await _paraBirimService.GetCurrentParaBirimsAsync();

            foreach (var item in datas)
            {
                foreach (var tmd in item.Malzemes)
                {
                    var _convertTutarAndBirimFiyat = await _paraBirimService.ConvertTutarAsync(_paraBirims.datas, tmd.EnumParaBirim, tmd.Deger, tmd.BirimFiyat);
                    var _kdvTutar = Math.Round(((tmd.Kdv * _convertTutarAndBirimFiyat.tutar) / 100), 2);
                    //var _kdvTutar = Convert.ToDouble(Math.Floor(tmd.Kdv * _convertTutarAndBirimFiyat.tutar) / 100);
                    item.ToplamFiyat += _convertTutarAndBirimFiyat.tutar;
                    item.ToplamFiyatKdv += _convertTutarAndBirimFiyat.tutar + _kdvTutar;
                }
            }

            return (totalCount, datas);
        }

        public async Task<(int totalCount, List<SiparisTalepTeklifListDTO> datas)> GetIrsaliyeKontrolsAsync(int page, int size, bool isDasboard, CancellationToken cancellationToken)
        {
            var _dataQuery = _siparisTalepTeklifReadRepository.Query.AsNoTracking();
            // docları da listele, siparisId
            var _isKullanici = false;
            var _isSantiyeSef = false;
            var _isSistemAnalist = false;
            var _isSatinAlmaMudur = false;
            var _isFinans = false;
            var _isUzman = false;

            var _santiyeSefs = await _userManager.GetUsersInRoleAsync("SantiyeSef");
            _isSantiyeSef = _santiyeSefs.Any(x => x.Id == _adminUser.id);

            var _kullanicis = await _userManager.GetUsersInRoleAsync("Kullanici");
            _isKullanici = _kullanicis.Any(x => x.Id == _adminUser.id);

            var _sistemAnalists = await _userManager.GetUsersInRoleAsync("SistemAnalisti");
            _isSistemAnalist = _sistemAnalists.Any(x => x.Id == _adminUser.id);

            var _satinAlmaMudurs = await _userManager.GetUsersInRoleAsync("SatinAlmaMudur");
            _isSatinAlmaMudur = _satinAlmaMudurs.Any(x => x.Id == _adminUser.id);

            var _finansPersonels = await _userManager.GetUsersInRoleAsync("Finans");
            _isFinans = _finansPersonels.Any(x => x.Id == _adminUser.id);

            var _satinAlmaUzmans = await _userManager.GetUsersInRoleAsync("SatinAlmaUzman");
            _isUzman = _satinAlmaUzmans.Any(x => x.Id == _adminUser.id);

            if (_isKullanici)
                _dataQuery = _dataQuery.Where(x => x.TalepTeklif.Talep.Talep1.EkleyenId == _adminUser.id && x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.YetkiliOnayBekliyor); // ToDo
            else if (_isSantiyeSef)
                _dataQuery = _dataQuery.Where(x => x.TalepTeklif.Talep.Santiye.UserId == _adminUser.id);
            else if (_isSistemAnalist)
                _dataQuery = _dataQuery; // .Where(x => x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.FaturaBekleniyor);
            else if (_isSatinAlmaMudur)
                _dataQuery = _dataQuery; // .Where(x => x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.OnayBekleniyor);
            else if (_isFinans && !isDasboard)
                _dataQuery = _dataQuery.Where(x => x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.FinansBekliyor);
            else if (_isFinans && isDasboard)
                _dataQuery = _dataQuery.Where(x => x.EnumSiparisDurum == Domain.Enums.EnumSiparisDurum.OdemeListesi);
            else if (_isUzman)
                _dataQuery = _dataQuery.Where(x => x.TalepTeklif.Talep.TalepUsers.Any(x => x.UserId == _adminUser.id));
            else
                throw new BaseException(StatusCodes.Status401Unauthorized, "Yetkisiz erişim.");

            int totalCount = await _dataQuery.CountAsync();
            var datas = await _dataQuery
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .Select(s => new SiparisTalepTeklifListDTO
                {
                    TtNo = $"{s.TalepTeklif.Talep.TalepNo}",
                    TttNo = s.TalepTeklif.TalepTeklifNo,
                    FaturaNo = s.FaturaNo,
                    No = s.TalepTeklif.Talep.No,
                    EnumTalepTip = s.TalepTeklif.Talep.EnumTalepTip,
                    Id = s.Id,
                    TedarikciAd = s.TalepTeklif.Tedarikci.Ad,
                    Ad = s.TalepTeklif.Talep.Ad,
                    EnumSiparisDurum = s.EnumSiparisDurum,
                    IrsaliyeNo = s.IrsaliyeNo,
                    IrsaliyeTarih = s.IrsaliyeTarih,
                    TalepTeklifId = s.TalepTeklifId,
                    VadeGun = s.VadeGun,
                    FaturaTarih = s.FaturaTarih,
                    DepoAd = s.TalepTeklif.Talep.Depo == null ? "-" : s.TalepTeklif.Talep.Depo.Ad,
                    SantiyeAd = s.TalepTeklif.Talep.Santiye.Ad
                })
                .ToListAsync();
            return (totalCount, datas);
        }
    }
}
