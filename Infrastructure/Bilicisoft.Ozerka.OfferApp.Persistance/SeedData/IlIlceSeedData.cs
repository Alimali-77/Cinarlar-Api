using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.SeedData
{
    public static class IlIlceSeedData
    {
        public static async Task SeedAsync(BilicisoftSPKDbContext context)
        {
            if (!await context.Ils.AnyAsync())
            {
                await SeedIlsAsync(context);
                await SeedIlcesAsync(context);
            }
        }

        private static async Task SeedIlsAsync(BilicisoftSPKDbContext context)
        {
            var ils = new List<Il>
            {
                new Il { SehirName = "ADANA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ADIYAMAN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "AFYON", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "AĞRI", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "AMASYA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ANKARA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ANTALYA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ARTVİN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "AYDIN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BALIKESİR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BİLECİK", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BİNGÖL", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BİTLİS", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BOLU", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BURDUR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BURSA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ÇANAKKALE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ÇANKIRI", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ÇORUM", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "DENİZLİ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "DİYARBAKIR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "EDİRNE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ELAZIĞ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ERZİNCAN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ERZURUM", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ESKİŞEHİR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "GAZİANTEP", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "GİRESUN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "GÜMÜŞHANE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "HAKKARİ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "HATAY", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ISPARTA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "İÇEL", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "İSTANBUL", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "İZMİR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KARS", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KASTAMONU", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KAYSERİ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KIRKLARELİ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KIRŞEHİR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KOCAELİ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KONYA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KÜTAHYA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "MALATYA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "MANİSA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KAHRAMANMARAŞ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "MARDİN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "MUĞLA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "MUŞ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "NEVŞEHİR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "NİĞDE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ORDU", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "RİZE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "SAKARYA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "SAMSUN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "SİİRT", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "SİNOP", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "SİVAS", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "TEKİRDAĞ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "TOKAT", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "TRABZON", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "TUNCELİ", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ŞANLIURFA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "UŞAK", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "VAN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "YOZGAT", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ZONGULDAK", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "AKSARAY", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BAYBURT", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KARAMAN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KIRIKKALE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BATMAN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ŞIRNAK", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "BARTIN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "ARDAHAN", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "IĞDIR", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "YALOVA", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KARABÜK", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "KİLİS", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "OSMANİYE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                new Il { SehirName = "DÜZCE", Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
            };

            await context.Ils.AddRangeAsync(ils);
            await context.SaveChangesAsync();
        }

        private static async Task SeedIlcesAsync(BilicisoftSPKDbContext context)
        {
            var ils = await context.Ils.ToListAsync();
            var ilDict = ils.ToDictionary(i => i.SehirName, i => i.Id);

            var ilces = new List<Ilce>();

            // ADANA İlçeleri (1)
            if (ilDict.TryGetValue("ADANA", out var adanaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "SEYHAN", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "CEYHAN", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FEKE", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAİSALI", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARATAŞ", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOZAN", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "POZANTI", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAİMBEYLİ", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TUFANBEYLİ", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YUMURTALIK", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YÜREĞİR", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALADAĞ", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İMAMOĞLU", SehirId = adanaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ADIYAMAN İlçeleri (2)
            if (ilDict.TryGetValue("ADIYAMAN", out var adiyamanId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ADIYAMAN MERKEZ", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BESNİ", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇELİKHAN", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GERGER", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLBAŞI", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAHTA", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAMSAT", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİNCİK", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TUT", SehirId = adiyamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // AFYON İlçeleri (3)
            if (ilDict.TryGetValue("AFYON", out var afyonId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AFYONMERKEZ", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOLVADİN", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAY", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DAZKIRI", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DİNAR", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EMİRDAĞ", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İHSANİYE", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SANDIKLI", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİNANPAŞA", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SULDANDAĞI", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞUHUT", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAŞMAKÇI", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAYAT", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İŞCEHİSAR", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇOBANLAR", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EVCİLER", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HOCALAR", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIZILÖREN", SehirId = afyonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // AĞRI İlçeleri (4)
            if (ilDict.TryGetValue("AĞRI", out var agriId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AĞRI MERKEZ", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DİYADİN", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOĞUBEYAZIT", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ELEŞKİRT", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAMUR", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PATNOS", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TAŞLIÇAY", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TUTAK", SehirId = agriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // AMASYA İlçeleri (5)
            if (ilDict.TryGetValue("AMASYA", out var amasyaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AMASYA MERKEZ", SehirId = amasyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖYNÜÇEK", SehirId = amasyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜMÜŞHACIKÖYÜ", SehirId = amasyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MERZİFON", SehirId = amasyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SULUOVA", SehirId = amasyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TAŞOVA", SehirId = amasyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAMAMÖZÜ", SehirId = amasyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ANKARA İlçeleri (6)
            if (ilDict.TryGetValue("ANKARA", out var ankaraId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ALTINDAĞ", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYAS", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BALA", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEYPAZARI", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAMLIDERE", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇANKAYA", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇUBUK", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ELMADAĞ", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜDÜL", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAYMANA", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KALECİK", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIZILCAHAMAM", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NALLIHAN", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "POLATLI", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞEREFLİKOÇHİSAR", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİMAHALLE", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLBAŞI", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEÇİÖREN", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MAMAK", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİNCAN", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAZAN", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKYURT", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ETİMESGUT", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EVREN", SehirId = ankaraId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ANTALYA İlçeleri (7)
            if (ilDict.TryGetValue("ANTALYA", out var antalyaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ANSEKİ", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALANYA", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ANTALYA MERKEZİ", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ELMALI", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FİNİKE", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GAZİPAŞA", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜNDOĞMUŞ", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAŞ", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KORKUTELİ", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KUMLUCA", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MANAVGAT", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SERİK", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEMRE", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İBRADI", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEMER", SehirId = antalyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ARTVİN İlçeleri (8)
            if (ilDict.TryGetValue("ARTVİN", out var artvinId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ARDANUÇ", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARHAVİ", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARTVİN MERKEZ", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BORÇKA", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HOPA", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞAVŞAT", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YUSUFELİ", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MURGUL", SehirId = artvinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // AYDIN İlçeleri (9)
            if (ilDict.TryGetValue("AYDIN", out var aydinId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AYDIN MERKEZ", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZDOĞAN", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİNE", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GERMENCİK", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARACASU", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOÇARLI", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KUŞADASI", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KUYUCAK", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NAZİLLİ", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SÖKE", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SULTANHİSAR", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİPAZAR", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BUHARKENT", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İNCİRLİOVA", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARPUZLU", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÖŞK", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DİDİM", SehirId = aydinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BALIKESİR İlçeleri (10)
            if (ilDict.TryGetValue("BALIKESİR", out var balikesirId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AYVALIK", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BALIKESİR MERKEZ", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BALYA", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BANDIRMA", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BİGADİÇ", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BURHANİYE", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DURSUNBEY", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EDREMİT", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERDEK", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖNEN", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAVRAN", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İVRİNDİ", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEPSUT", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MANYAS", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAVAŞTEPE", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SINDIRGI", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SUSURLUK", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MARMARA", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖMEÇ", SehirId = balikesirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BİLECİK İlçeleri (11)
            if (ilDict.TryGetValue("BİLECİK", out var bilecikId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BİLECİK MERKEZ", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZÜYÜK", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLPAZARI", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OSMANELİ", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PAZARYERİ", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SÖĞÜT", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİPAZAR", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İNHİSAR", SehirId = bilecikId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BİNGÖL İlçeleri (12)
            if (ilDict.TryGetValue("BİNGÖL", out var bingolId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BİNGÖL MERKEZ", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GENÇ", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARLIOVA", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KİGI", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SOLHAN", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ADAKLI", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAYLADERE", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YEDİSU", SehirId = bingolId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BİTLİS İlçeleri (13)
            if (ilDict.TryGetValue("BİTLİS", out var bitlisId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ADİLCEVAZ", SehirId = bitlisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AHLAT", SehirId = bitlisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BİTLİS MERKEZ", SehirId = bitlisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HİZAN", SehirId = bitlisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUTKİ", SehirId = bitlisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TATVAN", SehirId = bitlisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜROYMAK", SehirId = bitlisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BOLU İlçeleri (14)
            if (ilDict.TryGetValue("BOLU", out var boluId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BOLU MERKEZ", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GEREDE", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖYNÜK", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIBRISCIK", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MENGEN", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUDURNU", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SEBEN", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DÖRTDİVAN", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİÇAĞA", SehirId = boluId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BURDUR İlçeleri (15)
            if (ilDict.TryGetValue("BURDUR", out var burdurId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AĞLASUN", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BUCAK", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BURDUR MERKEZ", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLHİSAR", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TEFENNİ", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YEŞİLOVA", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAMANLI", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEMER", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALTINYAYLA", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAVDIR", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇELTİKÇİ", SehirId = burdurId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BURSA İlçeleri (16)
            if (ilDict.TryGetValue("BURSA", out var bursaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "GEMLİK", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İNEGÖL", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İZNİK", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARACABEY", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KELES", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUDANYA", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUSTAFA K. PAŞA", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ORHANELİ", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ORHANGAZİ", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİŞEHİR", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BÜYÜK ORHAN", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HARMANCIK", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NÜLİFER", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OSMAN GAZİ", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YILDIRIM", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜRSU", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KESTEL", SehirId = bursaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ÇANAKKALE İlçeleri (17)
            if (ilDict.TryGetValue("ÇANAKKALE", out var canakkaleId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ÇANAKKALE MERKEZ", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYVACIK", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAYRAMİÇ", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BİGA", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZCAADA", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAN", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ECEABAT", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EZİNE", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "LAPSEKİ", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİCE", SehirId = canakkaleId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ÇANKIRI İlçeleri (18)
            if (ilDict.TryGetValue("ÇANKIRI", out var cankiriId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ÇANKIRI MERKEZ", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇERKEŞ", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ELDİVAN", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ILGAZ", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KURŞUNLU", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ORTA", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞABANÖZÜ", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAPRAKLI", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ATKARACALAR", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIZILIRMAK", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAYRAMÖREN", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KORGUN", SehirId = cankiriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ÇORUM İlçeleri (19)
            if (ilDict.TryGetValue("ÇORUM", out var corumId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ALACA", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAYAT", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇORUM MERKEZ", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İKSİPLİ", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARGI", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MECİTÖZÜ", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ORTAKÖY", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OSMANCIK", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SUNGURLU", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DODURGA", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "LAÇİN", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OĞUZLAR", SehirId = corumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // DENİZLİ İlçeleri (20)
            if (ilDict.TryGetValue("DENİZLİ", out var denizliId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "DENİZLİ MERKEZ", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ACIPAYAM", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BULDAN", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAL", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAMELİ", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇARDAK", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİVRİL", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜNEY", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KALE", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARAYKÖY", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TAVAS", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BABADAĞ", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEKİLLİ", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HONAZ", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SERİNHİSAR", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKKÖY", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAKLAN", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEYAĞAÇ", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZKURT", SehirId = denizliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // DİYARBAKIR İlçeleri (21)
            if (ilDict.TryGetValue("DİYARBAKIR", out var diyarbakirId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "DİYARBAKIR MERKEZ", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BİSMİL", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇERMİK", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇINAR", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇÜNGÜŞ", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DİCLE", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERGANİ", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HANİ", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAZRO", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KULP", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "LİCE", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİLVAN", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EĞİL", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOCAKÖY", SehirId = diyarbakirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // EDİRNE İlçeleri (22)
            if (ilDict.TryGetValue("EDİRNE", out var edirneId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "EDİRNE MERKEZ", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ENEZ", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAVSA", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İPSALA", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEŞAN", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "LALAPAŞA", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MERİÇ", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "UZUNKÖPRÜ", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SÜLOĞLU", SehirId = edirneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ELAZIĞ İlçeleri (23)
            if (ilDict.TryGetValue("ELAZIĞ", out var elazigId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ELAZIĞ MERKEZ", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AĞIN", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BASKİL", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAKOÇAN", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEBAN", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MADEN", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PALU", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİVRİCE", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARICAK", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOVANCILAR", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALACAKAYA", SehirId = elazigId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ERZİNCAN İlçeleri (24)
            if (ilDict.TryGetValue("ERZİNCAN", out var erzincanId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ÇAYIRLI", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERZİNCAN MERKEZ", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İLİÇ", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEMAH", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEMALİYE", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "REFAHİYE", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TERCAN", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OTLUKBELİ", SehirId = erzincanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ERZURUM İlçeleri (25)
            if (ilDict.TryGetValue("ERZURUM", out var erzurumId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ERZURUM MERKEZ", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PALANDÖKEN", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AŞKALE", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAT", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HINIS", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HORASAN", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OLTU", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İSPİR", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAYAZI", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NARMAN", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OLUR", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PASİNLER", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞENKAYA", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TEKMAN", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TORTUM", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAÇOBAN", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "UZUNDERE", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PAZARYOLU", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ILICA", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÖPRÜKÖY", SehirId = erzurumId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ESKİŞEHİR İlçeleri (26)
            if (ilDict.TryGetValue("ESKİŞEHİR", out var eskisehirId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ESKİŞEHİR MERKEZ", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİFTELER", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MAHMUDİYE", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MİHALIÇLIK", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARICAKAYA", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SEYİTGAZİ", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİVRİHİSAR", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALPU", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEYLİKOVA", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İNÖNÜ", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜNYÜZÜ", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAN", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MİHALGAZİ", SehirId = eskisehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // GAZİANTEP İlçeleri (27)
            if (ilDict.TryGetValue("GAZİANTEP", out var gaziantepId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ARABAN", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İSLAHİYE", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NİZİP", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OĞUZELİ", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAVUZELİ", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞAHİNBEY", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞEHİT KAMİL", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARKAMIŞ", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NURDAĞI", SehirId = gaziantepId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // GİRESUN İlçeleri (28)
            if (ilDict.TryGetValue("GİRESUN", out var giresunId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ALUCRA", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BULANCAK", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DERELİ", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ESPİYE", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EYNESİL", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GİRESUN MERKEZ", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖRELE", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEŞAP", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞEBİNKARAHİSAR", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TİREBOLU", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PİPAZİZ", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAĞLIDERE", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAMOLUK", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇANAKÇI", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOĞANKENT", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜCE", SehirId = giresunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // GÜMÜŞHANE İlçeleri (29)
            if (ilDict.TryGetValue("GÜMÜŞHANE", out var gumushaneId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "GÜMÜŞHANE MERKEZ", SehirId = gumushaneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KELKİT", SehirId = gumushaneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞİRAN", SehirId = gumushaneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TORUL", SehirId = gumushaneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÖSE", SehirId = gumushaneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÜRTÜN", SehirId = gumushaneId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // HAKKARİ İlçeleri (30)
            if (ilDict.TryGetValue("HAKKARİ", out var hakkariId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "HAKKARİ MERKEZ", SehirId = hakkariId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇUKURCA", SehirId = hakkariId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞEMDİNLİ", SehirId = hakkariId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YÜKSEKOVA", SehirId = hakkariId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // HATAY İlçeleri (31)
            if (ilDict.TryGetValue("HATAY", out var hatayId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ALTINÖZÜ", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DÖRTYOL", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HATAY MERKEZ", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HASSA", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İSKENDERUN", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIRIKHAN", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "REYHANLI", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAMANDAĞ", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAYLADAĞ", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERZİN", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BELEN", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KUMLU", SehirId = hatayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ISPARTA İlçeleri (32)
            if (ilDict.TryGetValue("ISPARTA", out var ispartaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ISPARTA MERKEZ", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ATABEY", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEÇİBORLU", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EĞİRDİR", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GELENDOST", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİNİRKENT", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULUBORLU", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YALVAÇ", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKSU", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖNEN", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİŞAR BADEMLİ", SehirId = ispartaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // İÇEL (MERSİN) İlçeleri (33)
            if (ilDict.TryGetValue("İÇEL", out var icelId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "MERSİN MERKEZ", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ANAMUR", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERDEMLİ", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜLNAR", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUT", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİLİFKE", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TARSUS", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYDINCIK", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZYAZI", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAMLIYAYLA", SehirId = icelId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // İSTANBUL İlçeleri (34)
            if (ilDict.TryGetValue("İSTANBUL", out var istanbulId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ADALAR", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAKIRKÖY", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEŞİKTAŞ", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEYKOZ", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEYOĞLU", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇATALCA", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EMİNÖNÜ", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EYÜP", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FATİH", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GAZİOSMANPAŞA", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KADIKÖY", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARTAL", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIYER", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİLİVRİ", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞİLE", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞİŞLİ", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÜSKÜDAR", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ZEYTİNBURNU", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BÜYÜKÇEKMECE", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAĞITHANE", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÜÇÜKÇEKMECE", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PENDİK", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÜMRANİYE", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAYRAMPAŞA", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AVCILAR", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAĞCILAR", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAHÇELİEVLER", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜNGÖREN", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MALTEPE", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SULTANBEYLİ", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TUZLA", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ESENLER", SehirId = istanbulId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // İZMİR İlçeleri (35)
            if (ilDict.TryGetValue("İZMİR", out var izmirId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ALİAĞA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAYINDIR", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BERGAMA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BORNOVA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇEŞME", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DİKİLİ", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FOÇA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARABURUN", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARŞIYAKA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KEMALPAŞA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KINIK", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KİRAZ", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MENEMEN", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÖDEMİŞ", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SEFERİHİSAR", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SELÇUK", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TİRE", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TORBALI", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "URLA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEYDAĞ", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BUCA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KONAK", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MENDERES", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BALÇOVA", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİGLİ", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GAZİEMİR", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NARLIDERE", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜZELBAHÇE", SehirId = izmirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KARS İlçeleri (36)
            if (ilDict.TryGetValue("KARS", out var karsId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "KARS MERKEZ", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARPAÇAY", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DİGOR", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAĞIZMAN", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIKAMIŞ", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SELİM", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SUSUZ", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKYAKA", SehirId = karsId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KASTAMONU İlçeleri (37)
            if (ilDict.TryGetValue("KASTAMONU", out var kastamonuId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ABANA", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KASTAMONU MERKEZ", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARAÇ", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AZDAVAY", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZKURT", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "CİDE", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇATALZEYTİN", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DADAY", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEVREKANİ", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İNEBOLU", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÜRE", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TAŞKÖPRÜ", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TOSYA", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İHSANGAZİ", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PINARBAŞI", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞENPAZAR", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AĞLI", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOĞANYURT", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HANÖNÜ", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SEYDİLER", SehirId = kastamonuId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KAYSERİ İlçeleri (38)
            if (ilDict.TryGetValue("KAYSERİ", out var kayseriId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BÜNYAN", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEVELİ", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FELAHİYE", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İNCESU", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PINARBAŞI", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIOĞLAN", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIZ", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TOMARZA", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAHYALI", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YEŞİLHİSAR", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKKIŞLA", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TALAS", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOCASİNAN", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MELİKGAZİ", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HACILAR", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÖZVATAN", SehirId = kayseriId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KIRKLARELİ İlçeleri (39)
            if (ilDict.TryGetValue("KIRKLARELİ", out var kirklareliId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "KIRKKLARELİ MERKEZ", SehirId = kirklareliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BABAESKİ", SehirId = kirklareliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEMİRKÖY", SehirId = kirklareliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOFÇAY", SehirId = kirklareliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "LÜLEBURGAZ", SehirId = kirklareliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "VİZE", SehirId = kirklareliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KIRŞEHİR İlçeleri (40)
            if (ilDict.TryGetValue("KIRŞEHİR", out var kirsehirId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "KIRŞEHİR MERKEZ", SehirId = kirsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİÇEKDAĞI", SehirId = kirsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAMAN", SehirId = kirsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUCUR", SehirId = kirsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKPINAR", SehirId = kirsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKÇAKENT", SehirId = kirsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZTEPE", SehirId = kirsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KOCAELİ İlçeleri (41)
            if (ilDict.TryGetValue("KOCAELİ", out var kocaeliId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "KOCAELİ MERKEZ", SehirId = kocaeliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GEBZE", SehirId = kocaeliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLCÜK", SehirId = kocaeliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KANDIRA", SehirId = kocaeliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAMÜRSEL", SehirId = kocaeliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÖRFEZ", SehirId = kocaeliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DERİNCE", SehirId = kocaeliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KONYA İlçeleri (42)
            if (ilDict.TryGetValue("KONYA", out var konyaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "KONYA MERKEZ", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKŞEHİR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEYŞEHİR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZKIR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "CİHANBEYLİ", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇUMRA", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOĞANHİSAR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EREĞLİ", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HADİM", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ILGIN", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KADINHANI", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAPINAR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KULU", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARAYÖNÜ", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SEYDİŞEHİR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YUNAK", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKÖREN", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALTINEKİN", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEREBUCAK", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HÜYÜK", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARATAY", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MERAM", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SELÇUKLU", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TAŞKENT", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AHIRLI", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇELTİK", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DERBENT", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EMİRGAZİ", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜNEYSINIR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HALKAPINAR", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TUZLUKÇU", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YALIHÜYÜK", SehirId = konyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KÜTAHYA İlçeleri (43)
            if (ilDict.TryGetValue("KÜTAHYA", out var kutahyaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "KÜTAHYA MERKEZ", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALTINTAŞ", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOMANİÇ", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EMET", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GEDİZ", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİMAV", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TAVŞANLI", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ASLANAPA", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DUMLUPINAR", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HİSARCIK", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞAPHANE", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAVDARHİSAR", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PAZARLAR", SehirId = kutahyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // MALATYA İlçeleri (44)
            if (ilDict.TryGetValue("MALATYA", out var malatyaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "MALATYA MERKEZ", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKÇADAĞ", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARAPGİR", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARGUVAN", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DARENDE", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOĞANŞEHİR", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HEKİMHAN", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PÜTÜRGE", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YEŞİLYURT", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BATTALGAZİ", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOĞANYOL", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KALE", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KULUNCAK", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAZIHAN", SehirId = malatyaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // MANİSA İlçeleri (45)
            if (ilDict.TryGetValue("MANİSA", out var manisaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AKHİSAR", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALAŞEHİR", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEMİRCİ", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖRDES", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIRKAĞAÇ", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KULA", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MANİSA MERKEZ", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SALİHLİ", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIGÖL", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARUHANLI", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SELENDİ", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SOMA", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TURGUTLU", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AHMETLİ", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLMARMARA", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÖPRÜBAŞI", SehirId = manisaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KAHRAMANMARAŞ İlçeleri (46)
            if (ilDict.TryGetValue("KAHRAMANMARAŞ", out var kahramanmarasId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AFŞİN", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ANDIRIN", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ELBİSTAN", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖKSUN", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAHRAMANMARAŞ MERKEZ", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PAZARCIK", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TÜRKOĞLU", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAĞLAYANCERİT", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EKİNÖZÜ", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NURHAK", SehirId = kahramanmarasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // MARDİN İlçeleri (47)
            if (ilDict.TryGetValue("MARDİN", out var mardinId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "DERİK", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIZILTEPE", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MARDİN MERKEZ", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MAZIDAĞI", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MİDYAT", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NUSAYBİN", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÖMERLİ", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAVUR", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YEŞİLLİ", SehirId = mardinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // MUĞLA İlçeleri (48)
            if (ilDict.TryGetValue("MUĞLA", out var muglaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BODRUM", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DATÇA", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FETHİYE", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÖYCEĞİZ", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MARMARİS", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MİLAS", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUĞLA MERKEZ", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULA", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YATAĞAN", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DALAMAN", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAVAKLI DERE", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ORTACA", SehirId = muglaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // MUŞ İlçeleri (49)
            if (ilDict.TryGetValue("MUŞ", out var musId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BULANIK", SehirId = musId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MALAZGİRT", SehirId = musId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUŞ MERKEZ", SehirId = musId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "VARTO", SehirId = musId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HASKÖY", SehirId = musId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KORKUT", SehirId = musId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // NEVŞEHİR İlçeleri (50)
            if (ilDict.TryGetValue("NEVŞEHİR", out var nevsehirId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "NEVŞEHİR MERKEZ", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AVANOS", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DERİNKUYU", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜLŞEHİR", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HACIBEKTAŞ", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOZAKLI", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÜRGÜP", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ACIGÖL", SehirId = nevsehirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // NİĞDE İlçeleri (51)
            if (ilDict.TryGetValue("NİĞDE", out var nigdeId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "NİĞDE MERKEZ", SehirId = nigdeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOR", SehirId = nigdeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAMARDI", SehirId = nigdeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULUKIŞLA", SehirId = nigdeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALTUNHİSAR", SehirId = nigdeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİFTLİK", SehirId = nigdeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ORDU İlçeleri (52)
            if (ilDict.TryGetValue("ORDU", out var orduId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AKKUŞ", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYBASTI", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FATSA", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLKÖY", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KORGAN", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KUMRU", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MESUDİYE", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ORDU MERKEZ", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PERŞEMBE", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULUBEY", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÜNYE", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜLYALI", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜRGENTEPE", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAMAŞ", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇATALPINAR", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAYBAŞI", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İKİZCE", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KABADÜZ", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KABATAŞ", SehirId = orduId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // RİZE İlçeleri (53)
            if (ilDict.TryGetValue("RİZE", out var rizeId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "RİZE MERKEZ", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARDEŞEN", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAMLIHEMŞİN", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAYELİ", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FINDIKLI", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İKİZDERE", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KALKANDERE", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PAZAR", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜNEYSU", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEREPAZARI", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HEMŞİN", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İYİDERE", SehirId = rizeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // SAKARYA İlçeleri (54)
            if (ilDict.TryGetValue("SAKARYA", out var sakaryaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AKYAZI", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GEYVE", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HENDEK", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARASU", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAYNARCA", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAKARYA MERKEZ", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PAMUKOVA", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TARAKLI", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "FERİZLİ", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAPÜRÇEK", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SÖĞÜTLÜ", SehirId = sakaryaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // SAMSUN İlçeleri (55)
            if (ilDict.TryGetValue("SAMSUN", out var samsunId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ALAÇAM", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAFRA", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇARŞAMBA", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAVZA", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAVAK", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "LADİK", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAMSUN MERKEZ", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TERME", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "VEZİRKÖPRÜ", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ASARCIK", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ONDOKUZMAYIS", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SALIPAZARI", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TEKKEKÖY", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYVACIK", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAKAKENT", SehirId = samsunId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // SİİRT İlçeleri (56)
            if (ilDict.TryGetValue("SİİRT", out var siirtId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BAYKAN", SehirId = siirtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERUH", SehirId = siirtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KURTALAN", SehirId = siirtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PERVARİ", SehirId = siirtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİİRT MERKEZ", SehirId = siirtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞİRVARİ", SehirId = siirtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYDINLAR", SehirId = siirtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // SİNOP İlçeleri (57)
            if (ilDict.TryGetValue("SİNOP", out var sinopId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AYANCIK", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOYABAT", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİNOP MERKEZ", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DURAĞAN", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERGELEK", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GERZE", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TÜRKELİ", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DİKMEN", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARAYDÜZÜ", SehirId = sinopId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // SİVAS İlçeleri (58)
            if (ilDict.TryGetValue("SİVAS", out var sivasId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "DİVRİĞİ", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GEMEREK", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜRÜN", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAFİK", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İMRANLI", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KANGAL", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOYUL HİSAR", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİVAS MERKEZ", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SU ŞEHRİ", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞARKIŞLA", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YILDIZELİ", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ZARA", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKINCILAR", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALTINYAYLA", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DOĞANŞAR", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜLOVA", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULAŞ", SehirId = sivasId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // TEKİRDAĞ İlçeleri (59)
            if (ilDict.TryGetValue("TEKİRDAĞ", out var tekirdagId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "TEKİRDAĞ MERKEZ", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇERKEZKÖY", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇORLU", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAYRABOLU", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MALKARA", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MURATLI", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARAY", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞARKÖY", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MARAMARAEREĞLİSİ", SehirId = tekirdagId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // TOKAT İlçeleri (60)
            if (ilDict.TryGetValue("TOKAT", out var tokatId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ALMUS", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARTOVA", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TOKAT MERKEZ", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERBAA", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NİKSAR", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "REŞADİYE", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TURHAL", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ZİLE", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PAZAR", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YEŞİLYURT", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAŞÇİFTLİK", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SULUSARAY", SehirId = tokatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // TRABZON İlçeleri (61)
            if (ilDict.TryGetValue("TRABZON", out var trabzonId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "TRABZON MERKEZ", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKÇAABAT", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARAKLI", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARŞİN", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAYKARA", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MAÇKA", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OF", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SÜRMENE", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TONYA", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "VAKFIKEBİR", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YOMRA", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEŞİKDÜZÜ", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞALPAZARI", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇARŞIBAŞI", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DERNEKPAZARI", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DÜZKÖY", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HAYRAT", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KÖPRÜBAŞI", SehirId = trabzonId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // TUNCELİ İlçeleri (62)
            if (ilDict.TryGetValue("TUNCELİ", out var tunceliId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "TUNCELİ MERKEZ", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇEMİŞGEZEK", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HOZAT", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MAZGİRT", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "NAZİMİYE", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OVACIK", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PERTEK", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "PÜLÜMÜR", SehirId = tunceliId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ŞANLIURFA İlçeleri (63)
            if (ilDict.TryGetValue("ŞANLIURFA", out var sanliurfaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ŞANLIURFA MERKEZ", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKÇAKALE", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BİRECİK", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOZOVA", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "CEYLANPINAR", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HALFETİ", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HİLVAN", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİVEREK", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SURUÇ", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "VİRANŞEHİR", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HARRAN", SehirId = sanliurfaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // UŞAK İlçeleri (64)
            if (ilDict.TryGetValue("UŞAK", out var usakId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BANAZ", SehirId = usakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EŞME", SehirId = usakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAHALLI", SehirId = usakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİVASLI", SehirId = usakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULUBEY", SehirId = usakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "UŞAK MERKEZ", SehirId = usakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // VAN İlçeleri (65)
            if (ilDict.TryGetValue("VAN", out var vanId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BAŞKALE", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "VAN MERKEZ", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EDREMİT", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇATAK", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ERCİŞ", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GEVAŞ", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜRPINAR", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MURADİYE", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÖZALP", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAHÇESARAY", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇALDIRAN", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARAY", SehirId = vanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // YOZGAT İlçeleri (66)
            if (ilDict.TryGetValue("YOZGAT", out var yozgatId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AKDAĞMADENİ", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BOĞAZLIYAN", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YOZGAT MERKEZ", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇAYIRALAN", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇEKEREK", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIKAYA", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SORGUN", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞEFAATLI", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YERKÖY", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KADIŞEHRİ", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARAYKENT", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİFAKILI", SehirId = yozgatId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ZONGULDAK İlçeleri (67)
            if (ilDict.TryGetValue("ZONGULDAK", out var zonguldakId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ÇAYCUMA", SehirId = zonguldakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEVREK", SehirId = zonguldakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ZONGULDAK MERKEZ", SehirId = zonguldakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "EREĞLİ", SehirId = zonguldakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALAPLI", SehirId = zonguldakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖKÇEBEY", SehirId = zonguldakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // AKSARAY İlçeleri (68)
            if (ilDict.TryGetValue("AKSARAY", out var aksarayId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "AKSARAY MERKEZ", SehirId = aksarayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ORTAKÖY", SehirId = aksarayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AĞAÇÖREN", SehirId = aksarayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜZELYURT", SehirId = aksarayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIYAHŞİ", SehirId = aksarayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ESKİL", SehirId = aksarayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜLAĞAÇ", SehirId = aksarayId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BAYBURT İlçeleri (69)
            if (ilDict.TryGetValue("BAYBURT", out var bayburtId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BAYBURT MERKEZ", SehirId = bayburtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYDINTEPE", SehirId = bayburtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DEMİRÖZÜ", SehirId = bayburtId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KARAMAN İlçeleri (70)
            if (ilDict.TryGetValue("KARAMAN", out var karamanId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ERMENEK", SehirId = karamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAMAN MERKEZ", SehirId = karamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AYRANCI", SehirId = karamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAZIMKARABEKİR", SehirId = karamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAŞYAYLA", SehirId = karamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SARIVELİLER", SehirId = karamanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KIRIKKALE İlçeleri (71)
            if (ilDict.TryGetValue("KIRIKKALE", out var kirikkalId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "DERİCE", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KESKİN", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KIRIKKALE MERKEZ", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SALAK YURT", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BAHŞİLİ", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BALIŞEYH", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇELEBİ", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAKEÇİLİ", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YAHŞİHAN", SehirId = kirikkalId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BATMAN İlçeleri (72)
            if (ilDict.TryGetValue("BATMAN", out var batmanId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BATMAN MERKEZ", SehirId = batmanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "BEŞİRİ", SehirId = batmanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GERCÜŞ", SehirId = batmanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KOZLUK", SehirId = batmanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SASON", SehirId = batmanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HASANKEYF", SehirId = batmanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ŞIRNAK İlçeleri (73)
            if (ilDict.TryGetValue("ŞIRNAK", out var sirnakId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BEYTÜŞŞEBAP", SehirId = sirnakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ŞIRNAK MERKEZ", SehirId = sirnakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "CİZRE", SehirId = sirnakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "İDİL", SehirId = sirnakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SİLOPİ", SehirId = sirnakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULUDERE", SehirId = sirnakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜÇLÜKONAK", SehirId = sirnakId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // BARTIN İlçeleri (74)
            if (ilDict.TryGetValue("BARTIN", out var bartinId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BARTIN MERKEZ", SehirId = bartinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KURUCAŞİLE", SehirId = bartinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ULUS", SehirId = bartinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AMASRA", SehirId = bartinId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // ARDAHAN İlçeleri (75)
            if (ilDict.TryGetValue("ARDAHAN", out var ardahanId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "ARDAHAN MERKEZ", SehirId = ardahanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLE", SehirId = ardahanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇILDIR", SehirId = ardahanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HANAK", SehirId = ardahanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "POSOF", SehirId = ardahanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DAMAL", SehirId = ardahanId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // IĞDIR İlçeleri (76)
            if (ilDict.TryGetValue("IĞDIR", out var igdirId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "IĞDIR MERKEZ", SehirId = igdirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARALIK", SehirId = igdirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TUZLUCA", SehirId = igdirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARAKOYUNLU", SehirId = igdirId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // YALOVA İlçeleri (77)
            if (ilDict.TryGetValue("YALOVA", out var yalovaId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "YALOVA MERKEZ", SehirId = yalovaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ALTINOVA", SehirId = yalovaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ARMUTLU", SehirId = yalovaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇINARCIK", SehirId = yalovaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİFTLİKKÖY", SehirId = yalovaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TERMAL", SehirId = yalovaId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KARABÜK İlçeleri (78)
            if (ilDict.TryGetValue("KARABÜK", out var karabukId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "EFLANİ", SehirId = karabukId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ESKİPAZAR", SehirId = karabukId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KARABÜK MERKEZ", SehirId = karabukId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OVACIK", SehirId = karabukId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SAFRANBOLU", SehirId = karabukId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YENİCE", SehirId = karabukId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // KİLİS İlçeleri (79)
            if (ilDict.TryGetValue("KİLİS", out var kilisId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "KİLİS MERKEZ", SehirId = kilisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ELBEYLİ", SehirId = kilisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "MUSABEYLİ", SehirId = kilisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "POLATELİ", SehirId = kilisId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // OSMANİYE İlçeleri (80)
            if (ilDict.TryGetValue("OSMANİYE", out var osmaniyeId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "BAHÇE", SehirId = osmaniyeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KADİRLİ", SehirId = osmaniyeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "OSMANİYE MERKEZ", SehirId = osmaniyeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "DÜZİÇİ", SehirId = osmaniyeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "HASANBEYLİ", SehirId = osmaniyeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "SUMBAŞ", SehirId = osmaniyeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "TOPRAKKALE", SehirId = osmaniyeId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            // DÜZCE İlçeleri (81)
            if (ilDict.TryGetValue("DÜZCE", out var duzceId))
            {
                ilces.AddRange(new[]
                {
                    new Ilce { IlceName = "DÜZCE MERKEZ", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "AKÇAKOCA", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "YIĞILCA", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "CUMAYERİ", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÖLYAKA", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "ÇİLİMLİ", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "GÜMÜŞOVA", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now },
                    new Ilce { IlceName = "KAYNAŞLI", SehirId = duzceId, Durum = CommonStatus.Active, EklemeTarih = DateTime.Now }
                });
            }

            await context.Ilces.AddRangeAsync(ilces);
            await context.SaveChangesAsync();
        }
    }
}