using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.ParaBirim;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.ParaBirims;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Globalization;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TalepTeklifService : ITalepTeklifService
    {
        private readonly UserManager<User> _userManager;
        private readonly ITalepGiderService _talepGiderService;
        private readonly ITalepDetayService _talepDetayService;
        private readonly ITalepTeklifReadRepository _talepTeklifReadRepository;
        private readonly ITalepTeklifWriteRepository _talepTeklifWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IParaBirimService _paraBirimService;
        public (long id, string userName) _adminUser { get; set; }
        public TalepTeklifService(
            UserManager<User> userManager,
            IParaBirimService paraBirimService,
            ITalepGiderService talepGiderService,
            IClientUtility clientUtility,
            ITalepDetayService talepDetayService,
            ITalepTeklifReadRepository talepTeklifReadRepository,
            ITalepTeklifWriteRepository talepTeklifWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _paraBirimService = paraBirimService;
            _talepGiderService = talepGiderService;
            _talepDetayService = talepDetayService;
            _talepTeklifReadRepository = talepTeklifReadRepository;
            _talepTeklifWriteRepository = talepTeklifWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
        }

        // Tedarikçiler - Faturalar Tab
        public async Task<(int totalCount, List<TalepTeklifsByTedarikciVM> datas)> GetTalepTeklifDokumansByTedarikciIdAsync(int page, int size, long tedarikciId, CancellationToken cancellationToken)
        {
            List<TalepTeklifsByTedarikciVM> _datas = new();

            var _query = _talepTeklifReadRepository.Query.AsNoTracking()
                .Where(x => x.TedarikciId == tedarikciId)
                .Include(i => i.SiparisTalepTeklifs)
                .Include(i => i.TalepTeklifDokumans.Where(x => x.IsFatura == true));

            // int totalCount = await _query.CountAsync(cancellationToken);

            var datas = await _query
                //.Skip(page * size)
                //.Take(size)
                .ToListAsync(cancellationToken);

            foreach (var talepTeklifItem in datas)
            {
                foreach (var siparisItem in talepTeklifItem.SiparisTalepTeklifs)
                {
                    var _d = talepTeklifItem.TalepTeklifDokumans
                        .Where(x => x.SiparisId == siparisItem.Id && x.IsFatura == true)
                        .Select(s => new TalepTeklifsByTedarikciVM
                        {
                            TalepTeklifNo = talepTeklifItem.TalepTeklifNo,
                            EklemeTarih = s.EklemeTarih,
                            FaturaNo = siparisItem.FaturaNo,
                            Path = s.Path,
                            Tarih = siparisItem.EklemeTarih
                        }).ToList();
                    _datas.AddRange(_d);
                }
            }

            int totalCount = _datas.Count;

            return (totalCount, _datas);
        }

        public async Task<TedarikciSingleDashboardVM> GetInfoDashboardByTedarikciIdAsync(long tedarikciId)
        {
            var _siparisCount = await _talepTeklifReadRepository.Query.AsNoTracking()
               .Where(x => x.TedarikciId == tedarikciId && x.IsSelect == true)
               .CountAsync();

            var _teklifCount = await _talepTeklifReadRepository.Query.AsNoTracking()
               .Where(x => x.TedarikciId == tedarikciId)
               .CountAsync();

            double _siparisTeklifCount = _siparisCount != 0 && _teklifCount != 0 ? (double)_siparisCount / _teklifCount * 100 : 0;

            TedarikciSingleDashboardVM result = new()
            {
                SiparisSayi = _siparisCount,
                TeklifSayi = _teklifCount,
                TeklifSiparisOran = _siparisTeklifCount
            };

            return result;
        }

        // Tedarikçi - Teklif / Sipariş
        public async Task<List<TalepTeklifByTedarikciVM>> GetTalepTeklifsByTedarikciIdAsync(long tedarikciId, CancellationToken cancellationToken)
        {
            var datas = await _talepTeklifReadRepository.Query.AsNoTracking()
                .Where(x => x.TedarikciId == tedarikciId)
                .OrderByDescending(o => o.EklemeTarih)
                .Take(5)
                .Select(s => new TalepTeklifByTedarikciVM
                {
                    Id = s.Id,
                    EnumTalepDurum = s.Talep.EnumTalepDurum,
                    IsTeklif = s.IsSelect,
                    SantiyeAd = s.Talep.Santiye.Ad,
                    TalepTeklifNo = s.TalepTeklifNo,
                    Tarih = s.EklemeTarih
                })
                .ToListAsync(cancellationToken);
            return datas;
        }

        // talep teklif dokuman list - ToDo - Daha sonra revize et burayı
        public async Task<List<TalepTekliByIdfDokumansListVM>> GetTalepTeklifDokumansByTalepTeklifIdAsync(long talepTeklifId, long siparisId, bool isFatura, CancellationToken cancellationToken)
        {
            // JOIN YAP

            var talepTeklifQuery = _talepTeklifReadRepository.Query.AsNoTracking();
            if (isFatura)
            {
                talepTeklifQuery = talepTeklifQuery
                .Where(x => x.Id == talepTeklifId)
                .Include(i => i.TalepTeklifDokumans.Where(x => (x.IsIrsaliye || x.IsFatura) && x.SiparisId == siparisId && x.Durum == CommonStatus.Active));
            }
            else
            {
                talepTeklifQuery = talepTeklifQuery
                .Where(x => x.Id == talepTeklifId)
                .Include(i => i.TalepTeklifDokumans.Where(x => x.IsIrsaliye && x.SiparisId == siparisId && x.Durum == CommonStatus.Active));
            }

            //var sss = talepTeklifQuery.Join(
            //    _userQuery,
            //    tt => tt.)

            var talepTeklif = await talepTeklifQuery.FirstOrDefaultAsync(cancellationToken);

            List<TalepTekliByIdfDokumansListVM> _datas = new();

            foreach (var item in talepTeklif.TalepTeklifDokumans.ToList())
            {
                var _user = await _userManager.Users.Where(x => x.Id == item.EkleyenId).FirstOrDefaultAsync();
                TalepTekliByIdfDokumansListVM talepTekliByIdfDokumansListVM = new()
                {
                    Ad = item.Ad,
                    DokumanId = item.DokumanId,
                    Id = item.Id,
                    IsFatura = item.IsFatura,
                    IsIrsaliye = item.IsIrsaliye,
                    Path = item.Path,
                    SiparisId = item.SiparisId,
                    TalepTeklifId = item.TalepTeklifId,
                    Yukleyen = _user == null ? "-" : _user.AdSoyad,
                    EklemeTarih = item.EklemeTarih
                };
                _datas.Add(talepTekliByIdfDokumansListVM);
            }

            return _datas; // talepTeklif?.TalepTeklifDokumans.ToList();
        }

        // upload - talep teklif dokuman
        public async Task<bool> UploadTalepTeklifDokumanByTalepTeklifAsync(long talepTeklifId, TalepTeklifDokuman model)
        {
            bool result = true;
            TalepTeklif? talepTeklif = await _talepTeklifReadRepository.Query.AsTracking()
                .Where(x => x.Id == talepTeklifId)
                .Include(i => i.TalepTeklifDokumans)
                .FirstOrDefaultAsync();
            try
            {

                if (talepTeklif == null)
                    throw new BaseException(StatusCodes.Status500InternalServerError, "Bir hata meydana geldi.");
                talepTeklif.TalepTeklifDokumans.Add(model);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception)
            {
                result = false;
            }
            return result;
        }

        // Şantiye Talep - Seçili Teklif Detay
        public async Task<TalepTeklifSantiyeKontrolVM> GetTalepTeklifDetayByIdAsync(long id, CancellationToken cancellationToken)
        {
            var data = await _talepTeklifReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == id)
                .Include(i => i.TalepMalzemeDetays)
                .Include(i => i.Tedarikci)
                .Include(i => i.Talep)
                .ThenInclude(t => t.Sirket)
                .Select(s => new TalepTeklifSantiyeKontrolVM
                {
                    EnumTalepTip = s.Talep.EnumTalepTip,
                    TalepId = s.Talep.Id,
                    SirketAd = s.Talep.Sirket.Ad,
                    SirketAdres = s.Talep.Sirket.Adres,
                    SirketEmail = s.Talep.Sirket.Email,
                    SirketTelefon = s.Talep.Sirket.Telefon,
                    TedarikciAd = s.Tedarikci.Ad,
                    TedarikciAdres = s.Tedarikci.Adres,
                    TedarikciEmail = s.Tedarikci.Email,
                    //TedarikciKisaltma = s.Tedarikci.KisaAd,
                    TedarikciTelefon = s.Tedarikci.Telefon,
                    Tarih = s.TeslimTarih.ToString("dd.MM.yyyy"),
                    TalepTeklifNo = s.TalepTeklifNo,
                    SirketVergiNo = s.Talep.Sirket.VergiNo,
                    Malzemes = s.TalepMalzemeDetays.Where(tmd => tmd.TalepMalzeme.EnumMalzemeDurum != EnumMalzemeDurum.Red).Select(tmd => new TalepTeklifSantiyeKontrolMalzemeVM
                    {
                        Id = tmd.Id,
                        MalzemeAd = tmd.Ad,
                        MalzemeAciklama = tmd.Aciklama,
                        MalzemeMiktar = Convert.ToDouble(Math.Round(tmd.Miktar, 2)), // tmd.Miktar,
                        MalzemeGelenMiktar = 0,
                        TempMalzemeGelenMiktar = Convert.ToDouble(Math.Round(tmd.GelenMiktar, 2)), // tmd.GelenMiktar,
                        MalzemeBirimAd = tmd.EnumBirim.ToString(),
                        //TalepMalzemeDetayDurumAd = tmd.EnumTalepMalzemeDetayDurum.ToString(),
                        EnumTalepMalzemeDetayDurum = tmd.EnumTalepMalzemeDetayDurum
                    }).ToList(),
                    SantiyeDepo = new TalepTeklifSantiyeKontrolDepoSantiyeVM
                    {
                        DepoAd = s.Talep.TeslimatYer,
                        DepoAdres = s.Talep.TeslimatAdres,
                        SantiyeAd = s.Talep.Santiye.Ad,
                        SantiyeAdres = s.Talep.Santiye.Adres
                    }
                })
                .FirstOrDefaultAsync(cancellationToken);
            return data;
        }

        // Talep Teklif Fatura
        public async Task<TalepTeklifCheckVM> GetTalepTeklifByTalepTeklifNoAsync(string talepTeklifNo)
        {
            var _paraBirims = await _paraBirimService.GetCurrentParaBirimsAsync();
            TalepTeklifCheckVM? data = new();

            try
            {
                data = await _talepTeklifReadRepository.Query.AsNoTracking()
                .Where(x => x.TalepTeklifNo == talepTeklifNo)
                .Include(i => i.TalepMalzemeDetays)
                .Include(i => i.Tedarikci)
                .Include(i => i.Talep)
                .ThenInclude(t => t.Sirket)
                .Include(i => i.Talep)
                .ThenInclude(t => t.TalepGiders)
                .Select(s => new TalepTeklifCheckVM
                {
                    TeslimatYer = s.Talep.TeslimatYer,
                    TeslimatAdres = s.Talep.TeslimatAdres,
                    TeslimatTelefon = s.Talep.TeslimatTelefon,
                    IsNakliye = s.IsNakliye,
                    EnumOdemeSekli = (EnumOdemeSekli)s.EnumOdemeSekli,
                    EnumVade = (EnumVade)s.EnumVade,
                    SirketAd = s.Talep.Sirket.Ad,
                    SirketAdres = s.Talep.Sirket.Adres,
                    SirketEmail = s.Talep.Sirket.Email,
                    SirketTelefon = s.Talep.Sirket.Telefon,
                    TedarikciAd = s.Tedarikci.Ad,
                    TedarikciAdres = s.Tedarikci.Adres,
                    TedarikciEmail = s.Tedarikci.Email,
                    //TedarikciKisaltma = s.Tedarikci.KisaAd,
                    TedarikciTelefon = s.Tedarikci.Telefon,
                    Tarih = System.DateTime.Now.ToString("dd.MM.yyyy"),
                    TeslimTarih = s.TeslimTarih.ToString("dd.MM.yyyy"),
                    TalepTeklifNo = s.TalepTeklifNo,
                    SirketVergiNo = s.Talep.Sirket.VergiNo,
                    SirketVergiDaire = s.Talep.Sirket.VergiDaire,
                    YetkiliAdSoyad = $"{s.Talep.Depo.User.AdSoyad} - {s.Talep.Depo.User.Unvan}",
                    DigerGiders = s.Talep.TalepGiders.Where(ss => ss.TedarikciId == s.TedarikciId).Select(td => new TalepTeklifCheckDigerGiderVM
                    {
                        Ad = td.EnumGider.ToString(),
                        Tutar = td.Tutar
                    }).ToList(),
                    Malzemes = s.TalepMalzemeDetays.Where(tmd => tmd.TalepMalzeme.EnumMalzemeDurum != EnumMalzemeDurum.Red).Select(tmd => new TalepTeklifCheckMalzemeVM
                    {
                        TempMalzemeBirimFiyat = tmd.BirimFiyat,
                        EnumParaBirimAd = tmd.EnumParaBirim.ToString(),
                        EnumParaBirim = tmd.EnumParaBirim,
                        BirimAd = tmd.EnumBirim.ToString(),
                        MalzemeAd = tmd.Ad,
                        MalzemeAciklama = tmd.Aciklama,
                        MalzemeKdv = tmd.Kdv,
                        MalzemeMiktar = Convert.ToDouble(Math.Round(tmd.Miktar, 2)),
                        ToplamTutar = tmd.ToplamFiyat,
                        MalzemeBirimFiyat = tmd.BirimFiyat
                    }).ToList(),
                    TalepNots = s.Talep.TalepNots.Select(s => s.Aciklama).ToList()
                })
                .FirstOrDefaultAsync();

                foreach (var item in data.Malzemes)
                {
                    var _r = await _paraBirimService.ConvertTutarAsync(_paraBirims.datas, item.EnumParaBirim, item.MalzemeMiktar, item.MalzemeBirimFiyat);
                    item.ToplamTutar = _r.tutar;
                    item.MalzemeBirimFiyat = _r.birimFiyat;
                }
            }
            catch (Exception e)
            {
                throw;
            }

            return data;
        }

        private async Task<TalepTeklif> ReturnSelectMalzemesByTedarikci(List<TalepTeklif> talepTeklifs)
        {
            TalepTeklif talepTeklif = new();
            talepTeklifs.ForEach(t =>
            {
                var _selectCount = t.TalepMalzemeDetays.Where(x => x.IsSelect == true).Count();
                if (_selectCount == t.TalepMalzemeDetays.Count())
                    talepTeklif = t;
            });
            return await Task.FromResult(talepTeklif);
        }

        public async Task<TalepTeklifSelectResultVM> SelectTalepTeklifTedarikciByIdAsync(long id, CancellationToken cancellationToken)
        {
            TalepTeklifSelectResultVM result = new();
            try
            {
                var data = await _talepTeklifReadRepository.Query.AsTracking()
                .Where(x => x.Id == id)
                .Include(i => i.Talep)
                .Include(i => i.Tedarikci)
                .FirstOrDefaultAsync();

                if (data == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");

                result = new() { TalepTeklifNo = data.TalepTeklifNo, TedarikciAd = data.Tedarikci.Ad, TalepAd = data.Talep.Ad, TedarikciEmail = data.Tedarikci.Email };
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public async Task<(int vade, string odemeSekli)> GetTalepTeklifByVadeAndOdemeSekli(long id)
        {
            var enumVadeAndOdemeSekli = await _talepTeklifReadRepository.Query.Where(x => x.Id == id).Select(s => new
            {
                s.EnumVade,
                s.EnumOdemeSekli
            }).FirstOrDefaultAsync();

            var _e1 = BaseEnum.GetEnumVadeName((EnumVade)enumVadeAndOdemeSekli.EnumVade);
            var _o1 = BaseEnum.GetEnumOdemeSekliName((EnumOdemeSekli)enumVadeAndOdemeSekli.EnumOdemeSekli);

            var _index = _e1.IndexOf(" ");
            var _h = Convert.ToInt32(_e1.Substring(0, _index)) * 30;
            return (_h, _o1);
        }

        public async Task<TalepTeklifSelectResultVM> SelectTalepTeklifByIdAsync(long id, List<string> aciklamas, CancellationToken cancellationToken)
        {
            TalepTeklifSelectResultVM result = new();
            try
            {
                var data = await _talepTeklifReadRepository.Query.AsTracking()
                .Where(x => x.Id == id)
                .Include(i => i.Talep)
                .Include(i => i.Tedarikci)
                .FirstOrDefaultAsync();

                if (data == null)
                    throw new BaseException(StatusCodes.Status404NotFound, "Kayıt bulunamadı.");
                data.Talep.EnumTalepDurum = EnumTalepDurum.TalepTeklifSiparis;
                data.IsSelect = true;

                data.Talep.TalepNots = new List<TalepNot>();
                foreach (var aciklama in aciklamas)
                {
                    data.Talep.TalepNots.Add(new() { Aciklama = aciklama });
                }

                TalepDetay _talepDetay = await _talepDetayService.SetTalepDetayAsync(EnumTalepDetay.TalepTeklifOnay, EnumTalepDurum.TalepTeklifSiparis, _adminUser.id);
                data.Talep.TalepDetays = new List<TalepDetay>(); // ToDo - Talep sipariş
                data.Talep.TalepDetays.Add(_talepDetay);

                int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
                result = new() { TalepTeklifNo = data.TalepTeklifNo, TedarikciAd = data.Tedarikci.Ad, TalepAd = data.Talep.Ad, TedarikciEmail = data.Tedarikci.Email };
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        // Sipariş oluştur butonu sonrası, seçili olan malzemelere ait tedarikçinin belirlendiği metot
        public async Task<TalepTeklifSelectVM> GetSelectTeklifsTedarikcisByTalepIdAsync(long talepId, CancellationToken cancellationToken)
        {
            TalepTeklifSelectVM result = new();
            try
            {
                var talepTeklifs = await _talepTeklifReadRepository.Query.AsTracking()
                .Where(x => x.TalepId == talepId)
                .Include(i => i.Talep)
                .Include(i => i.Tedarikci)
                .Include(i => i.TalepMalzemeDetays.Where(x => x.TalepMalzeme.EnumMalzemeDurum != EnumMalzemeDurum.Red))
                .ToListAsync(cancellationToken);

                var selectTedarikci = await ReturnSelectMalzemesByTedarikci(talepTeklifs);
                if (selectTedarikci == null || selectTedarikci.Id == 0)
                    throw new BaseException(StatusCodes.Status500InternalServerError, "Lütfen seçimlerinizi kontrol ediniz. Aynı tedarikçiden seçim yapılmalıdır.");

                result = new()
                {
                    Id = selectTedarikci.Id,
                    TalepNo = selectTedarikci.TalepTeklifNo,
                    TedarikciAd = selectTedarikci.Tedarikci.Ad,
                    TedarikciAdres = selectTedarikci.Tedarikci.Adres
                };
            }
            catch (Exception e)
            {

                throw;
            }
            return result;
        }

        // Karşılaştırma tablosu - teklif malzeme detay
        public async Task<List<TalepTeklifKarsilastirmaDetayVM>> GetTalepTeklifMalzemeDetayByIdAsync(long talepTeklifId, long talepMalzemeId, CancellationToken cancellationToken)
        {
            var _paraBirims = await _paraBirimService.GetCurrentParaBirimsAsync();

            var datas = await _talepTeklifReadRepository.Query.AsNoTracking()
                .Where(s => s.TalepMalzemeDetays.Any(a => a.TalepMalzemeId == talepMalzemeId))
                .Select(s => new TalepTeklifKarsilastirmaDetayVM
                {
                    TalepTeklifNo = s.TalepTeklifNo,
                    TedarikciAd = s.Tedarikci.Ad,
                    Malzeme = s.TalepMalzemeDetays != null ? s.TalepMalzemeDetays
                    .Where(tmd => tmd.TalepMalzemeId == talepMalzemeId)
                    .Select(tmd => new TalepTeklifKarsilastirmaDetayMalzemeVM
                    {
                        BirimFiyat = tmd.BirimFiyat,
                        EnumParaBirim = tmd.EnumParaBirim,
                        Miktar = tmd.Miktar,
                        Tutar = tmd.ToplamFiyat,
                        Ad = tmd.Ad,
                        Aciklama = tmd.AciklamaTedarikci,
                        EnumOdemeSekli = tmd.EnumOdemeSekli,
                        EnumVade = tmd.EnumVade,
                        Kdv = tmd.Kdv,
                        Marka = tmd.Marka,
                        IsSelect = tmd.IsSelect
                    }).FirstOrDefault() : new TalepTeklifKarsilastirmaDetayMalzemeVM()
                })
                .ToListAsync();

            foreach (var item in datas)
            {
                var _r = await _paraBirimService.ConvertTutarAsync(_paraBirims.datas, item.Malzeme.EnumParaBirim, item.Malzeme.Miktar, item.Malzeme.BirimFiyat);
                item.Malzeme.Tutar = _r.tutar;
                item.Malzeme.BirimFiyat = _r.birimFiyat;
            }

            return datas;
        }

        // Karşılaştırma tablosu
        public async Task<TalepTeklifKarsilastirmaVM> GetKarsilastirmaTabloByTalepIdAsync(long talepId, CancellationToken cancellationToken)
        {
            var talepTeklifs = await _talepTeklifReadRepository.Query.AsNoTracking()
                .Where(x => x.TalepId == talepId)
                .Include(i => i.TalepMalzemeDetays.Where(a => a.TalepMalzeme.EnumMalzemeDurum != EnumMalzemeDurum.Red))
                .Include(i => i.Tedarikci)
                .ToListAsync();

            var _talepGider = await _talepGiderService.GetTalepGidersByTalepIdAsync(talepId); // BURAYA TALEP GİDERLERİ EKLE - ONLARI DA TABLODA GÖSTER !
            // TalepId ile talepGiderler listelenecek...
            var talepGider = _talepGider.Where(x => x.TedarikciId == null && x.TalepTeklifId == null).ToList();
            var talepTedarikciGiders = _talepGider.Where(x => x.TedarikciId != null && x.TalepTeklifId != null).ToList();

            var _paraBirims = await _paraBirimService.GetCurrentParaBirimsAsync();

            TalepTeklifKarsilastirmaVM resultVM = new TalepTeklifKarsilastirmaVM();
            resultVM.Malzemes = new List<TalepTeklifKarsilastirmaMalzemeVM>();
            resultVM.Tedarikcis = new List<TalepTeklifKarsilastirmaTedarikciVM>();
            resultVM.UygunFiyats = new List<TalepTeklifKarsilastirmaTedarikciMalzemeVM>();
            resultVM.TalepGiders = new List<TalepTeklifKarsilastirmaTalepGiderVM>(talepGider);
            resultVM.TalepTedarikciGiders = new List<TalepTeklifKarsilastirmaTalepGiderVM>(talepTedarikciGiders);
            resultVM.ParaBirims = new List<ParaBirimListVM>(_paraBirims.datas);

            foreach (var item in talepTeklifs)
            {
                resultVM.Tedarikcis.Add(new()
                {
                    Tarih = item.EklemeTarih.ToString("dd.MM.yyyy HH:mm"),
                    TalepTeklifId = item.Id,
                    IsNakliye = item.IsNakliye,
                    TalepTeklifNo = item.TalepTeklifNo,
                    TedarikciId = item.TedarikciId,
                    TedarikciAd = item.Tedarikci.Ad,
                    Malzemes = new List<TalepTeklifKarsilastirmaTedarikciMalzemeVM>()
                });

                foreach (var itemTalepMalzemeDetay in item.TalepMalzemeDetays.OrderBy(o => o.Id).ToList())
                {
                    // Firmalara göre malzeme fiyat
                    var _tedarikci = resultVM.Tedarikcis.Where(x => x.TedarikciId == item.TedarikciId && x.TalepTeklifNo == item.TalepTeklifNo).FirstOrDefault();
                    if (_tedarikci != null)
                    {
                        var _convertTutarAndBirimFiyat = await _paraBirimService.ConvertTutarAsync(_paraBirims.datas, itemTalepMalzemeDetay.EnumParaBirim, itemTalepMalzemeDetay.Miktar, itemTalepMalzemeDetay.BirimFiyat);

                        _tedarikci.Malzemes.Add(new()
                        {
                            EnumParaBirim = itemTalepMalzemeDetay.EnumParaBirim,
                            EnumParaBirimAd = itemTalepMalzemeDetay.EnumParaBirim.ToString(),
                            Id = itemTalepMalzemeDetay.TalepMalzemeId,
                            BirimFiyat = _convertTutarAndBirimFiyat.birimFiyat,
                            BirimFiyatDoviz = Math.Round(itemTalepMalzemeDetay.BirimFiyat, 3),
                            Tutar = _convertTutarAndBirimFiyat.tutar,
                            TutarDoviz = itemTalepMalzemeDetay.ToplamFiyat, // ? kaldırılabilir
                            Vade = itemTalepMalzemeDetay.EnumVade,
                            Kdv = itemTalepMalzemeDetay.Kdv,
                            IsSelect = itemTalepMalzemeDetay.IsSelect,
                            TalepTeklifMalzemeDetayId = itemTalepMalzemeDetay.Id,
                            Miktar = Math.Round(itemTalepMalzemeDetay.Miktar, 3)
                        });
                    }
                }

            }

            // Diğer Gider
            //foreach (var item in talepTedarikciGiders)
            //{
            //    if(item.Tutar != 0)
            //}

            foreach (var item in talepTeklifs)
            {
                // Malzemeler
                foreach (var itemTalepMalzemeDetay in item.TalepMalzemeDetays.OrderBy(o => o.Id).ToList())
                {
                    var _convertTutarAndBirimFiyat = await _paraBirimService.ConvertTutarAsync(_paraBirims.datas, itemTalepMalzemeDetay.EnumParaBirim, itemTalepMalzemeDetay.Miktar, itemTalepMalzemeDetay.BirimFiyat);

                    resultVM.Malzemes.Add(new()
                    {
                        EnumParaBirim = itemTalepMalzemeDetay.EnumParaBirim,
                        EnumParaBirimAd = itemTalepMalzemeDetay.EnumParaBirim.ToString(),
                        Id = itemTalepMalzemeDetay.TalepMalzemeId,
                        Aciklama = itemTalepMalzemeDetay.Aciklama,
                        EnumBirim = itemTalepMalzemeDetay.EnumBirim,
                        MalzemeAd = itemTalepMalzemeDetay.Ad,
                        Miktar = Math.Round(itemTalepMalzemeDetay.Miktar, 3), // itemTalepMalzemeDetay.Miktar,
                        Tutar = _convertTutarAndBirimFiyat.tutar,
                        TutarDoviz = itemTalepMalzemeDetay.ToplamFiyat, // ? kaldırılabilir
                        BirimFiyat = _convertTutarAndBirimFiyat.birimFiyat,
                        BirimFiyatDoviz = Math.Round(itemTalepMalzemeDetay.BirimFiyat, 3), // itemTalepMalzemeDetay.BirimFiyat,
                        Kdv = itemTalepMalzemeDetay.Kdv
                    });
                }
            }

            // Uygun Fiyatlı Olanlar
            foreach (var item in resultVM.Malzemes)
            {
                var _kdv = resultVM.Malzemes.Where(x => x.Id == item.Id).Min(m => m.Kdv);
                var _tutar = resultVM.Malzemes.Where(x => x.Id == item.Id && x.Tutar != 0).Min(m => m.Tutar);
                var _birimFiyat = resultVM.Malzemes.Where(x => x.Id == item.Id && x.BirimFiyat != 0).Min(m => m.BirimFiyat);
                var _control = resultVM.UygunFiyats.Where(x => x.Id == item.Id && x.BirimFiyat != 0 && x.Tutar != 0).FirstOrDefault();
                if (_control == null)
                {
                    // Burada ki KDV ToDo
                    resultVM.UygunFiyats.Add(new() { Id = item.Id, Vade = Domain.Enums.EnumVade.Iki, BirimFiyat = _birimFiyat, Tutar = _tutar, Kdv = _kdv });
                }
            }

            var _listMalzemes = resultVM.Malzemes.DistinctBy(d => d.Id).ToList();
            resultVM.Malzemes = new List<TalepTeklifKarsilastirmaMalzemeVM>();
            resultVM.Malzemes = _listMalzemes;

            //resultVM.Tedarikcis = resultVM.Tedarikcis.OrderBy(o => o.Malzemes.Sum(s => s.Tutar)).ToList();

            // Tutar sıfır olanlara - Uygun fiyatlı olanları ekle !

            foreach (var tedarikciItem in resultVM.Tedarikcis)
            {
                foreach (var tm in tedarikciItem.Malzemes)
                {
                    if (tm.BirimFiyat == 0)
                    {
                        var _uygun = resultVM.UygunFiyats.Where(x => x.Id == tm.Id).FirstOrDefault();
                        if (_uygun != null)
                        {
                            tm.BirimFiyatDoviz = _uygun.BirimFiyat;
                            tm.BirimFiyat = _uygun.BirimFiyat;
                            tm.Tutar = tm.Miktar * _uygun.BirimFiyat;
                            tm.TutarDoviz = tm.Miktar * _uygun.BirimFiyat;
                        }

                    }
                }
            }

            resultVM.Tedarikcis = resultVM.Tedarikcis.OrderBy(o => o.Malzemes.Sum(s => s.Tutar)).ToList();

            resultVM.Tarih = _paraBirims.text;
            return resultVM;
        }

        // Tedarikçilerin ilgili talep için yaptıkları tekliflerin listelenmesi metodu
        public async Task<(int totalCount, List<TalepTeklifListVM> datas)> GetTalepTeklifsFilterAsync(
            int page, int size, long talepId, long tedarikciId, bool isSelect, long santiyeId, long depoId, CancellationToken cancellationToken)
        {
            IQueryable<TalepTeklif> _filterQuery = _talepTeklifReadRepository.Query.AsNoTracking();
            if (talepId != 0)
                _filterQuery = _filterQuery.Where(x => x.TalepId == talepId);
            if (tedarikciId != 0)
                _filterQuery = _filterQuery.Where(x => x.TedarikciId == tedarikciId);
            if (santiyeId != 0)
                _filterQuery = _filterQuery.Where(x => x.Talep.SantiyeId == santiyeId);
            if (depoId != 0)
                _filterQuery = _filterQuery.Where(x => x.Talep.DepoId == depoId);
            if (isSelect)
                _filterQuery = _filterQuery.Where(x => x.IsSelect == true);
            int totalCount = await _filterQuery.CountAsync();
            var datas = await _filterQuery
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .Include(i => i.Tedarikci)
                .Include(i => i.TalepMalzemeDetays)
                .Select(s => new TalepTeklifListVM
                {
                    Malzemes = s.TalepMalzemeDetays.Where(sss => sss.TalepMalzeme.EnumMalzemeDurum != EnumMalzemeDurum.Red).Select(tmd => new TalepTeklifMalzemeDetayListVM
                    {
                        Kdv = tmd.Kdv,
                        BirimFiyat = tmd.BirimFiyat,
                        EnumParaBirim = tmd.EnumParaBirim,
                        Miktar = tmd.Miktar
                    }).ToList(),
                    TalepTeklifNo = s.TalepTeklifNo,
                    TedarikciId = s.TedarikciId,
                    IsNakliye = s.IsNakliye,
                    Path = s.TalepTeklifDokumans != null ? s.TalepTeklifDokumans.FirstOrDefault().Path : "-",
                    Tarih = s.EklemeTarih,
                    TedarikciAd = s.Tedarikci.Ad,
                    TeslimTarih = s.TeslimTarih,
                    Id = s.Id,
                    ToplamFiyat = 0, // s.TalepMalzemeDetays.Sum(tms => tms.ToplamFiyat),
                    ToplamFiyatKdv = 0
                    // s.TalepMalzemeDetays.Sum(tms => (tms.ToplamFiyat + (tms.Kdv * tms.ToplamFiyat) / 100)),
                })
                .ToListAsync(cancellationToken);

            var _paraBirims = await _paraBirimService.GetCurrentParaBirimsAsync();

            foreach (var item in datas)
            {
                foreach (var tmd in item.Malzemes)
                {
                    var _convertTutarAndBirimFiyat = await _paraBirimService.ConvertTutarAsync(_paraBirims.datas, tmd.EnumParaBirim, tmd.Miktar, tmd.BirimFiyat);
                    var _kdvTutar = Math.Round(((tmd.Kdv * _convertTutarAndBirimFiyat.tutar) / 100), 3); // (tmd.Kdv * _convertTutarAndBirimFiyat.tutar) / 100; // Convert.ToDouble(Math.Floor(tmd.Kdv * _convertTutarAndBirimFiyat.tutar) / 100);
                    item.ToplamFiyat += _convertTutarAndBirimFiyat.tutar;
                    item.ToplamFiyatKdv += _convertTutarAndBirimFiyat.tutar + _kdvTutar;
                }
            }

            return (totalCount, datas.OrderBy(o => o.ToplamFiyat).ToList());
        }

        public async Task<(bool result, string talepTeklifNo)> CreateTalepTeklifByTedarikciAsync(string no, TalepTeklifCreateModel model, TalepTeklifDokuman talepTeklifDokuman, CancellationToken cancellationToken)
        {
            int count = 0;
            // string _no = $"{model.TalepId}-{Guid.NewGuid().ToString().Substring(0, 6)}-{model.TedarikciId}";
            try
            {
                EnumVade? _enumVade = model?.TalepMalzemes?.FirstOrDefault()?.EnumVade;
                EnumOdemeSekli? _enumOdemeSekli = model?.TalepMalzemes?.FirstOrDefault()?.EnumOdemeSekli;
                TalepTeklif talepTeklif = new()
                {
                    TalepTeklifNo = no,
                    IsNakliye = model.IsNakliye,
                    TalepId = model.TalepId,
                    TedarikciId = model.TedarikciId,
                    TeslimTarih = model.TeslimTarih,
                    EnumOdemeSekli = _enumOdemeSekli,
                    EnumVade = _enumVade,
                    TalepMalzemeDetays = new List<TalepMalzemeDetay>()
                };

                foreach (var item in model.TalepMalzemes)
                {
                    var _kdvHesap = BaseEnum.GetEnumKdvName(item.EnumKdv);
                    // var _birimFiyatConvert = Convert.ToSingle(item.BirimFiyat, new CultureInfo("tr-TR"));
                    // string stringValue = item.BirimFiyat.ToString(CultureInfo.InvariantCulture);

                    double s11 = double.Parse(item.TextBirimFiyat, CultureInfo.GetCultureInfo("tr-TR"));
                    string formattedResult = s11.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
                    double _birimFiyat = double.Parse(formattedResult, CultureInfo.GetCultureInfo("tr-TR"));

                    talepTeklif.TalepMalzemeDetays.Add(new()
                    {
                        Aciklama = item.Aciklama,
                        AciklamaTedarikci = item.AciklamaTedarikci,
                        Ad = item.Ad,
                        BirimFiyat = _birimFiyat, // item.BirimFiyat, // _birimFiyatConvert, //item.BirimFiyat,
                        EnumBirim = item.EnumBirim,
                        EnumOdemeSekli = item.EnumOdemeSekli,
                        Kdv = Convert.ToInt64(_kdvHesap), // item.Kdv,
                        EnumKdv = item.EnumKdv,
                        Marka = item.Marka,
                        Miktar = item.Miktar,
                        UstTalepId = item.UstTalepId,
                        TalepMalzemeId = item.TalepMalzemeId,
                        EnumVade = item.EnumVade,
                        ToplamFiyat = (_birimFiyat * item.Miktar), // (item.BirimFiyat * item.Miktar), // item.ToplamFiyat,
                        EnumParaBirim = item.EnumParaBirim
                    });
                }

                talepTeklif.TalepTeklifDokumans = new List<TalepTeklifDokuman>();
                talepTeklif.TalepTeklifDokumans.Add(talepTeklifDokuman);

                var result = await _talepTeklifWriteRepository.InsertAsync(talepTeklif);
                count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                count = 0;
                throw;
            }
            return count != 0 ? (true, no) : (false, "-");
        }
    }
}
