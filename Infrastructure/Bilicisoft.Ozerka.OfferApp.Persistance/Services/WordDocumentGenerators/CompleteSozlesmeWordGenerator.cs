using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using System.Globalization;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services.WordDocumentGenerators
{
    public class CompleteSozlesmeWordGenerator
    {
        private readonly CultureInfo _culture;

        public CompleteSozlesmeWordGenerator()
        {
            _culture = new CultureInfo("tr-TR");
        }

        public byte[] GenerateCompleteSozlesmeWord(Sozlesme sozlesme)
        {
            using (var stream = new MemoryStream())
            {
                using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
                {
                    var mainPart = document.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    var body = mainPart.Document.AppendChild(new Body());

                    AddCompleteStyles(mainPart);
                    AddDocumentHeaderFooter(mainPart, sozlesme);
                    GenerateCompleteDocumentContent(body, sozlesme);

                    mainPart.Document.Save();
                }

                return stream.ToArray();
            }
        }

        private void AddCompleteStyles(MainDocumentPart mainPart)
        {
            var styleDefinitionsPart = mainPart.AddNewPart<StyleDefinitionsPart>();
            var styles = new Styles();

            // Normal style
            var normalStyle = new Style()
            {
                Type = StyleValues.Paragraph,
                StyleId = "Normal",
                Default = true
            };
            normalStyle.Append(new Name() { Val = "Normal" });
            normalStyle.Append(new RunProperties(
                new FontSize() { Val = "22" },
                new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri" }
            ));
            normalStyle.Append(new ParagraphProperties(
                new SpacingBetweenLines() { After = "120" },
                new Justification() { Val = JustificationValues.Both }
            ));
            styles.Append(normalStyle);

            // Header style
            var headerStyle = new Style()
            {
                Type = StyleValues.Paragraph,
                StyleId = "Header"
            };
            headerStyle.Append(new Name() { Val = "Header" });
            headerStyle.Append(new RunProperties(
                new FontSize() { Val = "28" },
                new Bold(),
                new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri" }
            ));
            headerStyle.Append(new ParagraphProperties(
                new Justification() { Val = JustificationValues.Center },
                new SpacingBetweenLines() { Before = "240", After = "240" }
            ));
            styles.Append(headerStyle);

            // Title style
            var titleStyle = new Style()
            {
                Type = StyleValues.Paragraph,
                StyleId = "Title"
            };
            titleStyle.Append(new Name() { Val = "Title" });
            titleStyle.Append(new RunProperties(
                new FontSize() { Val = "32" },
                new Bold(),
                new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri" }
            ));
            titleStyle.Append(new ParagraphProperties(
                new Justification() { Val = JustificationValues.Center },
                new SpacingBetweenLines() { Before = "480", After = "480" }
            ));
            styles.Append(titleStyle);

            // Section header style
            var sectionStyle = new Style()
            {
                Type = StyleValues.Paragraph,
                StyleId = "SectionHeader"
            };
            sectionStyle.Append(new Name() { Val = "Section Header" });
            sectionStyle.Append(new RunProperties(
                new FontSize() { Val = "24" },
                new Bold(),
                new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri" }
            ));
            sectionStyle.Append(new ParagraphProperties(
                new SpacingBetweenLines() { Before = "360", After = "180" }
            ));
            styles.Append(sectionStyle);

            // Subsection style
            var subsectionStyle = new Style()
            {
                Type = StyleValues.Paragraph,
                StyleId = "Subsection"
            };
            subsectionStyle.Append(new Name() { Val = "Subsection" });
            subsectionStyle.Append(new RunProperties(
                new FontSize() { Val = "22" },
                new Bold(),
                new RunFonts() { Ascii = "Calibri", HighAnsi = "Calibri" }
            ));
            subsectionStyle.Append(new ParagraphProperties(
                new SpacingBetweenLines() { Before = "240", After = "120" }
            ));
            styles.Append(subsectionStyle);

            styleDefinitionsPart.Styles = styles;
        }

        private void AddDocumentHeaderFooter(MainDocumentPart mainPart, Sozlesme sozlesme)
        {
            // Header
            var headerPart = mainPart.AddNewPart<HeaderPart>();
            var header = new Header();

            var headerTable = new Table();
            var headerTableProps = new TableProperties();
            headerTableProps.Append(new TableWidth() { Width = "0", Type = TableWidthUnitValues.Auto });
            headerTable.Append(headerTableProps);

            var headerRow = new TableRow();

            var leftCell = new TableCell();
            leftCell.Append(new Paragraph(new Run(
                new RunProperties(new FontSize() { Val = "18" }),
                new Text($"SÖZLEŞME NO: {sozlesme.SozlesmeNumarasi}")
            )));

            var rightCell = new TableCell();
            rightCell.Append(new Paragraph(
                new ParagraphProperties(new Justification() { Val = JustificationValues.Right }),
                new Run(new RunProperties(new FontSize() { Val = "18" }),
                new Text($"Tarih: {sozlesme.SozlesmeImzaTarihi:dd.MM.yyyy}"))
            ));

            headerRow.Append(leftCell, rightCell);
            headerTable.Append(headerRow);
            header.Append(headerTable);
            headerPart.Header = header;

            // Footer
            var footerPart = mainPart.AddNewPart<FooterPart>();
            var footer = new Footer();

            var footerPara = new Paragraph();
            footerPara.Append(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
            footerPara.Append(new Run(
                new RunProperties(new FontSize() { Val = "18" }),
                new Text("Sayfa "),
                new FieldChar() { FieldCharType = FieldCharValues.Begin },
                new FieldCode("PAGE"),
                new FieldChar() { FieldCharType = FieldCharValues.End }
            ));

            footer.Append(footerPara);
            footerPart.Footer = footer;

            // Section properties
            var sectionProps = new SectionProperties();
            var headerReference = new HeaderReference() { Type = HeaderFooterValues.Default, Id = mainPart.GetIdOfPart(headerPart) };
            var footerReference = new FooterReference() { Type = HeaderFooterValues.Default, Id = mainPart.GetIdOfPart(footerPart) };
            sectionProps.Append(headerReference, footerReference);

            mainPart.Document.Body.Append(sectionProps);
        }

        private void GenerateCompleteDocumentContent(Body body, Sozlesme sozlesme)
        {
            var sectionProps = body.Elements<SectionProperties>().FirstOrDefault();
            sectionProps?.Remove();

            // Title page
            AddContractTitlePage(body, sozlesme);
            AddPageBreak(body);

            // Contract summary table
            AddCompleteContractSummaryTable(body, sozlesme);
            AddPageBreak(body);

            // Table of contents
            AddCompleteTableOfContents(body);
            AddPageBreak(body);

            // All 44 contract sections
            AddAllCompleteContractSections(body, sozlesme);

            // Final signature section
            AddFinalSignatureSection(body, sozlesme);

            if (sectionProps != null)
            {
                body.Append(sectionProps);
            }
        }

        private void AddContractTitlePage(Body body, Sozlesme sozlesme)
        {
            AddCenteredParagraph(body, sozlesme.Proje?.Musteri?.Unvan?.ToUpper() ?? "İŞVEREN", "Header", true);
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, "Ve", "Normal");
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, sozlesme.Sirket?.Ad?.ToUpper() ?? "YÜKLENİCİ", "Header", true);
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, "Arasında İmzalanan", "Normal");
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, sozlesme.Proje?.ProjeAdi?.ToUpper() ?? "", "Header", true);
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, "Kapsamında", "Normal");
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, sozlesme.SozlesmeKonusu?.ToUpper() ?? "", "Header", true);
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, "SÖZLEŞMESİ", "Title", true);
            AddEmptyParagraph(body);
            AddCenteredParagraph(body, $"SÖZLEŞME NO: {sozlesme.SozlesmeNumarasi}", "Header", true);
        }

        private void AddCompleteContractSummaryTable(Body body, Sozlesme sozlesme)
        {
            var table = new Table();

            var tableProperties = new TableProperties();
            tableProperties.Append(new TableBorders(
                new TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                new BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                new LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                new RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 6 },
                new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
            ));
            tableProperties.Append(new TableWidth() { Width = "0", Type = TableWidthUnitValues.Auto });
            table.Append(tableProperties);

            AddContractSummaryRow(table, "SÖZLEŞME NO", sozlesme.SozlesmeNumarasi, true);
            AddContractSummaryRow(table, "İŞVEREN", sozlesme.Proje?.Musteri?.Unvan ?? "");
            AddContractSummaryRow(table, "YÜKLENİCİ", sozlesme.Sirket?.Ad ?? "");
            AddContractSummaryRow(table, "YÜKLENİCİ BİLGİLERİ", GetYukleniciDetayBilgileri(sozlesme));
            AddContractSummaryRow(table, "SÖZLEŞMENİN KONUSU", sozlesme.SozlesmeKonusu ?? "");
            AddContractSummaryRow(table, "SÖZLEŞMENİN CİNSİ", GetEnumDisplayName(sozlesme.EnumSozlesmeTuru));
            AddContractSummaryRow(table, "İŞVEREN TEMSİLCİSİ VE İRTİBAT TELEFONU",
                $"{sozlesme.IsverenTemsilcisi ?? ""} / {sozlesme.IsverenTemsilcisiTelefon ?? ""}");
            AddContractSummaryRow(table, "SÖZLEŞME İMZA TARİHİ", sozlesme.SozlesmeImzaTarihi.ToString("dd.MM.yyyy", _culture));

            if (sozlesme.YerTeslimTarihi.HasValue)
                AddContractSummaryRow(table, "YER TESLİM TARİHİ", sozlesme.YerTeslimTarihi.Value.ToString("dd.MM.yyyy", _culture));

            AddContractSummaryRow(table, "İŞİN SÜRESİ", $"{sozlesme.IsinSuresiGun} ({NumberToWords(sozlesme.IsinSuresiGun)}) Takvim Günüdür");
            AddContractSummaryRow(table, "İŞİN BİTİŞ TARİHİ", sozlesme.SozlesmeBitisTarihi.ToString("dd.MM.yyyy", _culture));
            AddContractSummaryRow(table, "SÖZLEŞME BEDELİ",
                $"{sozlesme.SozlesmeBedeli.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} (#{NumberToWords(sozlesme.SozlesmeBedeli)} {GetCurrencyName(sozlesme.EnumDovizTuru)}#) +KDV");
            AddContractSummaryRow(table, "HAKEDİŞ ÖDEMELERİNE ESAS ALINACAK DÖVİZ KURU", GetCurrencyName(sozlesme.EnumDovizTuru));

            AddContractSummaryRow(table, "AVANS TUTARI (%)", GetAvansDescription(sozlesme));
            AddContractSummaryRow(table, "AVANS KESİNTİSİ (%)", GetAvansKesintisiDescription(sozlesme));
            AddContractSummaryRow(table, "İHZARAT MIKTARI (%)", GetIhzaratDescription(sozlesme));
            AddContractSummaryRow(table, "AVANS TEMİNAT MEKTUBU MİKTARI VE SÜRESİ", GetAvansTeminatDescription(sozlesme));
            AddContractSummaryRow(table, "KESİN TEMİNAT MEKTUBU MİKTARI VE SÜRESİ", GetKesinTeminatDescription(sozlesme));
            AddContractSummaryRow(table, "NAKİT TEMİNAT (%)", GetNakitTeminatDescription(sozlesme));
            AddContractSummaryRow(table, "KESİN KABUL SÜRESİ", $"Geçici kabul tarihinden itibaren {sozlesme.KesinKabulSuresiGun} takvim günüdür.");
            AddContractSummaryRow(table, "DAMGA VERGİSİ", GetDamgaVergisiDescription(sozlesme));
            AddContractSummaryRow(table, "STOPAJ", GetStopajDescription(sozlesme));
            AddContractSummaryRow(table, "KDV TEVKİFATI", GetKdvTevkifatiDescription(sozlesme));

            body.Append(table);
            AddEmptyParagraph(body);
        }

        private void AddCompleteTableOfContents(Body body)
        {
            AddCenteredParagraph(body, "İÇERİK", "Header", true);
            AddEmptyParagraph(body);

            var tocItems = new[]
            {
                "1. TARAFLAR",
                "2. TANIMLAR",
                "3. SÖZLEŞME EKLERİ",
                "4. SÖZLEŞMENİN KONUSU VE KAPSAMI",
                "5. SÖZLEŞMENİN YÜRÜRLÜĞE GİRMESİ",
                "6. SÖZLEŞME BEDELİ",
                "7. YÜKLENİCİ'NİN YÜKÜMLÜLÜKLERİ",
                "8. İŞVEREN'İN YÜKÜMLÜLÜKLERİ",
                "9. YER TESLİMİ VE İŞE BAŞLAMA",
                "10. İŞ PROGRAMI VE SÜRE",
                "11. İŞVEREN TEMSİLCİSİ",
                "12. YÜKLENİCİ ORGANİZASYON VE PERSONELİ",
                "13. TEKNİK DOKÜMANLAR, TEKNİK ŞARTNAME VE UYGULAMA BİLGİLENDİRME ÇİZİMLERİ",
                "14. YÜKLENİCİ EKİPMANI",
                "15. İŞİN KONTROLÜ",
                "16. ÇEVRE, İŞÇİ SAĞLIĞI VE İŞ GÜVENLİĞİ TEDBİRLERİ",
                "17. İŞ KANUNU VE SOSYAL SİGORTA YÜKÜMLÜLÜKLERİ",
                "18. SİGORTALAR",
                "19. ÖDEMELER",
                "20. AVANS ÖDEMESİ, TEMİNAT MEKTUBU VE KESİNTİSİ",
                "21. HAKEDİŞLER VE ÖLÇÜM KRİTERLERİ",
                "22. ZAYİATLAR",
                "23. İHZARAT ÖDEMESİ",
                "24. FİYAT FARKLARI",
                "25. FİYATI BELLİ OLMAYAN İŞLER, SÖZLEŞME BEDELİ'NDE DEĞİŞİKLİK HALİ",
                "26. KESİN HAKEDİŞ VE HESAP TASFİYESİ",
                "27. YÜKLENİCİ ADINA ÖDEME",
                "28. TEMİNATLAR",
                "29. TEMİNATLARIN İADESİ",
                "30. GEÇİCİ VE KESİN KABUL",
                "31. GARANTİ SÜRESİ VE BAKIM / ONARIM SORUMLULUĞU",
                "32. İŞİN DEVRİ VE TEMLİK",
                "33. MÜCBİR SEBEPLER",
                "34. CEZALAR",
                "35. İŞLERİN GEÇİCİ OLARAK DURDURULMASI",
                "36. SÖZLEŞMENİN FESHİ VE SONUÇLARI",
                "37. VERGİ, RESİM VE HARÇLAR",
                "38. FİKRİ HAKLAR VE GİZLİLİK",
                "39. SÖZLEŞMENİN YORUMU, YÜKLENİCİ'NİN KABULÜ",
                "40. HAKLARDAN FERAGAT",
                "41. HÜKÜMLERİN AYRILIĞI",
                "42. UYUŞMAZLIKLARIN ÇÖZÜMÜ, YETKİLİ MAHKEME VE UYGULANACAK HUKUK",
                "43. BİLDİRİMLER",
                "44. SON HÜKÜM"
            };

            foreach (var item in tocItems)
            {
                AddParagraph(body, item, "Normal");
            }
        }

        private void AddAllCompleteContractSections(Body body, Sozlesme sozlesme)
        {
            // SECTION 1: TARAFLAR
            AddSectionHeader(body, "1.", "TARAFLAR");
            AddEmptyParagraph(body);

            AddSubsectionHeader(body, "1.1.", "YÜKLENİCİ'ye Ait Bilgiler");
            AddEmptyParagraph(body);

            AddTabParagraph(body, "ADI/UNVANI", sozlesme.Sirket?.Ad ?? "");
            AddTabParagraph(body, "ADRESİ", GetYukleniciDetayBilgileri(sozlesme));
            AddTabParagraph(body, "TELEFON", sozlesme.IsverenTemsilcisiTelefon ?? "");
            AddTabParagraph(body, "VERGİ D. ve NO", GetYukleniciVergiInfo(sozlesme));
            AddEmptyParagraph(body);

            AddSubsectionHeader(body, "1.2.", "İŞVEREN'e Ait Bilgiler");
            AddEmptyParagraph(body);

            AddTabParagraph(body, "ADI/UNVANI", sozlesme.Proje?.Musteri?.Unvan ?? "");
            AddTabParagraph(body, "İLETİŞİM ADRESİ", sozlesme.Proje?.Musteri?.Adres ?? "");
            AddTabParagraph(body, "TELEFON VE FAKS", sozlesme.IsverenTemsilcisiTelefon ?? "");
            AddTabParagraph(body, "VERGİ D. ve NO", GetIsverenVergiInfo(sozlesme));
            AddEmptyParagraph(body);

            // SECTION 2: TANIMLAR
            AddSectionHeader(body, "2.", "TANIMLAR");
            AddEmptyParagraph(body);

            var tanimlarText = @"İşbu SÖZLEŞME metninde, diğer anlamlarda kullanılmalarının zorunlu olduğu ifadeler hariç olmak üzere, büyük harflerle kullanılmış terimler aşağıda belirtilen kavram ve terimler karşılarında yer alan anlamları ile kullanılacaktır:";
            AddParagraph(body, tanimlarText, "Normal");
            AddEmptyParagraph(body);

            // Add all definitions
            AddTabParagraph(body, "Proje", $"{sozlesme.Proje?.ProjeAdi ?? ""}'ni ifade eder.");
            AddTabParagraph(body, "İDARE", $"{GetIdareInfo(sozlesme)}'ni ifade eder.");
            AddTabParagraph(body, "Sözleşme", "İŞVEREN ile YÜKLENİCİ arasındaki işbu Sözleşme'ye ilişkin her türlü şartname, değişiklik emri ve ilgili diğer dokümanları kapsayan ekleri ve zaman içerisinde bunlar üzerinde yapılacak değişiklikler ve / veya bunlara yapılacak ilaveler dahil olmak üzere, TARAFLAR'ca Sözleşme'ye ek olarak imzalanacak tüm dokümanları ifade eder.");
            AddTabParagraph(body, "İşyeri / İnşaat Sahası / Şantiye", $"{sozlesme.Proje?.ProjeAdi ?? ""} kayıtlı alanı ifade eder.");
            AddTabParagraph(body, "İş / İşler", "İçeriği detaylı olarak Sözleşme Madde 4'te belirtilen ve işbu Sözleşme ve Ekleri ile Teknik Dokümanlara göre YÜKLENİCİ tarafından ifa edilecek her türlü İşçilik ve / veya Malzeme temini faaliyetlerini ifade eder.");
            AddTabParagraph(body, "Teknik Dokümanlar", "YÜKLENİCİ tarafından hazırlanarak İŞVEREN/İDARE tarafından onaylanan uygulama çizimleri, imalat çizimleri, hesap, talimatname, yapım yöntemi ve benzeri dokümanları ifade eder.");
            AddTabParagraph(body, "Uygulama Çizimleri", "İşler'in ifası süresince İŞVEREN tarafından YÜKLENİCİ'ye bilgi amaçlı verilen Uygulama Projeleri'nin YÜKLENİCİ tarafından detaylandırılarak ve uygulamaya hazır olacak şekilde İşler'in uygulama detaylarının gösterildiği İŞVEREN tarafından onaylanacak İşler'in teknik resimlerini ifade eder.");
            AddTabParagraph(body, "Uygulama Projeleri", "İŞVEREN tarafından YÜKLENİCİ'ye İşler'e dair teklif alınması aşamasında verilen, YÜKLENİCİ'nin teklifini mali ve idari bakımlardan eksiksiz, tam ve doğru hazırlamasına imkan sağlayan, YÜKLENİCİ'nin ihtiyaç duyduğu tüm bilgileri içeren, Sözleşme'nin akdedilmesini takiben YÜKLENİCİ tarafından hazırlanacak Uygulama Çizimleri'ne onay verme aşamasında İŞVEREN'e rehberlik eden, ancak bununla birlikte, Sözleşme'nin imzasını takiben YÜKLENİCİ tarafından mali ve idari hak taleplerine konu edilmeyecek olan bilgilendirme mahiyetindeki teknik resimleri ifade eder.");
            AddTabParagraph(body, "İmalat Çizimleri", "İmalat / imalatçı detayları dikkate alınarak YÜKLENİCİ tarafından her bir imalat için hazırlanan çizimleri ifade eder.");
            AddTabParagraph(body, "As-Built (İş Sonu) Çizimleri", "İşler'in uygulanmış ve tamamlanmış şeklini gösteren nihai Uygulama Çizimleri'ni ifade eder.");
            AddTabParagraph(body, "Teknik Şartname / Şartnameler", "İŞVEREN tarafından YÜKLENİCİ'ye verilen, Sözleşme'ye konu İşler'in, genel, özel, teknik ve idari esas ve usullerini içeren belge veya belgeleri ifade eder. İlgili tüm yerel ve uluslararası standartlar, Proje'nin dayanağı ihalenin tabi olduğu tüm Mevzuat dahil ilgili tüm yasal Mevzuat ve İş ile ilgili fen ve sanat kurallarıdır.");
            AddTabParagraph(body, "Gün / Ay", "Gün, aksi belirtilmediği sürece takvim gününü; Ay, ise 30 (otuz) günlük süreyi / dönemi ifade eder.");
            AddTabParagraph(body, "Ekip", "İşler'in ifasına yönelik olarak, YÜKLENİCİ tarafından işbu Sözleşme ve Eklerine uygun olarak, Şantiye'de bulundurulması gerekli YÜKLENİCİ personelini ifade eder.");
            AddTabParagraph(body, "Ekipman / Ekipmanlar", "İşler'in ifasına yönelik olarak, YÜKLENİCİ tarafından işbu Sözleşme ve Eklerine uygun olarak, Şantiye'de bulundurulması gereken, İŞVEREN Malzemeleri (Tesisler) haricindeki her türlü makina, teçhizat, alet, edevatı ve aracı ifade eder.");
            AddTabParagraph(body, "Malzeme / Malzemeler", "İşbu Sözleşme ve Ekleri ile Teknik Dokümanlara göre temini YÜKLENİCİ'nin sorumluluğunda olan, İşler'in bir parçasını oluşturan ve İşler'in kapsamına giren, İşveren Malzemeleri (Tesisler) haricindeki her türlü malzeme, makina, ekipman, teçhizat, alet ve / veya araçları ifade eder.");
            AddTabParagraph(body, "İşveren Malzemesi / İşveren Malzemeleri / Tesis / Tesisler", "İşbu Sözleşme ve Ekleri ile Teknik Dokümanlara göre temini İŞVEREN'in, montajı / uygulaması ise YÜKLENİCİ'nin sorumluluğu kapsamında bulunan, İşler'in bir parçasını oluşturan ve İşler'in bünyesine giren her türlü malzeme, makina, ekipman, teçhizat, alet ve / veya araçları ifade eder.");
            AddTabParagraph(body, "İşçilik", "YÜKLENİCİ tarafından, işbu Sözleşme ve Eklerine uygun olarak, gerek ve yeter miktarda Ekip ve Ekipman ile Malzeme ve Tesis'in, İŞVEREN'e tam olarak çalışır / işler durumda teslim edilmek üzere montajının yapılmasını ifade eder.");
            AddTabParagraph(body, "Esaslı Değişiklik", "İŞVEREN talimatları ve / veya Teknik Dokümanlarada ve / veya Teknik Şartname'lerde yalnızca İŞVEREN tarafından yapılacak revizyonlar sonucu, Malzemeler ve / veya Tesisler'in, Teknik Dokümanlar ve / veya Teknik Şartnamelerin önceki versiyonlarında tariflenmiş teknik özelliklerinde, maliyet değişikliğine yol açabilecek değişikliği ifade eder.");
            AddTabParagraph(body, "Teminat Mektupları", "YÜKLENİCİ tarafından, işbu Sözleşme kapsamında temin edilecek, Avans Teminat Mektubu Örnek Metni ve Kesin Teminat Mektubu Örnek Metni ve Metni ile ilgili diğer maddelerde belirtilen hüküm ve içeriklerine uygun olarak İŞVEREN'e sunulacak teminat mektuplarını ifade eder.");
            AddTabParagraph(body, "Ana İş Programı", "İŞVEREN tarafından hazırlanan, İş'in başlangıç ve bitiş tarihleri ile mihenk taşlarının verildiği ve YÜKLENİCİ'nin hazırlayacağı Detaylı İş Programı'na temel teşkil eden İş Programı'nı ifade eder.");
            AddTabParagraph(body, "Alt Yüklenici / Alt Yükleniciler", "Herhangi bir tasarımın hazırlanması veya Malzemeler'in herhangi bir parçasının tedarik edilmesi de dahil olmak üzere İşler'in herhangi bir kısmının yürütülmesinin, bu Sözleşme'ye uygun olarak YÜKLENİCİ tarafından doğrudan veya dolaylı bir şekilde taşeron olarak verildiği kişileri ifade eder; bu tanıma Alt Yükleniciler'in yasal temsilcileri, halefleri veya izin verilen temlik alanları da dahildir.");
            AddTabParagraph(body, "Detaylı İş Programı", "Ana İş Programı esas alınmak suretiyle, YÜKLENİCİ tarafından hazırlanarak İŞVEREN'in onayına tabi olan, İş kapsamındaki Malzeme temin programını, İşyeri'ndeki uygulama programını, Ekip / Ekipman tedarik ve sevk programını, test ve devreye alma programını, Ana İş Programı dahilinde belirtilen mihenk taşlarını, mobilizasyon kurulumunu, her türlü İşçilik uygulamasını ve varsa, tasarım ve mühendislik programlarını içeren detaylı iş programını ifade eder.");
            AddTabParagraph(body, "Geçici Kabul", "İşler'in, Geçici Kabul tutanağı ile İŞVEREN ve / veya İDARE'ye teslim edilmesini ve Garanti Süresi'nin başlangıcını ifade eder.");
            AddTabParagraph(body, "Kesin Kabul", "İşler'in, Kesin Kabul tutanağı ile İŞVEREN ve / veya İDARE'ye teslim edilmesini ifade eder.");
            AddTabParagraph(body, "Kusur Giderme", "Geçici ve / veya Kesin Kabul işlemlerinin yapılmasına engel teşkil etmemekle birlikte, Sözleşme şartlarına göre yapılmış imalatlarda görülen kusur, hata ve eksikliklerin, YÜKLENİCİ tarafından düzeltilmesi ve imalatların işbu Sözleşme e Ekleri ile tüm Teknik Dokümanlara, Teknik Şartname'ye uygun, çalışır ve işler duruma getirilmesini ve bu durumun İŞVEREN tarafından kabul ve onayını ifade eder.");
            AddTabParagraph(body, "Yürürlükteki Mevzuat/Mevzuat", "Bu Sözleşme çerçevesinde ya da bu Sözleşme ile ilgili olarak yapılması öngörülen İş'lere ilişkin yürürlükteki tüm yasa, yönetmelik, tüzük, her türlü Mevzuat, idari/düzenleyici kurum kararları ve/veya düzenlemeyi, bunlarda zaman zaman yapılabilecek değişiklikleri ve yeni çıkarılacak Mevzuatları da ifade eder.");
            AddTabParagraph(body, "Sözleşme Süresi", "İşbu Sözleşme'nin içerdiği hükümler uyarınca daha önce feshedilmediği takdirde Kesin Kabul işlemelerinin tamamlanması kadar geçen süreyi ifade eder.");
            AddEmptyParagraph(body);

            // SECTION 3: SÖZLEŞME EKLERİ
            AddSectionHeader(body, "3.", "SÖZLEŞME EKLERİ");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "3.1.", "İşbu Sözleşme, aşağıdaki Eklerle bir bütündür ve bu Ekler Sözleşme'nin ayrılmaz bir parçası olarak Sözleşme'ye dahil edilmiştir:");
            AddEmptyParagraph(body);

            var ekler = new[]
            {
                "i) Ek – 01: Sorumluluk Matrisi ve İdari Şartname",
                "ii) Ek – 02: Teknik Şartname",
                "iii) Ek – 03: Uygulama Projeleri",
                "iv) Ek – 04: İş'in Keşfi ve Fiyat Tablosu",
                "v) Ek – 05: Ana İş Programı"
            };

            foreach (var ek in ekler)
            {
                AddParagraph(body, ek, "Normal");
            }
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "3.2.", "TADİLLER");
            AddParagraph(body, "Sözleşme'nin yürürlüğe girmesini müteakip, Yürürlükteki Mevzuat uyarınca İDARE veya İŞVEREN tarafından görülecek lüzum üzerine Sözleşme'nin esaslı unsurlarında veya yürütülmesini etkileyen diğer hükümlerde değişiklik yapılmasına ihtiyaç olması halinde, Yürürlükteki Mevzuata uygun olmak kaydıyla, bu durumlar, Sözleşme'yi tadil edecek veya Sözleşme'nin uygulanmasına ilişkin ilave, ayrıntılı kurallar getirecek sözleşme / protokol / zeyilnamelerle düzenlenecektir. Bu doğrultuda, Sözleşme'de yapılacak tüm tadiller ve / veya imzalanacak yeni sözleşme / protokol / zeyilnamelerin ilgili hükümleri, YÜKLENİCİ tarafından zamanında ve eksiksiz yerine getirilecektir.", "Normal");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "3.3.", "SÖZLEŞME EKLERİ ARASINDAKİ ÇELİŞKİLER VE EKLERİN ÖNCELİĞİ");
            AddParagraph(body, "YÜKLENİCİ, Sözleşme'de tespit edeceği herhangi bir çelişki, hata, belirsizlik veya tutarsızlığı, süratle ve yazılı olarak İŞVEREN'e bildirecek ve bundan etkilenebilecek herhangi bir işe devam etmeden önce, İŞVEREN'den yazılı olarak açıklama ve onay isteyecektir. Aksi İŞVEREN tarafından yazılı olarak bildirilmedikçe, Sözleşme ve Ekleri arasında herhangi bir çelişki ortaya çıkması halinde aşağıda verilen öncelik sırası geçerli olacaktır:", "Normal");

            var oncelikListesi = new[]
            {
                "- Sözleşme Hükümleri",
                "- Ek – 05: Ana İş Programı",
                "- Ek – 01: Sorumluluk Matrisi ve İdari Şartname",
                "- Ek – 02: Teknik Şartname",
                "- Ek – 03: Uygulama Projesi",
                "- Ek – 04: İş'in Keşfi ve Fiyat Tablosu"
            };

            foreach (var oncelik in oncelikListesi)
            {
                AddParagraph(body, oncelik, "Normal");
            }
            AddEmptyParagraph(body);

            // SECTION 4: SÖZLEŞMENİN KONUSU VE KAPSAMI
            AddSectionHeader(body, "4.", "SÖZLEŞMENİN KONUSU VE KAPSAMI");
            AddEmptyParagraph(body);

            var konuText = $"İşbu Sözleşme'nin konusu, {sozlesme.Proje?.ProjeAdi ?? ""} kapsamında {sozlesme.SozlesmeKonusu ?? ""} İşleri'nin, Sözleşme'ye, Eklerine, İŞVEREN talimatlarına ve Proje ile bağlantılı her türlü şartname, talimatname, genelge vs. dahil bilcümle mevzuata uygun olarak eksiksiz, kusursuz ve zamanında ifa edilmesidir.";
            AddParagraph(body, konuText, "Normal");
            AddEmptyParagraph(body);

            // SECTION 5: SÖZLEŞMENİN YÜRÜRLÜĞE GİRMESİ
            AddSectionHeader(body, "5.", "SÖZLEŞMENİN YÜRÜRLÜĞE GİRMESİ");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "5.1.", "İşbu Sözleşme, aşağıdaki koşulların tümünün gerçekleştiği tarihte yürürlüğe girecektir:");
            AddParagraph(body, "- Sözleşme'nin TARAFLAR'ın yetkili temsilcileri tarafından imzalanması,", "Normal");
            AddEmptyParagraph(body);

            // SECTION 6: SÖZLEŞME BEDELİ
            AddSectionHeader(body, "6.", "SÖZLEŞME BEDELİ");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "6.1.", $"İşbu Sözleşme'nin türü {GetEnumDisplayName(sozlesme.EnumSozlesmeTuru).ToLower()} sözleşme olup; Sözleşme Bedeli KDV Hariç {sozlesme.SozlesmeBedeli.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} (#{NumberToWords(sozlesme.SozlesmeBedeli)} {GetCurrencyName(sozlesme.EnumDovizTuru)}#)'dır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "6.2.", "Madde 7.2'de belirtilen tasarım ve mühendislik hizmetleri de dahil olmak üzere, İşler'e ilişkin her türlü Malzeme, Malzeme firesi, sarf, Ekip, Ekipman, iş güvenliği ile ilgili malzeme vs. giderler, Malzemeler'in İşyeri'ne nakli, depolanması, Şantiye içi yatay, düşey taşımaları, Tesisler'in Şantiye'ye ulaştıklarında indirilmesi / boşaltılması, depolanması, her türlü mobilizasyon, satın alma, işçilik, İşler'le ilgili YÜKLENİCİ'nin sorumluluğu kapsamında olan testler, İş ve Sosyal Güvenlik Mevzuatından doğan bilcümle yükümlülükler, tazminat, vergi, harç, resim, sigorta, ceza, kur farkı ve bunlarla sınırlı olmamak üzere, Sözleşme konusu İş'in tam, eksiksiz, zamanında ve Garanti Süresi ile ilgili koşulları da içerecek şekilde tamamlanması için gerekli her türlü edimler, YÜKLENİCİ'nin genel giderleri ve kârı da dahil olmak üzere Sözleşme Bedeli'ne dahildir. Sözleşme Bedeli, Sözleşme'de açıkça belirtilen ve TARAFLAR'ın karşılıklı mutabakatıyla kararlaştırılan istisnai haller hariç olmak üzere, hiçbir şekil ve nedenle arttırılamaz; YÜKLENİCİ tarafından hangi nam, saik ve gerekçe altında olursa olsun, herhangi bir ek meblağ, maliyet ya da bedel talep edilemez.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "6.3.", "Sözleşme'nin uygulanması sırasında ortaya çıkan ilave işler ve / veya değişiklikler neticesinde İş miktarları ve / veya nitelikleri %30 (yüzde otuz) oranında değişebilir. Gerek bu nedenler, gerek duyulacak ihtiyaç ve gerekse de halin icabına göre, Sözleşme'nin imzalanmasından sonra yapılmasına İŞVEREN tarafından karar verilen ilave İşler veya İŞVEREN tarafından kapsam azalması kararı verilerek yapımı iptal edilen işler nedeniyle, Sözleşme Bedeli'nin toplamında bir artma veya azalma olması halinde YÜKLENİCİ, artan veya azalan İşler'i, yine Sözleşme hükümlerine uygun olarak veya Madde 25'e istinaden yapmakla yükümlüdür. İşler'in kapsam azalması nedeni ile YÜKLENİCİ'ye herhangi bir telafi bedeli (gerçekleşen ziyan ve beklenen kar kaybı vb.) ödenmeyecektir.");
            AddEmptyParagraph(body);

            // SECTION 7: YÜKLENİCİ'NİN YÜKÜMLÜLÜKLERİ
            AddSectionHeader(body, "7.", "YÜKLENİCİ'NİN YÜKÜMLÜLÜKLERİ");
            AddEmptyParagraph(body);

            // Add all 30 contractor obligations
            AddNumberedParagraph(body, "7.1.", "YÜKLENİCİ, Sözleşme ve Ekleri'nde kendisine atfedilen tüm yükümlülüklerin yanında, işbu Madde 7 kapsamında aşağıda belirtilen ve Sözleşme'de ve / veya Ekleri'nde açıkça belirtilmemiş olsa bile, İş'in doğası, ulusal / uluslararası standart ve normlar ve ilgili bilcümle Mevzuat gereği kendi uhdesinde olan diğer tüm yükümlülük ve taahhütler ile kanuna, adaba, ahlaka aykırı olmadıkları sürece İŞVEREN'ce verilecek her türlü talimatın yerine getirilmesinden de sorumludur.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.2.", "YÜKLENİCİ, İŞVEREN tarafından verilmiş olan mimari, statik ve mekanik Teknik Şartnameleri dikkate alarak, başta İmalat Çizimleri (imalat öncesi imalat projeleri (shop drawing)) olmak üzere Sözleşme'nin diğer Eklerinde tanımlanmış bilcümle teknik dokümanı hazırlayacak ve onay için İŞVEREN'e sunacaktır. YÜKLENİCİ tarafından hazırlanan ve İŞVEREN onayına sunulan teknik dokümanların İŞVEREN tarafından incelenme süresi 10 (on) iş günüdür. İŞVEREN bu süre içerisinde kendisine iletilen dokümanları inceler ve onaylar veyahut varsa yorumlarını / düzeltme taleplerini YÜKLENİCİ'ye iletir. YÜKLENİCİ, gerekli düzeltmeleri 5 (beş) iş günü içerisinde yapmak ve İŞVEREN'e nihai onayı için iletmekle yükümlüdür. İŞVEREN'ce talep edilen tüm değişiklik / düzeltmeler YÜKLENİCİ tarafından eksiksiz tamamlanmış ise İŞVEREN düzeltilmiş dokümanları 10 (on) iş günü içerisinde onaylar. Aksi halde işbu Madde'de detaylıca tariflenmiş dokümanın sunum ve onay döngüsü, gerçekleşebilecek gecikmelerle ilgili tüm sorumluluk YÜKLENİCİ'de olmak üzere, yinelenir. TARAFLAR, bu dokümanların sunum ve onaylanması işlemlerini azami 25 (yirmibeş) gün içerisinde tamamlamak amacıyla her türlü çabayı göstermek konusunda mutabık kalmışlardır. İşler kapsamında imalat sonrası As-Built projeler YÜKLENİCİ tarafından hazırlanarak İŞVEREN onayına sunulacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.3.", "YÜKLENİCİ, Sözleşme'yi detaylı bir şekilde incelemiş, anlamış, İşyeri ve çevresinde gerekli araştırmaları yapmış, ulaşım, yerleşim, fiziksel gerçekleri, zemin yapısını, iklim koşullarını, daha önce Proje kapsamında İŞVEREN ve/veya başka yükleniciler tarafından yapımı gerçekleştirilen ve/veya kendisine devredilen işleri tetkik etmiş, kendisine devredilen işlerle ilgili de tüm sorumluluğun kendisine ait olduğunu ve İŞVEREN istekleri ile ilgili teknik esasları kabullenmiş olduğunu kabul ve beyan ederek, uygulama sorumluluğu ve tüm riski kendisine ait olmak üzere işbu Sözleşme'yi imzalamıştır. YÜKLENİCİ, İş'in yapımı sırasında – TARAFLAR yazılı olarak aksine bir anlaşma yapmadıkları sürece - Sözleşme Dokümanlarındaki İŞVEREN isteklerinin esaslarına bağlı kalacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.4.", "YÜKLENİCİ, İşler'in ifası sırasında, İşyeri'nde, İŞVEREN'in ve / veya İDARE'nin taraf olduğu başkaca sözleşmeler kapsamında faaliyet gösterebilecek diğer yükleniciler ile iyi ilişkiler kuracak, kendi sorumluluğundaki İşler'in, Sözleşme ve Ekleri'nde belirtilen süreler içerisinde ve kalitede yapılması için diğer yüklenicilerle koordinasyon içerisinde olacak / çalışacak ve diğer yüklenicilerle muhtemel anlaşmazlıkların çözümünde İŞVEREN'in talimatlarına aynen uyacaktır. YÜKLENİCİ, İŞVEREN'in ve / veya İDARE'nin diğer yüklenicileri ile yaşayabileceği anlaşmazlıklar ve / veya İŞVEREN'in bunların çözümüne yönelik talimatları ve / veya sonuçları ile ilgili olarak İŞVEREN, İDARE'den hangi nam, saik ve gerekçe ile olursa olsun hiçbir talepte bulunmayacağını şimdiden kabul, beyan ve taahhüt eder.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.5.", "YÜKLENİCİ, tarafından teslim edilen Teknik Şartnamelere uygun olacak şekilde Uygulama Projeleri'ni derhal hazırlayacak olup, hata ve yanlışlıkları en geç 5 (beş) gün içerisinde giderecektir. Bu hata ve yanlışlıkları gidermediği takdirde ilerideki safhalarda (imalat, tedarik, uygulama, işçilik vb.) meydana gelebilecek her türlü gecikme, sorun ve aksaklıklardan kendisi sorumlu olacak ve gerekli düzeltme ve değiştirmeleri bedelsiz olarak ivedilikle yapacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.6.", "İşbu İş Süresi boyunca Malzemeler, İşveren Malzemeleri ve Tesisler'in muhafazası, emniyeti ve bunlarda meydana gelebilecek hasar, zarar, ziyan vb. tazmininden münhasıran YÜKLENİCİ sorumlu olup, olası bir hasar, zarar, ziyan vb. durumunda anılan İşveren Malzemeleri / Tesisler veya Malzemeler, masrafları YÜKLENİCİ tarafından karşılanmak üzere düzeltilecek, tamir edilecek veya yenisi ile değiştirilecektir. Tamirat veya değişim süresi, Madde 10 kapsamında tayin ve tespit edilecek İş'in tamamlanma süresini hiçbir surette uzatmayacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.7.", "YÜKLENİCİ, kendisi ve / veya –olması halinde- Alt Yüklenicisi / yüklenicileri tarafından İş'in ifasına yönelik olarak görevlendirilmiş / istihdam edilmiş tüm personel, işçi ve yardımcı kişilerin, İDARE, İŞVEREN veya bunların diğer tedarikçileri, yüklenicileri, alt işverenleri, alt yüklenicileri veya bunların personelleri / işçileri veya üçüncü kişi ya da kuruluşlara ve bunlara ait işlere, tesislere, malzemelere, araçlara, ekipmana, vb. verdiği ayni, şahsi, bedeni / cismani vb. maddi veya manevi tüm zarar ve ziyan ve bunların tazmininden münhasıran sorumlu olacaktır. İŞVEREN, bu kapsamda uğradığı zarar, ziyan, hasar ve kendisine rücu edilmesi nedeniyle ödemek zorunda kalacağı tüm tazmini meblağları, varsa YÜKLENİCİ'nin bakiye alacağı veya varsa nakit teminatından mahsuben her zaman tahsil edebilir; yoksa ayrıca YÜKLENİCİ'den talep ve dava hakkı her zaman saklı kalacaktır. YÜKLENİCİ'nin eksik veya kusurlu İş'in düzeltilmesi sırasında diğer yüklenicilerin işlerine / imalatlarına zarar vermesi halinde, diğer altyüklenicilerin işçilik, malzeme, vs. zarar veya kayıplarının maliyetleri tutanakla belirlenip YÜKLENİCİ'ye rücu edilecektir.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.8.", "YÜKLENİCİ'nin, Madde 7.6, ve 7.7'de belirtilen yükümlülüklerinin ihlali neticesinde meydana gelecek zarar ve ziyanı usulünce tazmin etmemesi, tazminde gecikmesi ve / veya bu hususta acze düşmesi durumunda İŞVEREN, uygun gördüğü her türlü tedbiri alma ve uygulama hak ve yetkisine sahip olacaktır. YÜKLENİCİ, İŞVEREN'in bu madde kapsamındaki yetkisini kullanmasına ve bu hususta İŞVEREN'in alacağı tedbirler ve yapacağı uygulamalar ve bunların sonuçlarına hiçbir şekilde itiraz etmeyeceğini ve böylesi bir durumda İŞVEREN'den, hangi nam, saik ve gerekçe ile olursa olsun hiçbir talepte bulunmayacağını şimdiden kabul, beyan və taahhüt eder.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.9.", "İŞVEREN, İşler'in ifası sırasında göreceği lüzum üzerine, Teknik Dokümanlar'da, Teknik Şartnamelerde ve Uygulama Projelerinde değişiklik yapmaya, fazla veya eksik miktarda imalat yaptırmaya, bir kısım imalatın yapılmasından tamamen vazgeçmeye veya yeni imalat yaptırmaya veya her cins imalatı dilediği miktarda arttırıp eksiltmeye yetkilidir. YÜKLENİCİ, Madde 6.5 hükümleri saklı kalmak kaydıyla; bu yöndeki artış veya azalışları sebep göstererek, kardan mahrumiyet, zarar, ziyan vb. adı altında, tazminat da dahil olmak üzere herhangi bir talep ve itirazda bulunmayacağını şimdiden kabul, beyan ve taahhüt eder. YÜKLENİCİ; bu madde bağlamında artan veya azalan İşler'i, İşler'in tamamen ikmali ile alakası olmaksızın, Sözleşme'de yer alan hükümler çerçevesinde, varsa ilgili Sözleşme Ekinde belirtilen fiyat, oran ve şartlara göre yapar. YÜKLENİCİ tarafından, İŞVEREN'in önceden yazılı onayı alınmaksızın yapılacak artırım ve / veya eksiltmeler YÜKLENİCİ'nin sorumluluğunda olup, YÜKLENİCİ bunlarla ilgili ayrıca hiç bir hak ve / veya alacak talebinde bulunmayacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.10.", "YÜKLENİCİ, İşler'in Geçici Kabulü'nün tamamlanmasını müteakip, veya Sözleşme'nin herhangi bir nedenle feshedilmesi halinde, İşyeri'nde ve çevresinde kendine ait Ekipman, Malzeme, baraka, depo gibi geçici tesis ve teçhizatını, inşaat kalıntıları, artık malzeme, çöp, moloz vb. her türlü atığını tüm mali yükümlülüğü kendisinde olmak üzere, Yürürlükteki Mevzuata uygun bir şekilde toplayıp, İşyeri'nden uzaklaştırmak suretiyle çalışma bölgesini temizleyecek ve İŞVEREN ile beraber yapacağı Çevre-Boyut Etki Değerlendirmesi'ne uygun bir bertaraf yöntemi izleyecektir. YÜKLENİCİ, bu işlerle ilgili gerekli belge ve faturaları İŞVEREN'e ibraz edecek ve tüm İşyeri'ni İŞVEREN tarafından kendisine teslim edildiği şekliyle geri teslim edecektir. Aynı sorumluluk, İş'in devamı müddetince de geçerli olacak; YÜKLENİCİ, çalışma bölgelerini temiz tutacak, inşaat artığı ve çöplerini, düzenli olarak İnşaat Sahası'ndan uzaklaştıracaktır. YÜKLENİCİ, işbu madde kapsamındaki sorumluluklarını kendisine ihtaren bildirilecek sürede yerine getirmediği takdirde İŞVEREN, bu yükümlülükleri YÜKLENİCİ'nin nam ve hesabına kendisi yapacak veya üçüncü şahıslara yaptıracak ve İŞVEREN, bu kapsamda ödemek zorunda kalacağı tüm meblağları, varsa YÜKLENİCİ'nin bakiye alacağı veya varsa nakit teminatından mahsuben her zaman tahsil edebilecektir. İŞVEREN'in ayrıca YÜKLENİCİ'den talep ve dava hakkı her zaman saklı kalacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.11.", "İşyeri çalışma saatleri İŞVEREN tarafından belirlenecek olup, İş'in ilerleme durumuna göre YÜKLENİCİ, İŞVEREN'in önceden yazılı iznini almak, ilgili tüm yasal gereklilikler ile her türlü İş Sağlığı ve Güvenliği tedbirini almış olmak şartıyla, gerekirse fazla mesai ve / veya vardiyalı çalışma yapmak suretiyle de İş'i belirlenen zamanda bitirmekle yükümlüdür.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.12.", "YÜKLENİCİ, İşveren Malzemeler / Tesisler'in İşyeri'ne ulaştıkları zamanda ve / veya sonrasında, makul bir inceleme sonucu hasarlı ve / veya kusurlu olduklarını ve / veya Sözleşme ve/ veya Ekleri ile İŞVEREN talep ve talimatlarına uygun olmadıklarını tespit etmesi halinde; bu durumu en geç 2 (iki) gün içerisinde İŞVEREN'e bildirecek ve sözü edilen İşveren Malzemeleri / Tesisler'in kullanımını engelleyecektir. YÜKLENİCİ'nin böyle bir bildirimi yapmaması veya bu Madde'de belirtilen süre içinde yapmaması durumunda hasarlı ve / veya kusurlu ve / veya Sözleşme ve Ekleri ile İŞVEREN talep ve talimatlarına uygun olmadıkları İşler'in daha sonraki safhalarında anlaşılan / tespit edilen Tesisler ile ilgili her türlü süresel ve mali külfet münferiden YÜKLENİCİ'nin sorumluluğunda olacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.13.", "Malzemeler, YÜKLENİCİ tarafından, Sözleşme kapsamında, 3. şahıslardan kiralama/leasing yapılmadan temin edilecek olup, YÜKLENİCİ, Malzemeler'in mülkiyetinin, bunlara ilişkin hakedişlerin / ödemelerin İŞVEREN'ce yapılmış olup olmadığına bakılmaksızın, İşyeri'ne ulaştıkları andan itibaren İŞVEREN'e ait olacağını bila kaydı şart ve gayri kabili rücu kabul, beyan ve taahhüt eder. Ancak söz konusu Malzemeler'e ilişkin tüm mali yükümlülük ile üçüncü şahıslar tarafından yöneltilecek her türlü talepten münhasıran YÜKLENİCİ sorumlu olmaya devam edecektir. Şantiye'ye ulaşan İşveren Malzemeleri / Tesisler depolar arası nakil irsaliyesi ile montaj için YÜKLENİCİ'ye teslim edildiğinde bunlarla ilgili zilyetlik YÜKLENİCİ'ye geçmiş olacak ve Geçici Kabul'e kadar YÜKLENİCİ üzerinde kalacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.14.", "YÜKLENİCİ, İşveren Malzemeler / Tesisler'in İşyeri'ne ulaştıkları zamanda ve / veya sonrasında, makul bir inceleme sonucu hasarlı ve / veya kusurlu olduklarını ve / veya Sözleşme ve Ekleri ile İŞVEREN talep ve talimatlarına uygun olmadıklarını tespit etmesi halinde; bu durumu en geç 2 (iki) gün içerisinde İŞVEREN'e bildirecek ve sözü edilen İşveren Malzemeleri / Tesisler'in kullanımını engelleyecektir. YÜKLENİCİ'nin böyle bir bildirimi yapmaması veya bu Madde'de belirtilen süre içinde yapmaması durumunda hasarlı ve / veya kusurlu ve / veya Sözleşme ve Ekleri ile İŞVEREN talep ve talimatlarına uygun olmadıkları İşler'in daha sonraki safhalarında anlaşılan / tespit edilen Tesisler ile ilgili her türlü süresel ve mali külfet münferiden YÜKLENİCİ'nin sorumluluğunda olacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.15.", "YÜKLENİCİ, kendisinde bulunan veya kendisinin kullanımına açık olan tüm bilgi, belge, kayıt ve benzeri unsurları, Sözleşme ile ilgili her türlü amaç için kullanılmak üzere, talep halinde İŞVEREN Temsilcisi'ne sunmakla mükelleftir. YÜKLENİCİ bu amaç doğrultusunda, varsa Alt Yüklenicilerine ait bilgi, belge ve benzeri unsurların da ulaşılabilir olması için her türlü gayreti gösterecektir. Bu sonucu elde etmek için YÜKLENİCİ, Alt Yüklenicileri ile yapacağı sözleşmelerde de buna ilişkin düzenlemelere yer verilmesini sağlayacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.16.", "YÜKLENİCİ, çalışmalarında lüzumsuz gürültü ve etrafı rahatsız etmekten doğacak her türlü sorumluluktan ve bununla ilgili her türlü hasar, tazminat, istek, dava, ceza ve masraflardan İŞVEREN'i masun tutacak ve bunları peşinen kabul etmiş sayılacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.17.", "YÜKLENİCİ, İŞVEREN'in talimatları doğrultusunda koordinasyon toplantılarına katılmak ve faaliyetlerini İŞVEREN'ce uygun görülen formatta raporlamakla sorumludur.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.18.", "İşyeri'ne girmesi gereken YÜKLENİCİ'ye ait, YÜKLENİCİ tarafından kullanılan ya da YÜKLENİCİ adına çalışacak olan Ekipman, binek araçlar, malzeme vb. için İŞVEREN'den izin alınacak olup, izin alınmamış olanlar İşyeri'ne giremeyecektir. Bunların sadece İŞVEREN tarafından kendilerine gösterilen yerde park etmeleri ve / veya kullanılmaları YÜKLENİCİ tarafından temin edilecektir.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.19.", "6331 Sayılı İş Sağlığı ve Güvenliği Kanunu'nu ilgili hükümleri ve Tehlikeli ve Çok Tehlikeli Sınıfta Yer Alan İşlerde Çalıştırılacakların Mesleki Eğitimlerine Dair Yönetmelik'te belirtildiği üzere mesleki eğitim alma zorunluluğu bulunan tehlikeli ve çok tehlikeli sınıfta yer alan işlerde, yapacağı işle ilgili mesleki eğitim aldığını belgeleyemeyenler çalıştırılamaz. Mevzuat değişikliği sonucu yeni mesleki eğitimlerin yürürlüğe girmesi ve sözü geçen Mevzuat değişikliğinin YÜKLENİCİ'nin yaptığı işlerle ilgili olması halinde YÜKLENİCİ, söz konusu güncelleme sonrası ilave eğitimleri çalışanlarına aldırmak ve bunu belgelendirmekle yükümlüdür.\nYÜKLENİCİ, işbu Sözleşme kapsamına giren İşler ile ilgili, yetkili özel kuruşlar ve resmi kuruluşlar tarafından kendisine yapılan ihbar, şikayet, inceleme, ceza, denetleme, vb. her türlü bildirim ile ilgili İŞVEREN'e ivedi olarak bilgi vermekle yükümlüdür. Ancak İŞVEREN'e yapılacak bilgilendirme, hiçbir surette YÜKLENİCİ'nin sorumluluklarının yerine getirilmemesi için neden oluşturmayacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.20.", "YÜKLENİCİ, münhasır takdirine bağlı olmak üzere İŞVEREN'in anlaşmış olduğu İşyeri Hekimliği Yüklenicisi ile işyeri hekimliği hizmetlerinin temini için bir sözleşme imzalayabilir. Bu durumda, YÜKLENİCİ, İŞVEREN'in iş yeri hekimi ile anlaştığı koşullarda anlaşma yapacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.21.", "Bu madde kullanılmamıştır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.22.", "Garanti Süresi'ne ilişkin olanlar da dahil olmak üzere YÜKLENİCİ, işbu Sözleşme'deki yükümlülüklerini tam ve gereği gibi ifa etmemesi / Sözleşme'ye aykırılık vb. her türlü temerrüdü nedeniyle İŞVEREN'in doğrudan ve / veya dolaylı olarak maruz kalabileceği (hukuki danışmanlık ücretleri ve masrafları da dahil olmak üzere) her türlü ceza, zarar, kayıp ve masraf ile ilgili olarak İŞVEREN'i tazmin etmekle yükümlü olacaktır. Şüpheye mahal vermemek adına; YÜKLENİCİ, İŞVEREN'in maruz kaldığı her türlü ceza, zarar, kayıp ve masrafa ait bedelleri, İŞVEREN'in yazılı bildirimi üzerine ve söz konusu bildirimde belirtilen süre içerisinde, nakten ve defaten İŞVEREN'e ödeyecektir. YÜKLENİCİ'nin söz konusu zarar(lar)ın bedelini, bildirimde belirtilen süre içerisinde ödememesi durumunda İŞVEREN, bu bedelleri, varsa YÜKLENİCİ'nin bakiye alacağı her zaman tahsil edebilir; yoksa ayrıca YÜKLENİCİ'den talep ve dava hakkı her zaman saklı kalacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.23.", "YÜKLENİCİ, Sözleşme'nin imzalanmasının hemen akabinde, Yüklenici / Alt Yüklenici Personeline Ait Belgelere İlişkin Bildirim, Kabul ve Onay Listesi'nde belirtilen işlemleri yapmak ve gerekli belgeleri temin etmekle yükümlüdür.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.24.", "İş'in yapımı için alınması gerekli ruhsat, izin, onay vb. ile ilgili olarak İŞVEREN ve YÜKLENİCİ arasındaki sorumluluk dağılımı Ek – 01 Sorumluluk Matrisi ve İdari Şartname'de belirtilmiştir. Ek – 01 Sorumluluk Matrisi ve İdari Şartname'de belirtilmemiş olan izinlerin alınması gerektiği takdirde iznin konusunu oluşturan faaliyetler ile ilgili esasen sorumlu olan taraf söz konusu izni almakla yükümlü olacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.25.", "YÜKLENİCİ, İnşaat Sahası'nda var olan veya sonradan keşfedilen tüm fosiller, tarihi eserler ile kültürel, tarihi veya parasal değere sahip diğer objeler ve insan kalıntıları dahil unsurların, çalışmalar süresi boyunca keşfine bağlı olarak, İŞVEREN'i derhal bilgilendirmek, kalıntıya zarar vermemek için gereken tüm önlemleri almak, obje için tehlikeli olacak, çıkarılmasını engelleyecek veya geciktirecek çalışmaları durdurmak ve kalıntıyı bulunduğu haldeki şartlarda korumak için gerekli tüm önlemleri almakla yükümlüdür.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.26.", "YÜKLENİCİ kişisel verilerin, Kişisel Verilerin Korunması Kanunu ve ilgili diğer Mevzuat kapsamında yetkisiz ve ilgili Mevzuata aykırı kullanımına veya paylaşılmasına/işlenmesine/depolanmasına/hasar görmesine vb. karşı gerekli her türlü önlemi alacak, kişisel verileri, sadece bu Sözleşme kapsamındaki yükümlülüklerini yerine getirmek amacıyla ve sadece Yürürlükteki Mevzuat'a uygun olarak tutmayı, kullanmayı, depolamayı ve açıklamayı, kişisel verilerin korunmasına ilişkin 6698 sayılı Kişisel Verilerin Korunması Kanunu'nda ve ilgili diğer Mevzuatta belirtilen düzenlemelere uygun olarak ve yine Sözleşme Süresi'nce kullanacağını kabul ve taahhüt etmektedir.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.27.", "YÜKLENİCİ, işbu Sözleşme kapsamındaki Gizlilik ve Kişisel Verilerin Korunması Hükümleri'ne aykırı davranışları dolayısıyla, İŞVEREN'in/İDARE'nin uğrayacağı maddi ve manevi tüm zararlar ile 3. kişiler tarafından yöneltilecek maddi ve manevi tüm tazminat talep tutarlarının İŞVEREN tarafından yapılacak ilk talepte nakden ve defaten ödemeyi gayr-i kabili rücu biçimde kabul ve taahhüt eder.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.28.", "YÜKLENİCİ, Sözleşme'nin imzalanmasını müteakip 10 (on) Gün içerisinde Sözleşme kapsamında tedarik edeceği Malzemeler'in şekli ve içeriği İŞVEREN'ce belirlenecek bir listesini (\"Malzemeler'in Listesi\") İŞVEREN'e sunacaktır.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.29.", "İŞVEREN'in Malzemeler'in Listesi'nden seçeceği ve YÜKLENİCİ'ye yazılı tebligat ile bildireceği Malzemeler'in tedariği ile ilgili olarak aşağıdaki belgeler, YÜKLENİCİ tarafından İŞVEREN'e teslim edilecektir:\n• Üzerinde bedeller olmayan ve Yüklenici ile alt yüklenici tarafından imzalanmış ve mühürlenmiş tedariğe ilişkin alt yüklenici sözleşmesi ya da sipariş emri,\n• Sipariş edilen Malzemeler'in imalat yerinden nakledilmek üzere hazır olduklarına ilişkin alt yüklenicinin yazılı onayı,\n• Sipariş edilen Malzemeler'in Şantiye'de teslim alınmış olduğunu ispat eden irsaliyeler / konşimentolar.");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "7.30.", "YÜKLENİCİ'nin işbu Sözleşme kapsamındaki yükümlülüklerini tam ve gereği gibi yerine getirmemesi halinde İŞVEREN, bahse konu yükümlülükleri, YÜKLENİCİ'ye önceden yazılı bir bildirimde bulunarak ve fakat YÜKLENİCİ'nin muvafakatını beklemeksizin, YÜKLENİCİ'nin nam ve hesabına kendisi yapabilir veya üçüncü şahıslara yaptırabilir. İşbu Madde kapsamında İŞVEREN tarafından YÜKLENİCİ nam ve hesabına yapılacak veya yaptırılacak İşler'in ifasına yönelik olarak, YÜKLENİCİ'nin Şantiye'ye getirdiği tüm Malzeme ve Ekipmanı kullanmak veya kullandırmak konusunda münhasır takdir hakkı / yetkisi İŞVEREN'e ait olacaktır. YÜKLENİCİ, İŞVEREN'in işbu madde dahilindeki hak ve yetkilerini kullanmasına şimdiden muvafakat ettiğini ve ileride de buna karşı herhangi bir itiraz ileri sürmeyeceğini ve talepte bulunmayacağını bila kaydı şart ve gayrı kabili rücu kabul, beyan ve taahhüt eder.");

            // SECTION 8: İŞVEREN'İN YÜKÜMLÜLÜKLERİ
            AddSectionHeader(body, "8.", "İŞVEREN'İN YÜKÜMLÜLÜKLERİ");
            AddEmptyParagraph(body);

            AddNumberedParagraph(body, "8.1.", "İŞVEREN, Sözleşme'de kendisine atfedilen tüm yükümlülüklerin yanısıra,");
            AddParagraph(body, "i) İş'in ifası ile ilgili Yürürlükteki Mevzuat uyarınca, İŞVEREN tarafından temin edilmesi gerekenlerle sınırlı olmak üzere, ilgili resmi kuruluşlardan alınması gereken izin, ruhsat ve onayların alınmasından ve,", "Normal");
            AddParagraph(body, "ii) Sözleşme'nin yürürlüğe girmesini müteakip, YÜKLENİCİ'ye İşyeri'ne giriş hakkı tanınmasından da sorumludur.", "Normal");
            AddEmptyParagraph(body);

            // SECTIONS 9-44: Continue with all remaining sections
            for (int sectionNum = 9; sectionNum <= 44; sectionNum++)
            {
                AddCompleteSection(body, sectionNum, sozlesme);
                if (sectionNum < 44) AddEmptyParagraph(body);
            }
        }

        private void AddCompleteSection(Body body, int sectionNumber, Sozlesme sozlesme)
        {
            switch (sectionNumber)
            {
                case 9:
                    AddSectionHeader(body, "9.", "YER TESLİMİ VE İŞE BAŞLAMA");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "9.1.", "Sözleşme'nin imzalanmasını mütakip TARAFLAR'ca imzalanacak Yer Teslim Tutanağı ile İŞVEREN tarafından YÜKLENİCİ'ye İşyeri teslimi yapılır. İŞVEREN talebiyle YÜKLENİCİ Yer Teslim Tutanağı'nı imzalamaya davet edilmiş fakat YÜKLENİCİ Yer Teslim Tutanağı'nı imzalamamış bile olsa, İŞVEREN'in davet tarihini takip eden 5. (beşinci) Gün'de İşyeri teslimi yapılmış sayılacaktır.");
                    break;

                case 10:
                    AddSectionHeader(body, "10.", "İŞ PROGRAMI VE SÜRE");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "10.1.", $"İş'in Süresi ve aşamaları, Ek – 05 Ana İş Programı'nda belirtilmiştir. İşbu Sözleşme'ye konu İş'in başlangıcı, {sozlesme.SozlesmeImzaTarihi:dd.MM.yyyy} tarihi'dir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "10.2.", "YÜKLENİCİ, İşler'i, Ek - 05 Ana İş Programı'na uygun olarak eksiksiz bir şekilde tamamlayacaktır. YÜKLENİCİ, Detaylı İş Programı'nı, Ana İş Programı'nda verilen mihenk taşı ve terminlere uygun bir şekilde hazırlayacak ve Sözleşme'nin TARAFLAR'ca imzalanmasını müteakip 10 (on) Gün içinde İŞVEREN'in onayına sunacaktır. Detaylı İş Programı, mobilizasyon kurulumunu, Ekip ve Ekipman tedarik ve sevk programını, Malzeme tedarik programını, uyulması gerekli mihenk taşlarını, yapım programını ve YÜKLENİCİ'nin sorumluluğu kapsamında olduğu belirtilmiş ise münhasıran İşler'in ifasına yönelik tasarım ve mühendislik programını da içerir biçimde hazırlanacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "10.3.", $"YÜKLENİCİ, Ek - 05 Ana İş Programı'na göre İş'i {sozlesme.SozlesmeBitisTarihi:dd.MM.yyyy} tarihinde bitirmeyi beyan ve taahhüt eder. Bu sürenin tespitinde, her türlü iklim şartı ve her çeşit dini / milli bayram ve / veya resmi tatil günleri nedeniyle çalışılmayacak günler tümüyle göz önünde bulundurulduğundan, bahse konu nedenlerle YÜKLENİCİ herhangi bir süre uzatımı talep etmeyecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "10.4.", "İŞVEREN, İşler'in, hedeflenen tamamlanma tarihlerinden önce bitirilmesini istemesi durumunda YÜKLENİCİ, bu doğrultuda gerekli tedbirleri almak için azami gayret sarf edecektir. İşler'in hedeflenen tamamlanma tarihinden önce bitirilmesi durumunda İŞVEREN, kabul için İşler'i erken teslim alabilir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "10.5.", "İŞVEREN, İşler'in devamı süresince Sözleşme'nin her safhasında Ana İş Programı'nda değişiklik yapmaya yetkili olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "10.6.", "YÜKLENİCİ'nin, kendi hata, ihmal ve ihlalinden kaynaklanan bir durum nedeniyle, Ana İş Programı'nın gerisinde kaldığı gözlenirse veya İŞVEREN'in bu yönde bir kanaati oluşursa, bu husus YÜKLENİCİ'ye yazılı olarak bildirilir ve işgücü ve / veya Ekipman miktarını arttırması ve / veya çalışma saatlerini iki veya üç vardiya olarak düzenlenmesi ve / veya bahse konu gecikmenin ortadan kaldırılması için gerekli diğer tüm tedbirleri alması istenir. YÜKLENİCİ, İŞVEREN'in bildiriminde belirttiği süre içerisinde gerekli önlemleri almaz veya almasına rağmen Ana İş Programı'nda verilen mihenk taşı, aşama ve terminleri yerine getiremez ise veya Ana İş Programı'na göre geri kaldığı süreyi yakalayarak telafi edemezse, İŞVEREN, münhasır takdirine bağlı olarak Madde 34 hükümlerini uygulamaya devam edebilir veya Madde 36 hükümlerini işletebilir.");
                    break;

                case 11:
                    AddSectionHeader(body, "11.", "İŞVEREN TEMSİLCİSİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "11.1.", "İşbu Sözleşme çerçevesinde, İŞVEREN'in yükümlülüklerini yerine getirebilmesi için gerekli tüm yönetim ve nezaret kadrosu, İşler'in icrası boyunca İŞVEREN tarafından atanan bir veya birkaç İŞVEREN Temsilcisi ile sağlanacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "11.2.", "YÜKLENİCİ, İŞVEREN'in yazılı onayı olmadan İDARE ve / veya bunların temsilcileri ile İşler'in kapsamı, gelişmeleri ve detayları dahil olmak üzere İşler ile ilgili görüşmeyeceğini; İŞVEREN bilgisi ve yazılı onayı haricinde hiçbir bilgi / belge paylaşımında bulunmayacağını şimdiden kabul, beyan ve taahhüt eder.");
                    break;

                case 12:
                    AddSectionHeader(body, "12.", "YÜKLENİCİ ORGANİZASYON VE PERSONELİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "12.1.", "YÜKLENİCİ, ehliyet sahibi, alanında uzman ve yetkili bir temsilciyi, yazılı olarak \"Proje Müdürü/Şantiye Şefi\" olarak atayacak ve İŞVEREN'in de onaylayacağı bu kişi, İş'in Süresi boyunca devamlı olarak İşyeri'nde bulunacaktır. YÜKLENİCİ Proje Müdürü/Şantiye Şefi, İşyeri'nde bulunamayacağı durumlar için (24 saatlik çalışma esası da dikkate alınmak üzere) yine İŞVEREN onayına tabi olmak üzere aynı yetkileri haiz bir vekil atayacaktır. YÜKLENİCİ Proje Müdürü'nün/Şantiye Şefi'nin değiştirilmesi de İŞVEREN onayına tabi olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "12.2.", "Yaptığı iş konusunda yetersiz olan, talimat ve kurallara riayet etmeme, , uygunsuz hal/davranışlar sergileyen veya herhangi bir nedenle, İşyeri'nde bulunmaları İŞVEREN'ce uygun görülmeyen YÜKLENİCİ ve / veya YÜKLENİCİ'nin alt yüklenici işçileri / personeli, İŞVEREN'in yazılı talebi üzerine YÜKLENİCİ tarafından aynı gün ve her halükarda en geç 2 gün içerisinde herhangi bir itiraz ileri sürülmeksizin – İş, Sosyal Güvenlik ve Borçlar Kanunu'ndaki ödeme ve tazminatlar başta olmak üzere tüm yasal hak ve gereklilikleri yine YÜKLENİCİ tarafından yerine getirilmek suretiyle- İşyeri'nden uzaklaştırılacak ve yerlerine yine İŞVEREN'in onayına tabi olmak üzere yenileri görevlendirilecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "12.3.", "YÜKLENİCİ tarafından İş'in ifasında görevlendirilecek olan operatörler ve / veya diğer personel, ilgili Mevzuata göre gerekli ehliyet, sertifika vb. teknik ve idari belgeleri haiz olacak, ehliyet ve / veya sertifikası bulunmayan veya ehliyet ve / veya sertifikasının tarihi geçmiş ve yenilenmemiş olan operatörlerin ve / veya personelin İşyeri'nde çalışmasına kesinlikle müsaade edilmeyecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "12.4.", "YÜKLENİCİ, İŞVEREN'in önceden yazılı onayını almaksızın, İŞVEREN'in ve / veya İDARE'nin ve / veya bunların -YÜKLENİCİ dışında- İşyeri'nde bulunan yüklenicilerinden kesinlikle personel / işçi / eleman alamaz ve çalıştıramaz.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "12.5.", "YÜKLENİCİ, çalışanları üzerinde etkisi olacak bir kişiyi kampta idari temsilci olarak atayacaktır. Bu kişi, koğuş aramalarında, yemekhanede yemek dağıtımında ve diğer tüm idari operasyonlarda İŞVEREN'in idari temsilcileriyle birlikte hareket edecek ve sorumluluk alacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "12.6.", "YÜKLENİCİ'nin İşleri, Ek-05 Ana İş Programı'nda belirtilen tarihlerde tamamlayamayacağının İŞVEREN tarafından anlaşılması durumunda; İŞVEREN, yazılı bildirim yaparak YÜKLENİCİ'nin mavi yakalı ve / veya beyaz yakalı personelini artırmasını talep edebilir. Bu durumda YÜKLENİCİ, İŞVEREN'in yazılı bildiriminde belirtilen süre içerisinde istenilen sayıda personeli istihdam edecektir. Aksi takdirde İŞVEREN, münhasır takdirine bağlı olarak, Sözleşme'nin Madde 34.2 hükümlerini veya Madde 36 hükümlerini işletebilir.");
                    break;

                case 13:
                    AddSectionHeader(body, "13.", "TEKNİK DOKÜMANLAR, TEKNİK ŞARTNAME VE UYGULAMA BİLGİLENDİRME ÇİZİMLERİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "13.1.", "Sözleşme'nin imzalanması ile birlikte YÜKLENİCİ tarafından karşılanmak üzere, Uygulama Projeleri YÜKLENİCİ tarafından hazırlanarak İŞVEREN'e teslim edilir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "13.2.", "YÜKLENİCİ, gerekli gördüğü konularda, verilerin tamamlanması, düzeltilmesi ve yeni verilerin sağlanması için, tüm masrafları yine kendisine ait olmak üzere gerekli saha ve ofis çalışmalarını yapacaktır. YÜKLENİCİ tarafından, İŞVEREN'in talep etmesi halinde hem Türkçe hem İngilizce hazırlanacak tüm hesap, rapor, çizim vb. dokümanlar İŞVEREN'in mülkiyetinde olacak ve bu dokümanlar İŞVEREN'in yazılı izni olmadan YÜKLENİCİ tarafından kesinlikle çoğaltılmayacak, yayımlanamayacak, ya da herhangi başka bir amaçla kullanılamayacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "13.3.", "İŞVEREN, İDARE'nin talebi üzerine, süreç gereği ya da diğer nedenlerle Teknik Dokümanlar'da ve/veya Teknik Şartname ve/veya Uygulama Projeleri'nde imalatın her safhasında değişiklik yapabilir. YÜKLENİCİ bu değişikliklere herhangi bir itiraz ileri sürmeksizin uymakla yükümlü olacaktır. Yapılan değişiklikler sebebi ile Sözleşme Bedeli'nde değişiklik olması durumu hasıl olursa Sözleşme Madde 25 hükümleri uygulanacaktır.");
                    break;

                case 14:
                    AddSectionHeader(body, "14.", "YÜKLENİCİ EKİPMANI");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "14.1.", "Sözleşme'nin imzalanması ile birlikte YÜKLENİCİ derhal, İş'in doğası gereği bulundurması gerekene tüm Ekipmanlar'ın ihzarı çalışmalarına başlayıp, İşler'in mahiyetine ve ve Ana İş Programı'na uygun bir şekilde faaliyetlerini sürdürecek ve İşler'in belirtilen süre içersinde tamamlanmasına yetecek asgari Ekipmanı, Madde 10.2'ye konu Detaylı İş Programı'nda belirtilen tarihlere uygun olarak, gerekli kontrolleri yapılmış, kontrol belgeleri sağlanmış olarak temin edecek ve bu hususlarda herhangi bir gecikme yaşanmasına hiçbir surette mahal vermeyecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "14.2.", "YÜKLENİCİ'nin İşyeri'ne getirmiş olduğu ve İşler'in ifasında kullanılacak tüm Ekipman YÜKLENİCİ ve İŞVEREN'in ortak imzası ile yapılacak tutanakla kayıt altına alınacaktır. Bu Ekipman İŞVEREN'in önceden yazılı onayı olmaksızın İşyeri'nden dışarı çıkartılmayacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "14.3.", "YÜKLENİCİ, temininden sorumlu olduğu tüm Ekipman'ın, İşyeri'ne ve İşyeri içinde nakliyesi, montajı, bakımı ile demobilizasyonundan ve İş'i aksatmayacak verimlilikte çalışmasından sorumludur.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "14.4.", "YÜKLENİCİ, herhangi bir nedenle kullanılamaz duruma gelen Ekipman'ın yerine, sigortasından karşılığını almış olsun ya da olmasın, en az aynı kapasiteye ve özelliklere sahip bir başka Ekipman'ı, Sözleşme gereğince İşler'in hiçbir şekilde aksamadan yürütülmesi ve tamamlanması amacıyla, derhal İşyeri'ne getirmekle yükümlüdür.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "14.5.", "YÜKLENİCİ, temin ettiği tüm Ekipman'ı ve (varsa) İŞVEREN tarafından kendisine verilen iş makinalarını, alet, edevat ve / veya teçhizatı (\"İşveren Ekipmanı\") teslim aldığı şekliyle muhafaza etmek ve korumakla yükümlüdür. Söz konusu Ekipman ve / veya YÜKLENİCİ'nin kontrolünde bulunduğu sürece İşveren Ekipmanı'ndan kaynaklanabilecek ve / veya bunlara gelebilecek her türlü zarar, hasar ve kazadan ve bunların tazmininden İŞVEREN'e ya da üçüncü kişilere karşı münhasıran YÜKLENİCİ sorumlu olacaktır. YÜKLENİCİ bu sorumluluğunu yerine getirmediği takdirde İŞVEREN, münhasır takdir yetkisi kendisine ait olmak üzere, söz konusu hasar veya zararı, YÜKLENİCİ'ye yapılacak ödemelerden kesmek suretiyle tahsil/tazmin edebilir.");
                    break;

                case 15:
                    AddSectionHeader(body, "15.", "İŞİN KONTROLÜ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "15.1.", "İŞVEREN ve / veya İDARE, Sözleşme kapsamında yapılan İşler'i, YÜKLENİCİ'nin temin edeceği Malzemeler'i, işçiliğini, imalat yerinde ve / veya teslim noktasında ve / veya İşyeri'nde, İşler'in her safhasında veya gerek gördüğü zamanlarda ve sürelerde denetleme veya üçüncü kişilere denetletme hakkına sahiptir. YÜKLENİCİ, İŞVEREN'in ve / veya İDARE'nin denetleme ile görevli personeline İşyeri'nde ve / veya imalatın yapıldığı diğer yerlerde ve / veya teslim noktalarında her türlü kolaylığı ve yardımı göstermek ve gözetimini yapması için gerekli ortamı sağlamakla yükümlüdür.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "15.2.", "İŞVEREN ve / veya İDARE tarafından yapılan denetimlerde herhangi bir imalat ve / veya Malzeme, Sözleşme ve Ekleri'ne aykırı, hatalı veya kusurlu (ayıplı) bulunduğunda; ya da bunlara dair emare ve deliller görüldüğünde; İŞVEREN, münhasır takdirine bağlı olarak, söz konusu Sözleşme ve Ekleri'ne aykırı, hatalı veya kusurlu (ayıplı) Malzeme ve / veya imalatlarla ilgili uğradığı her türlü zarar, ziyan ve kaybı YÜKLENİCİ'den tazmin hakkı saklı kalmak kaydıyla, aşağıdaki seçeneklerden birini uygular:\ni. YÜKLENİCİ tarafından Sözleşme ve Ekleri'ne aykırı, hatalı veya kusurlu (ayıplı) Malzeme ve / veya imalatların, düzeltilmesini, -gerekmesi halinde sökülüp- bilabedel yeniden imal ve / veya monte edilmesini isteyebilir. Bu durumda YÜKLENİCİ, İŞVEREN'den gelen yazılı bildirimde belirtilen süre içerisinde ve bildirimde belirtilen yönteme uygun olarak söz konusu imalatları düzeltecektir. Söz konusu imalatlar, İŞVEREN'ce kabul edilecek şekilde, YÜKLENİCİ tarafından düzeltilene kadar tamamlanmış olarak addedilmez ve bu imalatlar için hakediş düzenlenmez.\nii. İŞVEREN, Sözleşme'ye aykırı, hatalı veya kusurlu (ayıplı) Malzeme ve / veya imalatların YÜKLENİCİ nam ve hesabına yapılacağı veya yaptırılacağını bildirebilir. Bu durumda, İŞVEREN tarafından yapılan yazılı bildirimin tebliğ edildiği tarih itibariyle YÜKLENİCİ, bildirimde belirtilen imalatları derhal durduracaktır.\niii. İŞVEREN, Sözleşme'ye aykırı, hatalı veya kusurlu (ayıplı) Malzeme ve / veya imalatları, münhasır takdirine bağlı olarak; söz konusu imalatların ifa edilmemiş kısımları ile birlikte, YÜKLENİCİ kapsamından çıkartabilir. Kapsamdan çıkartılan söz konusu imalatların ifa edilmiş kısımlarının düzeltilemeyeceği / düzeltilmeyeceği İŞVEREN tarafından takdir edilen durumlarda, İşler'in ayıplı kısmının yapıldığı şekilde bırakılması İŞVEREN tarafından kabul edilebilir. İşbu halde, Sözleşme Bedeli'nin söz konusu ayıplı imalata ve / veya Malzeme'ye karşılık gelen kısmını aşmamak üzere İŞVEREN'in münhasır takdirine bağlı olarak tespit edeceği bir tutar, YÜKLENİCİ'nin takip eden hakedişlerinden kesinti yapmak suretiyle mahsup edilecektir.\n\nİŞVEREN ve / veya İDARE tarafından yapılan denetimler sırasında; YÜKLENİCİ kapsamındaki bir imalat ve / veya Malzeme'nin Sözleşme ve Ekleri'ne aykırı, hatalı veya kusurlu (ayıplı) olduğunu tespit etmek için İŞVEREN ve / veya İDARE, masrafları YÜKLENİCİ tarafından karşılanmak üzere, çeşitli testlerin yapılmasını talep edebilir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "15.3.", "İŞVEREN'in yapılan İşler'i ve / veya YÜKLENİCİ tarafından temin edilen Malzeme'yi onaylamış olması ya da İşler'in, İŞVEREN'in ve / veya İŞVEREN'in atayacağı üçüncü kişilerin gözetimi altında yapılmış bulunması YÜKLENİCİ'yi, İşler'i Sözleşme ve Ekleri'ne uygun olarak yapma yükümlülüğünden kurtarmaz. İşler'in veya bir bölümünün Sözleşme ve Ekleri'ne uygun olarak yapılmadığının tespiti halinde derhal hatalı, kusurlu (ayıplı) ve / veya eksik yapılan İşler ve / veya temin edilen Malzemeler, YÜKLENİCİ tarafından bedelsiz olarak düzeltilir ve / veya değiştirilir. YÜKLENİCİ, İŞVEREN'ce kendisine ihtaren yapılacak bildirim ve verilen süre içerisinde de işbu maddedeki yükümlülüklerini yerine getirmez ise İŞVEREN, bahse konu İşler'i YÜKLENİCİ'nin nam ve hesabına kendisi yapabilir veya üçüncü şahıslara yaptırabilir. İŞVEREN, YÜKLENİCİ nam ve hesabına yaptırdığı İşler'in bedelini, YÜKLENİCİ'ye yapılacak ödemelerden kesmek suretiyle tahsil / tazmin edebilir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "15.4.", "YÜKLENİCİ tarafından temin edilerek İş'in ifasında kullanılacak tüm Malzemeler, Sözleşme ve Ekleri'ne uygun olacaktır. Söz konusu Malzemeler'in teknik föyleri ve kalite sertifikaları YÜKLENİCİ tarafından, Ana İş Programı'nı aksatmayacak şekilde, Malzemeler'in imalat ve nakliye süreleri de dikkate alınarak, İnşaat Sahası'ndaki uygulamadan yeterli bir süre öncesinde İŞVEREN onayına sunulacaktır. İŞVEREN tarafından onaylanmayan hiçbir Malzeme, İş'in yapımında kullanılmayacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "15.5.", "İşler'in ifasında kullanılacak Malzemeler'in irsaliyelerinden bir kopya İŞVEREN'e verilecek ve TARAFLAR'ın imzaları ile kayıt altına alınacaktır. İş bitiminde İnşaat Sahası'nda yapılmış imalatların, Teknik Şartname'ye uygun Malzeme kullanımı ile yapıldığının kontrolü yapılacaktır.");
                    break;

                case 16:
                    AddSectionHeader(body, "16.", "ÇEVRE, İŞÇİ SAĞLIĞI VE İŞ GÜVENLİĞİ TEDBİRLERİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.1.", "YÜKLENİCİ, İş Sağlığı ve Güvenliği (İSG) ile ilgili Yürürlükteki Mevzuat'a ve Sözleşme Süresi'nce yürürlüğe girecek olan tüm Mevzuat'a ve bahse konu Mevzuat'ta yapılacak değişikliklere, uyacak ve gereklerini yerine getirmek üzere organize olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.2.", "YÜKLENİCİ, İşler'in ifasında görev alacak tüm personel ve işçilerinin, İşyeri'nde sağlık ve güvenle çalışabilmeleri için gerekli bütün önlemleri alacak, kazalardan korunma eğitimlerini / yöntemlerini kendilerine anlatacak; kaza, zarar ve ziyanların meydana gelmesini önleme gayesiyle, İŞVEREN'in İSG Sorumluları'nın vereceği emir ve talimatlara kesinlikle uyacak ve uyulmasını sağlayacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.3.", "YÜKLENİCİ, ağır ve tehlikeli iş olan her türlü inşaat, yapı ve montaj işlerinde 18 (onsekiz) yaşından küçük çocuk işçi çalıştırmayacaktır. YÜKLENİCİ, gönüllü olmayan hiç kimseyi, fiziki ve / veya psikolojik baskı yaparak, güç kullanarak ve ceza vb. tehdit ve / veya yaptırımlar kullanmak suretiyle çalışmaya zorlamayacak ve çalıştırmayacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.4.", "YÜKLENİCİ, İŞVEREN tarafından Çevre ve İSG konuları ile ilgili olarak periyodik olarak düzenlenecek / verilecek eğitimlere katılacak ve bu eğitimlerde alınan bilgiler doğrultusunda hareket edecektir. YÜKLENİCİ ayrıca, yine İŞVEREN tarafından düzenlenen \"İşbaşı Eğitimlerine\" İşyeri'nde bulunacak bütün personel / işçilerinin katılmasını sağlayacaktır. YÜKLENİCİ ve / veya alt yüklenicilerinin ve bunların personel veya işçilerinin gerekli iş emniyeti tedbirlerini almaması veya iş intizamı kurallarına uymaması sonucunda ortaya çıkacak her türlü iş kazası ve arızadan dolayı İŞVEREN'e hiçbir sorumluluk atfedilemez.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.5.", "YÜKLENİCİ, İşler'in ifası sırasında herhangi bir iş kazası, trafik kazası, vb. olayların meydana gelmesi halinde vakit kaybetmeksizin olayın cereyan ettiği mahalde gerekli sağlık ve güvenlik tedbirlerini alacak ve bu olayı derhal İŞVEREN'e ve ilgili resmi, idari kuruluşlara bildirecektir. İŞVEREN'e karşı yüklenicinin işçisi ve/veya onun namına çalışan herhangi biri tarafından herhangi bir tazminat ve/veya ücret talebi yönetilmesi halinde YÜKLENİCİ bu talebi derhal karşılamakla yükümlüdür. İŞVEREN, her halükarda bu talebi karşılayıp YÜKLENİCİ'ye rücu edebilir. İŞVEREN'in bu madde kapsamında bir ödeme yapması halinde YÜKLENİCİ, İŞVEREN'e bedele ilave olarak tutarın %50'si oranında tazminat ödemeyi kabul eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.6.", "YÜKLENİCİ, İş'in yapımı sırasında, çevreyi ve doğal varlıkları koruma konusunda hassas davranacak, bu konuda Yürürlükteki Mevzuata, sözkonusu Mevzuatta işbu Sözleşme'nin imzalanmasından sonra ve İşler'in devamı süresince meydana gelebilecek tüm değişikliklere ve yayımlanabilecek yeni Mevzuata, İŞVEREN ile imzalanan Ek - 11 Çevrenin Korunmasına İlişkin Yüklenici Taahhütnamesi'nde düzenlenen çevreye ilişkin hükümlere ve ilgili İŞVEREN prosedürlerine, talimatlarına riayet edecek, kalibre edilmiş ölçü aletleri ile çevresel etkileri izleyecek, kaydedecek ve İŞVEREN'in Çevre Yöneticisi'ne muntazaman raporlayacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.7.", "İşler bittikten sonra YÜKLENİCİ çevreyi tekrar eski haline getirme konusunda gerekli çalışmaları yapacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "16.8.", "İşler'in ifası nedeniyle ilgili kuruluşlardan İŞVEREN'e ve / veya İDARE'ye verilecek çevre ile ilgili tüm ceza ve yaptırımları YÜKLENİCİ'den tahsil / tazmin edilecektir.");
                    break;

                case 17:
                    AddSectionHeader(body, "17.", "İŞ KANUNU VE SOSYAL SİGORTA YÜKÜMLÜLÜKLERİ");
                    AddEmptyParagraph(body);
                    var isKanuTexts = new[]
                    {
                        "17.1.\tYÜKLENİCİ, İş Kanunu ve sosyal sigortalar / güvenlik ile ilgili Yürürlükteki Mevzuata ve Sözleşme Süresi'nce yürürlüğe girecek tüm Mevzuata ve söz konusu Mevzuatta işbu Sözleşme'nin imzalanmasından sonra meydana gelebilecek tüm değişikliklere kesinlikle uymakla yükümlüdür.",

                        "17.2.\tSözleşme'nin akdine ve taahhüdün ifasına ait her türlü sigorta primleri, işçi ve işveren hisseleri ve tüm kanuni kesintilerin yanı sıra fazla mesai, ikramiye, tazminat ve Pazar ve bayram yevmiyeleri gibi İş Kanunu ve sair Mevzuatın gerektirdiği tüm yükümlülükler YÜKLENİCİ'ye aittir.",

                        "17.3.\tYÜKLENİCİ İşlerin ifası için çalıştıracağı işçilerine karşı asıl işveren konumundadır ve İşlerin ifası için çalıştıracağı işçilerine ait her türlü ücret, prim, ikramiye ve bu nitelikteki her çeşit istihkak, fazla çalışma ücreti, izin ücreti, kıdem ve ihbar tazminatı gibi 4857 sayılı İş Kanunu'ndan doğan tüm yükümlülükler, sosyal sigorta primleri ve işsizlik sigortası primleri gibi Sosyal Güvenlik Mevzuatından doğan tüm yükümlülükler ve gelir vergisi gibi Vergi Mevzuatlarından doğan tüm yükümlülükler ile işçi çalıştırmasından kaynaklanan Mevzuattaki diğer yükümlülükler YÜKLENİCİ'ye aittir. YÜKLENİCİ, bahse konu yükümlülükleri yerine getirdiğine dair belgelerin onaylı nüshalarını düzenli olarak İŞVEREN'e sunmakla yükümlüdür.",

                        "17.4.\tYÜKLENİCİ İşlerin ifası için çalıştırdığı işçilerin ücretlerini en geç ayda bir ödemek ve Ücret Ödeme Bordrosunu, ücretlerin bankaya yattığına dair banka hesap belgesini, 4857 sayılı İş Kanunu'nun 37'nci maddesine göre işçiye vermek zorunda olduğu ücret hesap pusulasının işçi tarafından teslim alındığını ve \"Tüm haklarımı elden teslim aldım, hiçbir alacağım kalmamıştır, şirketimi ibra ederim.\" bilgisini içeren ıslak imzalı bir nüshasını ilgili oldukları ayı takip eden ayın 21'ine kadar üst yazı ekinde İŞVEREN'e sunmakla yükümlüdür.",

                        "17.5.\tYÜKLENİCİ'nin İşlerin ifası için çalıştırdığı işçilerinin hak ettikleri ücret ödemediğinin İŞVEREN'ce tespit edilmesi veya kendisine bu yönde bir bildirim yapılması ya da talepte bulunulması halinde İŞVEREN; YÜKLENİCİ işçilerinin ücretlerini -YÜKLENİCİ nam ve hesabına- banka kanalı ile ödeme ve bu ödemeleri YÜKLENİCİ'nin ilgili aya ait hakedişinden veya varsa nakit teminatından mahsup etme ya da yoksa ayrıca YÜKLENİCİ'den talep ve dava etme hak ve yetkilerine sahip olacaktır.",

                        "17.6.\tYÜKLENİCİ her ay ilgili SGK Bölge veya Şube Müdürlüğü'ne \"Aylık Prim ve Hizmet Belgesi\" verecektir. \"Aylık Prim ve Hizmet Belgesi\" SGK tarafından onaylandıktan sonra İşyeri'nde YÜKLENİCİ çalışanlarının / personelinin / işçilerinin görebileceği bir yere asılacaktır. Ayrıca bu belgeler, bilgi için İŞVEREN'e de iletilecektir.",

                        "17.7.\tYÜKLENİCİ işçilerinin hak kazandığı ve kullandığı yıllık ücretli izinleri gösterir Yıllık İzin Defteri'ni ilgili Mevzuata ve uygulamalara uygun olarak tutmak ve İş'in bitiminde bunun bir örneğini İŞVEREN'e teslim etmekle yükümlüdür. Bununla birlikte YÜKLENİCİ, İş'in devam ettiği süre boyunca her ay düzenli olarak, yıllık izne hak kazanan işçilerini İŞVEREN'e bildirmekle yükümlüdür.",

                        "17.8.\tYÜKLENİCİ İşlerin ifası için İŞVEREN'in işyerinde çalıştıracağı işçileriyle ilgili Sosyal Güvenlik Mevzuatından doğan her türlü yükümlülüklerini, İŞVEREN'in SGK nezdinde tescili yapılmış bulunan işyeri dosyasında ALT İŞVEREN olarak yerine getirecektir. Bu amaçla İŞVEREN'den alacağı yer teslim tutanağı ve alt işveren olduğunu içeren bir yazı ile en geç yer tesliminin yapıldığı gün SGK'ya başvurarak alt işverenlik dosyası tescil ettirecektir.",

                        "17.9.\tYÜKLENİCİ, İşlerin ifası için çalıştıracağı işçilerine ait \"sigortalı işe giriş bildirgelerini\" işe başlatmadan önce e-sigorta kanalıyla Sosyal Güvenlik Kurumuna göndermek ve SGK tarafından üretilmiş barkod numaralı bir nüshasını işçisine imzalatarak yine işe başlatmadan önce İŞVEREN'e sunmakla yükümlüdür.",

                        "17.10.\tYÜKLENİCİ, İşlerin ifası için çalıştırdığı işçilerine ait çalışma gün sayılarını ve sigorta primine esas kazanç tutarlarını içeren \"Aylık Prim ve Hizmet Belgesi\"ni ilgili olduğu ayı takip eden ayın 15'ine kadar Sosyal Güvenlik Kurumu'na vererek onaylı bir nüshasını ayın 16'sına kadar ve anılan \"Aylık Prim ve Hizmet Belgesi\"nin içeriği prim tutarlarını da ay sonuna kadar ödeyerek ödemeye ilişkin makbuzları takip eden ayın 2'sine kadar İŞVEREN'e sunmakla yükümlüdür. YÜKLENİCİ, personelini sadece işbu Sözleşme'de belirtilen işlerin ifasıyla ilgili olarak işyerinde bulundurmakla ve İŞVEREN'in puantaj kayıtlarıyla mutabık \"Aylık Prim ve Hizmet Belgeleri\" düzenlemekle yükümlüdür.",

                        "17.11.\tYÜKLENİCİ, iş akdi sona eren işçilerine ait sigortalı işten ayrılış bildirgesini e-sigorta kanalıyla Sosyal Güvenlik Kurumuna göndermek ve SGK tarafından üretilmiş barkod numaralı bir nüshasını aynı gün İŞVEREN'e sunmakla yükümlüdür.",

                        "17.12.\tİŞVEREN ile YÜKLENİCİ işbu Sözleşme'ye konu \"İşlerin\" asgari işçilik oranının %9 (yüzdedokuz) olduğu konusunda mutabıktırlar. Sözleşme Süresi'nce YÜKLENİCİ tarafından Sosyal Güvenlik Kurumu'na bildirilen toplam sigorta primine esas kazanç tutarının, YÜKLENİCİ'ye ödenecek KDV hariç, malzeme fiyat farkı ve akreditif bedeli dahil toplam istihkak tutarına, Sözleşme Madde 17.12'de belirtilen \"asgari işçilik oranının\" uygulaması sonucunda bulunan tutardan az olması durumunda; fark tutara, SGK sigorta prim oranlarının (%34,5) uygulanması sonucunda bulunan tutar YÜKLENİCİ'nin tahakkuk etmiş istihkaklarından düşülerek ihtiyata alınır. YÜKLENİCİ istihkaklarından bu şekilde ihtiyata alınan meblağlar, Sosyal Güvenlik Kurumunca yapılacak olan asgari işçilik değerlendirmesi sonucunda fark işçilik tahakkuk ettirilmemesi halinde \"SGK İlişiksizlik Belgesi\"nin alınmasını müteakip bir ay içinde kendisine ödenir. İŞVEREN ihtiyaç duyması halinde bahse konu asgari işçilik hesaplamasını aylık olarak da yapabilir. Hesaplamanın aylık olarak yapılması halinde ihtiyata alınan tutarlar YÜKLENİCİ'nin, asgari işçilik oranının gerektirdiği tutarda primi ödediğini tevsik eder belgeleri İŞVEREN'e ibraz ettikten sonraki 15 (onbeş) gün içerisinde kendisine ödenecektir.",

                        "17.13.\tİŞVEREN, ilgili Vergi ve Sosyal Güvenlik Mevzuatı gereği dilediği zaman yeminli mali müşavir, danışman veya belirleyeceği personeli vasıtasıyla işbu Sözleşme'nin konusu İş'le ilgili YÜKLENİCİ'nin belge ve kayıtlarını inceleyebilir. YÜKLENİCİ istenen belge ve kayıtları göstermekten imtina edemez.",

                        "17.14.\tİşbu Sözleşme'nin konusu İş ile ilgili olarak YÜKLENİCİ kayıtlarının ilgili kamu kurumları tarafından tetkiki sonucunda, YÜKLENİCİ'nin kayıtlarında mevcut kusur, hata, eksiklik vb. nedenlerle İŞVEREN'e herhangi bir fark ödeme ve / veya ceza uygulanacak olursa, YÜKLENİCİ, bunları finansman masraflarıyla birlikte üstlenecektir. YÜKLENİCİ'nin bundan kaçınması halinde ayrıca bir ihtar çekmeye veya yasal yollara başvurmaya gerek kalmaksızın İŞVEREN, YÜKLENİCİ'nin hakediş ve / veya teminatlarından kesinti yapabilecek tahsil edecektir.",

                        "17.15.\tYÜKLENİCİ, İşlerin İfası için çalıştırdığı işçilerden dolayı İş Kanunu, Sosyal Güvenlik Mevzuatı ve Vergi Mevzuatından doğan bildirim ve ödeme yükümlülüklerini yerine getirmemesi (çalıştırdığı işçilerini SGK'na yasal süresinde bildirmemesi, İşlerin İfasında fiilen çalışmayanları SGK'na bildirmesi, Aylık Prim ve Hizmet Belgesini yasal süresinde vermemesi, sigorta primlerini yasal süresinde ödememesi vb.) nedenleriyle İŞVEREN uğrayacağı her türlü zararı (Sigorta primi teşvik ve indirimlerinden yararlanamama nedeniyle uğranılacak zararlar, Borcu Yoktur yazılarının alınamaması nedeniyle Hazine Teşviklerinden yararlanamama ve ihalelere katılamama nedeniyle uğranılacak zararlar vb.) ayrıca bir ihtara ve / veya kanuni yola başvurulmasına gerek kalmaksızın nakden ve defaten ödemeyi peşinen kabul, beyan ve taahhüt eder.",

                        "17.16.\tYÜKLENİCİ'nin bu maddede yazılı yükümlülüklerini yerine getirmediği tespit edildiği takdirde İŞVEREN, YÜKLENİCİ'ye yapılacak hakediş ödemelerini, bu yükümlülükler yerine getirilinceye kadar durdurma hak ve yetkilerine sahip olacaktır. Bu durumda, YÜKLENİCİ işbu Sözleşme'de yazılı müddetler içinde ödemelerin yapılmadığını sebep göstererek geri kalan İşler'den dolayı, hangi nam altında olursa olsun hiçbir surette zarar, ziyan, tazminat vb. herhangi bir hak ve / veya alacak iddiasında ve talepte bulunamaz."
                    };

                    foreach (var text in isKanuTexts)
                    {
                        AddNumberedParagraph(body, text.Split('\t')[0], text.Split('\t')[1]);
                        AddEmptyParagraph(body);
                    }
                    break;

                case 18:
                    AddSectionHeader(body, "18.", "SİGORTALAR");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "18.1.", "İş ve İş'in yapımı sırasında üçüncü şahıslara ve işçilere verilen zararlar, İŞVEREN tarafından yaptırılan sigortalar (İnşaat Tüm Riskler Sigortası, Üçüncü Şahıs Mali Sorumluluk Sigortası ve İşveren Mali Sorumluluk Sigortası) kapsamında olup YÜKLENİCİ'yi de kapsayan riskler için ayrı bir sigorta yapılmayacaktır. Ancak, anılan sigorta poliçelerine göre muafiyet olarak belirtilen riskler ile sigorta kapsamına alınmayan risklerin sorumluluğu YÜKLENİCİ'ye aittir. YÜKLENİCİ sigorta poliçeleri, bu poliçeler kapsamında tazmin edilecek zararların / ödenecek tazminatların İŞVEREN'e hiçbir şekilde rücu edilmeyeceği / İŞVEREN'den talep ve / veya dava edilmeyeceğine ilişkin kesin hükümler ihtiva edecektir. YÜKLENİCİ, bahse konu riskleri teminat altına almak için yaptıracağı sigortalara ilişkin tüm poliçeleri Sözleşme'nin imzalanmasını müteakip 5 (beş) Gün içerisinde İŞVEREN'e sunacak; bu poliçelerin kapsam, süre ve limitlerine ilişkin İŞVEREN'in onayını alacaktır. YÜKLENİCİ, yaptıracağı sigortalara ait poliçelerin bir nüshasını, İŞVEREN'in poliçe kapsam, süre ve limitlerine ilişkin onayını müteakip 7 (yedi) Gün içerisinde İŞVEREN'e sunacaktır. Sigorta poliçeleri, asgari Sözleşme Süresi boyunca geçerli olacak şekilde tanzim edilecek, Sözleşme Süresi'nin uzaması halinde sigorta poliçelerinin de süreleri aynı doğrultuda uzatılacaktır. Belirtildiği şekliyle YÜKLENİCİ riski kapsamında olan risklerin vuku bulması durumunda, sigortalar tarafından herhangi bir nedenle karşılanmayan her türlü zarar, ziyan ve tazminat, YÜKLENİCİ tarafından karşılanacaktır. Bu durumda YÜKLENİCİ tarafından ödenmeyen zarar, ziyan ve tazminat eğer İŞVEREN'e herhangi bir şekilde isnat edilirse / mal olursa, bunlar İŞVEREN tarafından YÜKLENİCİ'nin Sözleşme kapsamındaki her türlü alacağından nakden ve defaten mahsup edilebilir. İŞVEREN'in, YÜKLENİCİ'nin bakiye alacağını aşan meblağlar için her türlü yasal yola başvurma hakkı saklı kalacaktır. Bununla birlikte YÜKLENİCİ'nin sigorta şirketi tarafından tazmin edilen zararların / ödenen tazminatların İŞVEREN'e rücu edilmesi halinde İŞVEREN, kendisine ulaşan bu talebi doğrudan YÜKLENİCİ'ye yöneltecek ve bahse konu talebin tek muhatabı / sorumlusu YÜKLENİCİ olacaktır. YÜKLENİCİ, her halükarda İŞVEREN'in bu rücu işlemi sebebiyle uğrayabileceği her türlü zararı / kaybı veya yapmak durumunda kalabileceği her türlü ödemeyi üstleneceğini / tazmin edeceğini peşinen kabul, beyan ve taahhüt eder. Şüpheye mahal vermemek adına, bahsi geçen sigortalar kapsamında yapılacak her türlü hasar bildirimi İŞVEREN'in bilgisi dahilde gerçekleştirilecek olup YÜKLENİCİ, İŞVEREN'den bağımsız herhangi bir bildirimde bulunmayacağını kabul, beyan ve taahüt eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "18.2.", "İşbu madde kapsamında sözü edilen sigortaların varlığı, YÜKLENİCİ'nin Sözleşme'den kaynaklanan yükümlülüklerini hiçbir şekilde ortadan kaldırmaz veya sınırlandırmaz.");
                    break;

                case 19:
                    AddSectionHeader(body, "19.", "ÖDEMELER");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "19.1.", "İşbu Sözleşme kapsamında, işbu Sözleşme konusu İşler'in eksiksiz, kusursuz ve İDARE tarafından kesin bir şekilde onaylanmasını müteakip Kesin Hakediş düzenlenecektir. Kesin Hakediş'in düzenlenmesinden itibaren 10 (on) gün içerisinde YÜKLENİCİ'ye ödeme yapılacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "19.2.", "Kendisine ödeme yapılabilmesi için YÜKLENİCİ, ödeme vadesinden en az 10 (on) gün öncesinde, YÜKLENİCİ'nin sunmakla yükümlü olduğu belgeler aşağıdaki gibidir:\n– SGK prim borcu olmadığına dair belge\n– Vergi borcu olmadığına dair belge");
                    break;

                case 20:
                    AddSectionHeader(body, "20.", "AVANS ÖDEMESİ, TEMİNAT MEKTUBU VE KESİNTİSİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "20.1.", GetAvansPaymentDescription(sozlesme));
                    break;

                case 21:
                    AddSectionHeader(body, "21.", "HAKEDİŞLER VE ÖLÇÜM KRİTERLERİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "21.1.", "İşbu Sözleşme kapsamında, YÜKLENİCİ'nin İşleri eksiksiz ve kusursuz olarak İŞVEREN'e teslim etmesi, İŞVEREN'in ilgili İşler için İDARE'den onay almasını müteakip Kesin Hakediş düzenlenecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "21.2.", "Hakediş raporlarında talep edilen düzeltmelere karşı, YÜKLENİCİ tarafından yapılacak itirazlar, YÜKLENİCİ ve İŞVEREN Temsilcileri'nin karşılıklı mutabakatı ile çözümlenir. Ancak, nihai karar her durumda İŞVEREN'e ait olup, YÜKLENİCİ'nin buna itiraz hakkı bulunmamaktadır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "21.3.", "Düzenlenecek hakedişe, Yürürlükteki Mevzuat gereğince yapılması gereken kesintiler ile işbu Sözleşme ve yürülükteki mevzuat hükümleri uyarınca, hakedişlerden kesinti yapmak suretiyle mahsup edilmesi gerekli olan tutarlar da işlenir. Hakediş ödemesinden - bunlarla sınırlı olmamak üzere, Madde 17.12 hükümlerince SGK Sigorta Primine göre ihtiyata alınacak tutar, YÜKLENİCİ'nin diğer borçları ve Yürürlükteki Mevzuat gereğince işbu Sözleşme kapsamında olmakla birlikte YÜKLENİCİ adına İŞVEREN tarafından belirlenen üçüncü kişiler tarafından yapılan tüm masraf ve ödemeler de kesilir. Hakedişlere sehven ya da herhangi bir nedenle işlenmemiş olması, işbu Sözleşme kapsamında yapılması gereken başkaca kesintilerin YÜKLENİCİ'den bilahare tahsil edilmesine / kesilmesine engel teşkil etmez.");
                    break;

                case 22:
                    AddSectionHeader(body, "22.", "ZAYİATLAR");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "22.1.", "İşler'in ifası sırasında Malzemelerin tamamının YÜKLENİCİ tarafından tedarik edilmesinden ötürü Zayiat hesabı yapılmayacaktır.");
                    break;

                case 23:
                    AddSectionHeader(body, "23.", "İHZARAT ÖDEMESİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "23.1.", GetIhzaratPaymentDescription(sozlesme));
                    break;

                case 24:
                    AddSectionHeader(body, "24.", "FİYAT FARKLARI");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "24.1.", "Sözleşme'nin yürürlük süresince, bunlarla sınırlı olmamak üzere, vergi, resim, harç ve primlere zam yapılması, yeni vergi ve harçların konması, işçi ücretlerinin artması, SGK primlerinin artması, toplu sözleşmelerin getirebileceği mali yükümlülükler, Malzeme, ulaşım ve hammadde fiyatlarının yükselmesi, çevre ve İSG açısından alınacak ilave önlemler, vb. nedenler YÜKLENİCİ'nin işbu Sözleşme kapsamındaki herhangi bir borç ya da yükümlülüğünü geciktirmesi için sebep teşkil etmez. YÜKLENİCİ, İŞVEREN'den hiçbir şekilde fazla para, fiyat farkı ya da süre uzatımı ve / veya cezai şart miktarlarının indirilmesi vb. İŞVEREN'in mali yükümlülüklerini arttırıcı herhangi bir talepte bulunmayacağını kabul, beyan ve taahhüt eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "24.2.", "İşbu Sözleşme'ye konu işler ile ilgili bir Mevzuat değişikliği olması halinde; YÜKLENİCİ, bu değişikliğin işbu Sözleşme'ye de aynen uygulanacağını, bu sebeple herhangi bir itiraz ileri sürmeyeceğini ve İŞVEREN'den hangi nam altında olursa olsun, herhangi bir hak, alacak veya tazminat talebinde bulunmayacağını, bila kaydı şart ve gayrı kabili rücu kabul, beyan ve taahhüt eder.");
                    break;

                case 25:
                    AddSectionHeader(body, "25.", "FİYATI BELLİ OLMAYAN İŞLER, SÖZLEŞME BEDELİ'NDE DEĞİŞİKLİK HALİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "25.1.", "Fiyatı belli olmayan iş kalemlerinin Teknik Şartnameler'de yer almaması şartı ile ifası zorunluluğu hasıl olması durumunda, YÜKLENİCİ, İŞVEREN'in talebi üzerine 7 (yedi) Gün içerisinde İŞVEREN'e yeni fiyat analizi hazırlayarak yazılı bir fiyat teklifinde bulunacaktır. Yeni fiyat analizleri İŞVEREN'ce talep edilebilecek her türlü dokümanla tevsik edilecek; uygulanacak müteahhitlik karı %10 (yüzde on) ile sınırlı olacaktır. Söz konusu iş kalemi için TARAFLAR arasında fiyat mutabakatı sağlanamaması halinde, İŞVEREN'in yazılı talebi üzerine ve İŞVEREN'in uygun göreceği fiyat, yine İŞVEREN tarafından belirlenecek süre boyunca geçici olarak uygulanmak üzere, YÜKLENİCİ tarafından İşler'in ifasına derhal başlanacaktır.");
                    break;

                case 26:
                    AddSectionHeader(body, "26.", "KESİN HAKEDİŞ VE HESAP TASFİYESİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "26.1.", "İşbu Sözleşme kapsamında yapılacak İşler'in tamamlanmasını müteakip İŞVEREN ve/veya temsilcilerinin kontrol ve kabulü sonrasında düzenlenecek Geçici Kabul ve Kesin Hakediş'e istinaden Kesin Kabul işlemleri düzenlenecektir.");
                    break;

                case 27:
                    AddSectionHeader(body, "27.", "YÜKLENİCİ ADINA ÖDEME");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "27.1.", "YÜKLENİCİ' nin Sözleşme konusu İşler'de çalıştıracağı işçilerin, personelin veya üçüncü şahısların varsa ödenmemiş ücretleri veya ödenmemiş sosyal sigorta primleri ve –İŞVEREN'e bir müracaat yapılması halinde-İş kapsamında satın alınan Malzeme, Ekipman vb. bedelleri, çalıştırılan alt yüklenicilerin alacakları gibi Sözleşme konusu İş ile ilgili olan, vadesi gelen ancak YÜKLENİCİ tarafından İŞVEREN'in hakediş ödeme programına uygun olarak ödenmeyen tutarlar YÜKLENİCİ nam'ı hesabına, YÜKLENİCİ'ye herhangi bir bildirimde bulunmaksızın ve YÜKLENİCİ'den herhangi bir onay alınmasına gerek kalmaksızın İŞVEREN'in münhasır takdirine bağlı olarak İŞVEREN tarafından ödenerek, ilk hakedişten ve / veya kayıtlarda yer alan YÜKLENİCİ alacaklarından kesilebilir. İşçi ücretlerinin ödenmesi hususunda 4857 sayılı İş Kanunu, bu kanuna dayanılarak ihdas edilen ikincil Mevzuat, 6098 sayılı Türk Borçlar Kanunu ve ilgili sair Mevzuat hükümleri uygulanır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "27.2.", "YÜKLENİCİ'nin Sözleşme'nin ifası sebebiyle ödemekle yükümlü olduğu vergi, harç, pul vb. ödemelere ait ödendi belgeleri, Sözleşme'nin yürürlüğe girmesini müteakip 7 (yedi) iş günü içerisinde İŞVEREN'e sunulacaktır. Bu ödemelere ait ödeme belgelerinin, işbu Madde'de belirtilen süre içerisinde İŞVEREN'e sunulmaması durumunda, bahse konu bedellerin ödenip ödenmediğine bakılmaksızın, YÜKLENİCİ nam ve hesabına ilgili ay beyannamesine ilave edilmek suretiyle İŞVEREN tarafından ödenebilecek ve YÜKLENİCİ'nin ilk hakedişinden kesilebilecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "27.3.", "YÜKLENİCİ'nin eylemi sebebi ile İŞVEREN'e herhangi bir üçüncü kişi ve/veya YÜKLENİCİ personelleri tarafından herhangi bir ad altında herhangi bir kalemde talep yöneltilmesi halinde İŞVEREN, bu talebi karşılayıp YÜKLENİCİ'ye rücu edebilir. Bu durumda YÜKLENİCİ, İŞVEREN'in ödediği tutara ilave olarak bu tutarın iki katı oranında tazminat ödeyecektir.");
                    break;

                case 28:
                    AddSectionHeader(body, "28.", "TEMİNATLAR");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "28.1.", GetTeminatDescription(sozlesme));
                    break;

                case 29:
                    AddSectionHeader(body, "29.", "TEMİNATLARIN İADESİ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "29.1.", GetTeminatIadeDescription(sozlesme));
                    break;

                case 30:
                    AddSectionHeader(body, "30.", "GEÇİCİ VE KESİN KABUL");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.1.", "Geçici Kabul'ün İDARE ile birlikte yapılması esas olmak üzere, YÜKLENİCİ, İşler'in tamamlamasından 15 (onbeş) gün önce İŞVEREN'e yazılı olarak Geçici Kabul işlemlerinin başlatılması yönündeki isteğini iletir. Yapılan İşler, İŞVEREN Temsilciler'i tarafından ön incelemeden geçirilir. İŞVEREN, YÜKLENİCİ'nin başvurusunu müteakip 7 (yedi) iş günü içerisinde Geçici Kabul işlemlerinin yapılabilmesi için Geçici Kabul Komisyonu'nun oluşturulup oluşturulamayacağını yazılı olarak YÜKLENİCİ'ye bildirir. Şüpheye mahal vermemek adına, İŞVEREN tarafından Geçici Kabul işlemlerinin başlatılabilmesi için işbu Sözleşme kapsamında bulunan bütün İşler'in eksiksiz olarak tamamlanmış olması gerekmektedir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.2.", "Ön inceleme sonucunda Geçici Kabul Komisyonu'nun kurulmasında bir sakınca bulunmadığının anlaşılması halinde ve Madde 26 hükümlerince YÜKLENİCİ'nin kesin hakedişinin İŞVEREN'ce onaylanmış olması durumunda Geçici Kabul Komisyonu oluşturulur. YÜKLENİCİ'nin de İnşaat Sahası'nda hazır bulunacağı şekilde kontroller başlar. İşler, Geçici Kabule hazır değilse, eksik ve kusurlu işleri gösteren tutanak, YÜKLENİCİ'nin İşler'i Geçici Kabule hazır hale getirmesi gereken tarihi de belirtmek suretiyle tanzim edilir ve YÜKLENİCİ'ye iletilir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.3.", "İŞVEREN'in münhasır takdirine bağlı olmak üzere, YÜKLENİCİ'nin İşler'i Geçici Kabul Komisyonu'nca bildirilen tarih itibariyle Geçici Kabule hazır hale getiremeyeceğine kanaat getirilmesi durumunda; İŞVEREN, YÜKLENİCİ'nin nam ve hesabına eksikleri kendisi giderebilir veya üçüncü şahıslara tamamlatabilir. Bu takdirde, eksikliklerin giderilmesi için yapılan işlerin bedeli YÜKLENİCİ'den, kesin hesabından mahsup etmek sureti ile tahsil edilir, eksikler tamamlanıncaya kadar ceza uygulaması devam eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.4.", "İŞVEREN, Geçici Kabul'den önce, YÜKLENİCİ ile karşılıklı olarak yapılacak bir protokol uyarınca o zamana kadar tamamlanan İşler'den kısmen veya tamamen istifade edebilir. Bu kullanım / yararlanma, İş'in tamamen bittiği ve Geçici Kabulün yapıldığı anlamına gelmeyecektir. YÜKLENİCİ, bu kullanım alanlarını muhafaza etmek zorunda olduğu gibi sebepler ileri sürerek, İŞVEREN'i bu kullanımdan men edemez. Ancak YÜKLENİCİ'nin kusuru olmaksızın, kullanılan yerlere İŞVEREN tarafından verilebilecek hasarlardan YÜKLENİCİ sorumlu tutulamaz.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.5.", "İş'in özelliğine göre ve tamamen İŞVEREN'in münhasır takdir yetkisine/kararına bağlı olmak üzere Geçici ve Kesin Kabul işlemleri bir arada yapılabilir. Böyle bir durumda İŞVEREN yazılı olarak YÜKLENİCİ'yi Geçici ve Kesin Kabul işlemlerinin bir arada yapılacağına dair bilgilendirir. YÜKLENİCİ, Garanti Süresi boyunca İŞVEREN tarafından kendisine iletilen tüm eksik ve kusurları (ayıpları) gidermek mecburiyetindedir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.6.", "İDARE ile İŞVEREN arasında Kesin Kabul'ün tamamlanması şartı ile, İDARE ile birlikte, YÜKLENİCİ'nin yazılı müracaatı üzerine, Kesin Kabul Komisyonu oluşturulur. Varsa YÜKLENİCİ tarafından yapılması gereken bakım ve benzeri işlerin, Sözleşme uyarınca yapılıp yapılmadığı Kabul Komisyonu tarafından incelenerek tespit olunur. YÜKLENİCİ'nin böyle bir yükümlülüğü bulunmuyorsa Kesin Kabul Komisyonu, Geçici Kabul sırasında iyi durumda ve kabule elverişli olduğu tespit edilmiş olan İşler'de Garanti Süresi içerisinde kullanımdan kaynaklı normal aşınma ve eksilmeden doğan durumlar haricinde, İş'in fen ve sanat kurallarına uygun yapılmamasından kaynaklanabilecek herhangi bir bozukluğun (ayıbın) veya Geçici Kabul'den sonra ortaya çıkan bir kusurun (ayıbın) olup olmadığını inceler. Garanti Süresi içerisinde YÜKLENİCİ'nin bütün yükümlülüklerini yerine getirmiş olduğu tespit edildiği ve kendisine yüklenebilecek ve Kesin Kabul'ü engelleyecek bir kusur ve eksiklik (ayıp) görülmediği takdirde Madde 30.9'da belirtilen şekilde 'Kesin Kabul Tutanağı' düzenlenir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.7.", "Garanti Süresi içerisinde, sorumluluğu YÜKLENİCİ'ye atfedilemeyecek bir kusur veya eksiklik (ayıp) tespit edilmişse bu da Kesin Kabul Tutanağı'nda ayrıca belirtilir. İş'in Kesin Kabulü'ne engel herhangi bir durum tespit edildiği takdirde, kabulü engelleyen kusur ve eksikler (ayıplar) Kabul Komisyonu tarafından ayrı bir tutanakla tespit edilir ve Kesin Kabul işlemi yapılmaksızın kusur ve eksiklerin giderilmesi için belirli bir süre belirlenir. Kusur ve eksiklerin YÜKLENİCİ tarafından Sözleşme'ye uygun olarak giderildiği İŞVEREN tarafından tespit edildiğinde kabul işlemi sonuçlandırılır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.8.", "YÜKLENİCİ, Garanti Süresi veya Madde 30.7'de sözü edilen süre sonunda, İŞVEREN'in kabul edebileceği gecikmeler dışında, İş'i Sözleşme hükümlerine göre Kesin Kabule elverişli duruma getirmemiş ve bu yüzden Ana İş Programı'nda bir gecikmeye yol açmış ise İŞVEREN, YÜKLENİCİ nam ve hesabına Kusurları Giderme hakkını saklı tutar.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.9.", "İşler'in Sözleşme'ye uygun olarak, İŞVEREN'i ve İDARE'yi tamamen tatmin edecek şekilde tamamlanmasının ardından İŞVEREN, kaşeli ve imzalı bir 'Kesin Kabul Tutanağı' düzenleyecektir. Bu tutanakta YÜKLENİCİ'nin, İşler'i ifa ve tamamlamaya ilişkin yükümlülüklerini yerine getirdiği tarih ile Kusur Giderme işlemlerinin Sözleşme'ye uygun olarak, İŞVEREN'i tatmin edecek şekilde gerçekleştirdiği tarihler belirtilecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "30.10.", "TARAFLAR, Kesin Kabul Tutanağı düzenlenene kadar, Sözleşme kapsamında bulunmasına rağmen henüz tamamlayamadıkları İş ve yerine getiremedikleri yükümlülükleri nedeniyle sorumlu olmaya devam ederler ve bu yükümlülüklerin tabiatına göre Sözleşme, TARAFLAR arasında geçerli kalmaya devam eder.");
                    break;

                case 31:
                    AddSectionHeader(body, "31.", "GARANTİ SÜRESİ VE BAKIM / ONARIM SORUMLULUĞU");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "31.1.", $"İşbu Sözleşme kapsamında Geçici Kabul'ü yapılan İşler; Malzeme, imalat, montaj ve işçilik hatalarının giderildiğine dair Geçici Kabul Tutanağı'nın imzalandığı tarihten itibaren {sozlesme.KesinKabulSuresiGun} gün süre ile ancak her halükarda İDARE tarafından Proje'nin yapım işlerinin Kesin Kabül'ü tamamlanana kadar bu Sözleşme kapsamında YÜKLENİCİ'nin sorumluluğu ve garantisi kapsamında olacaktır ('Garanti Süresi'). Ancak işbu Sözleşme ve Eklerinde belirtilen alt yüklenici garanti sürelerinin yukarıdaki sürelerden daha uzun olması durumunda alt yüklenici garanti süreleri geçerli olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "31.2.", "Yapılan İşler'de herhangi bir kusur / hata (ayıbın) ortaya çıkması / tespit edilmesi halinde İŞVEREN, bu durumu YÜKLENİCİ'ye vakit geçirmeksizin yazılı olarak bildirecektir. YÜKLENİCİ, İŞVEREN tarafından kendisine bildirilen bahse konu hasarları / kusurları (ayıpları), yine bu bildirimde belirtilecek süre içinde, teknik gereklere uygun olarak gidermekle / onarmakla yükümlü olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "31.3.", "YÜKLENİCİ'nin bu yükümlülüğünü yerine getirmemesi halinde İŞVEREN, –tazminat ve bedel indirimi dahil- kanundan doğan diğer tüm hakları saklı kalmak kaydıyla, YÜKLENİCİ'ye göndereceği yazılı bildirimde belirtilen süre dahilinde de söz konusu aykırılığın giderilmemesi halinde bu İşler'i YÜKLENİCİ'in nam ve hesabına yapmaya ya da yaptırmaya tamamen yetkili olacaktır. Bu durumda Kesin Kabul işlemleri, bahse konu yükümlülükler YÜKLENCİ tarafından yerine getirilinceye kadar İŞVEREN'ce geri bırakılabilecek, YÜKLENİCİ nam ve hesabına yapılan veya yaptırılan işlerin bedeli YÜKLENİCİ'nin alacaklarından tahsil edilebilecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "31.4.", "Geçici Kabul Tutanağı'nın imzalandığı tarihten başlayarak 10 (on) yıllık sürenin bitiminden önceki herhangi bir zamanda, İşler'de ortaya çıkacak herhangi bir Gizli Kusur / Ayıp'tan doğacak tüm mali ve hukuki sorumluluk YÜKLENİCİ'ye ait olacaktır.'Gizli Kusur / Ayıp', İşler'in herhangi bir bölümünde, makul muayene ile ortaya çıkmamış olan kusur, başarısızlık, eksiklik, ihmal veya hata ve / veya arıza anlamına gelmektedir");
                    break;

                case 32:
                    AddSectionHeader(body, "32.", "İŞİN DEVRİ VE TEMLİK");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "32.1.", "YÜKLENİCİ, İŞVEREN'in önceden açık ve yazılı onayını almadıkça, İş'in tümünü ya da bir kısmını, kısmen veya tamamen üçüncü kişilere (başka Yüklenici(ler) / Taşeron(lar) / Alt Yüklenici(ler) devredemez / taşere edemez / yaptıramaz. Bu devir işlemine İŞVEREN tarafından önceden yazılı olarak izin verilmiş olsa dahi YÜKLENİCİ, İş'i devralan üçüncü kişilerin (başka Yüklenici(ler) / Taşeron(lar) / Alt Yüklenici(ler) yaptığı tüm faaliyet, iş ve kullandıkları Malzemeler'in, Sözleşme ve Ekleri'nin hüküm ve koşullarına uygunluğundan ve bunların sonuçlarından Sözleşme Süresi'nin sonuna kadar münhasıran sorumlu olmaya devam edecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "32.2.", "YÜKLENİCİ'nin Alt Yüklenicileri, İŞVEREN ile YÜKLENİCİ arasında imzalanan Sözleşme hükümlerine aynen uymakla yükümlü olacaklardır. İŞVEREN, YÜKLENİCİ'nin Alt Yüklenicileri ile hiçbir şekilde muhatap olmayacak, onların ve / veya personel ve / veya işçilerinin tüm faaliyet ve eylemlerinden tamamen ve Sözleşme'nin sonunda kadar YÜKLENİCİ sorumlu olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "32.3.", "YÜKLENİCİ, her türlü alacak ve hakedişlerini kısmen veya tamamen başkasına temlik ve ciro edemez, üzerlerine haciz / ihtiyati haciz, rehin, tedbir vb. bir takyidat konulmasına sebebiyet veremez. Temlik ettiği takdirde bu temlikin uygulanmasından doğacak her türlü hukuki sorumluluk YÜKLENİCİ 'ye ait olacak ve yapılan işlem İŞVEREN nezdinde bir hüküm ifade etmeyecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "32.4.", "İŞVEREN, işbu Sözleşme yürürlükte olduğu süre boyunca her zaman, YÜKLENİCİ'ye önceden yapacağı yazılı bir bildirimle ve fakat YÜKLENİCİ'nin herhangi bir sözlü veya yazılı izni / onayına tabi olmaksızın, Sözleşme'yi veya Sözleşme'den doğan hak ve yükümlülüklerini kısmen veya tamamen 3. bir şahsa veya 3. şahıslara devretme hak ve yetkisine sahip olacaktır. Bu doğrultuda İŞVEREN'in Sözleşme'den doğan tüm hak ve yükümlülükleri de hiçbir değişiklik olmaksızın sözü edilen 3. şahsa / şahıslara geçecektir. YÜKLENİCİ, Sözleşme'nin işbu Madde kapsamında devrolması konusunda herhangi bir itiraz ileri sürmeyeceğini şimdiden kabul, beyan ve taahhüt eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "32.5.", "YÜKLENİCİ firma hisselerinin, %50 (yüzdeelli)'sinden fazlasının herhangi üçüncü bir şahsa devredilecek olması veya YÜKLENİCİ'nin kontrolünün el değiştirmesine sebebiyet verebilecek herhangi bir durumun meydana gelmesi halinde, yapılması planlanan hisse devri ve yeni hissedarlar veya kontrolü elinde bulunduracak kişiler İŞVEREN'e bildirilecek / onayına sunulacaktır. YÜKLENİCİ, hisselerinin %50 (yüzdeelli)'sinden fazlasını İŞVEREN'in onayı olmaksızın herhangi üçüncü bir şahsa devretmesi veya YÜKLENİCİ'nin kontrolünün el değiştirmesine sebebiyet verebilecek herhangi bir durumun meydana gelmesi durumu, Sözleşme'nin üçüncü şahsa devri sayılacak ve İŞVEREN'in Sözleşme'yi, Madde 36.1.5'e göre fesih hakkı doğacaktır.");
                    break;

                case 33:
                    AddSectionHeader(body, "33.", "MÜCBİR SEBEPLER");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "33.1.", "Mücbir sebep halleri aşağıdakilerle sınırlı olmakla birlikte, mücbir sebebin gerçekleştiğinin kabulü için yetkili düzenleyici/idari makamlar (yurt içinde mahallin en büyük mülki makamlarınca, yurt dışında ise T.C. Konsolosluklarınca) tarafından mücbir sebebin varlığının resmi olarak ilan edilmesi gerekmektedir:\n- İŞVEREN'in ülke ekonomisindeki radikal değişiklikler sebebi ile ödeme güçlüğü içine girmesi ve İş'in yapılamaz hale gelmesi,\n- Terör eylemleri,\n- Umumi seferberlik veya İşyeri'nin bulunduğu şehri içine alan kısmi seferberlik ilan edilmesi ve harp hali,\n- İsyan, ayaklanma, ihtilal,\n- Patlama, yangın, deprem, sel, toprak kayması vb. doğal afetler\n- Radyasyon ya da radyoaktivite kontaminasyonu, nükleer yakıt ya da nükleer yakıt patlaması dolayısıyla nükleer atık, radyoaktif zehirli patlayıcılar ya da patlayıcı nükleer tesislerin benzer tehlikeli özellikleri");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "33.2.", "İşbu maddeye göre mücbir sebep sayılacak bir olayın varlığı halinde YÜKLENİCİ, öncelikle söz konusu mücbir sebep olayının nedenlerinin ortadan kaldırılması ve doğrudan veya dolaylı etkilerinin azaltılması ve yükümlülüklerinin ifasının devamı için gerekli önlemlerin alınması hususunda azami gayret gösterecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "33.3.", "Eğer İŞVEREN, münhasır takdir hakkı kendisinde kalmak kaydıyla, YÜKLENİCİ'nin söz konusu mücbir sebep olayının nedenlerinin ortadan kaldırılması ve doğrudan veya dolaylı etkilerinin azaltılması hususunda yeterli çaba göstermediği kanısına varır ise, YÜKLENİCİ'ye yazılı bildirimde bulunmak suretiyle, söz konusu mücbir sebep olayının nedenlerinin ortadan kaldırılması ve doğrudan veya dolaylı etkilerinin azaltılmasına ilişkin önlemleri, tüm risk ve masrafı YÜKLENİCİ'ye ait olmak üzere, bizzat kendisi alabilir veya üçüncü kişilere aldırtabilir. İşbu halde / uğurda yapılan tüm masraf ve uğranılacak zararlar YÜKLENİCİ'ye yapılacak ödemelerden kesinti yapılması ve / veya İŞVEREN'in talebine uygun olarak YÜKLENİCİ tarafından nakden ve defaten ödenecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "33.4.", "İşbu maddeye uygun olarak mücbir sebep olayının gerçekleşmesi halinde YÜKLENİCİ,\na) İşyeri'ndeki çalışmalarını kendi personeli ve o ana kadar yapılmış İşler'in emniyetini sağlayacak şekilde askıya alır; ve\nb) Mücbir sebep olayının meydana gelmesinden itibaren 24 (yirmidört) saat içinde yazılı olarak İŞVEREN'e mücbir sebebin ortaya çıkış tarihini, mahiyetini ve tahmini süresini bildirimde bulunur ve durumu, sebepleri ile detaylı olarak açıklar; ve\nc) Delil ve duruma destek olarak, mücbir sebep nedeniyle yaşanabilecek gecikmenin mahiyeti ve mücbir sebebin Sözleşme kapsamındaki yükümlülüklerinin ifası üzerindeki etkisini tevsik eden ve yetkili resmi/idari makamlarca (yurt içinde mahallin en büyük mülki makamlarınca, yurt dışında ise T.C. Konsolosluklarınca) usulüne göre onaylanmış belgeleri, emin bir iletişim aracı ile en kısa süre içinde, ancak her halükarda 20 (yirmi) günü aşmayacak şekilde, İŞVEREN'e teslim eder; ve\nd) Yükümlülükleri, mücbir sebep olayının etkilediğinden daha uzun süreli veya daha kapsamlı olarak askıya alınmaz; ve\ne) YÜKLENİCİ'nin mücbir sebep öncesinde tamamlamış olması gereken yükümlülüklerinden hiçbiri mücbir sebep dolayısıyla mazur görülmez; ve\nf) Yapılacak tüm süre uzatım talepleri, mücbir sebebin tahmini süresi ve YÜKLENİCİ'nin ifası mücbir sebep dolayısıyla askıya alınan İşler'e ilişkin yeni İş Programı'nı içerir; ve\ng) İŞVEREN, söz konusu gecikme veya askıya almanın öngörülmez, kontrol dışı ve YÜKLENİCİ'nin hata veya ihmali olmaksızın gerçekleştiği kanaatine varır,\nise yukarıdakilerin tümünün yerine getirilmiş olması kaydıyla, YÜKLENİCİ'nin mücbir sebep olayından etkilenen yükümlülüklerinin ifasını yerine getirmemesi mazur görülür; İŞVEREN gecikme veya askıya almanın süresini belirler ve söz konusu süre kadar YÜKLENİCİ'ye süre uzatımı verir. Mücbir sebep halinde YÜKLENİCİ'ye, sadece bu olayların İşler'in ifasına tesiri nispetinde bir süre uzatımı verilir. Mücbir sebep halinde YÜKLENİCİ'ye tanınacak tek hak süre uzatımı olup, YÜKLENİCİ bundan başka herhangi bir tazminat, ödeme vs. talebinde bulunmayacağını kabul, beyan ve taahhüt eder. YÜKLENİCİ, bunlar dışında mücbir sebep halinden etkilenmeyen tüm İşler'i sürdürmeye devam etmekle yükümlü olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "33.5.", "Mücbir sebep olayının süresinin 120 (yüzyirmi) günü aşması halinde, TARAFLAR'dan herhangi biri Sözleşme'yi haklı nedenle, herhangi bir tazminat vs. ödemeksizin, derhal ve bildirimsiz olarak feshedebilir. Böyle bir durumda Madde 26 ve Madde 36.3 hükümleri uygulanır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "33.6.", "Mücbir sebep olayının bitmesi ardından ve Sözleşme'nin Madde 33.5 uyarınca feshedilmemiş olması kaydıyla YÜKLENİCİ derhal, İşler'in ifasına devam edecektir.");
                    break;

                case 34:
                    AddSectionHeader(body, "34.", "CEZALAR");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.1.", "Ek – 05 Ana İş Programı'nda İşler'in aşamaları ile ilgili terminler belirtilmiştir. YÜKLENİCİ, bu aşamaların tamamlanma tarihlerinde oluşacak her türlü gecikme nedeniyle, gecikilen beher Gün için Sözleşme Bedeli'nin ilgili aşamaya karşılık gelen kısmının %0,4 (bindedört)'ü oranında gecikme cezasını ödemekle yükümlüdür. Bunun yanısıra İşler'in tümü Ek – 05 Ana İş Programı'nda belirtilen tarihte bitirilmediği takdirde gecikilen beher Gün için gerçekleşen toplam Sözleşme Bedeli'nin %0,4 (bindedört)'ü oranında gecikme cezası uygulanacaktır. Ancak YÜKLENİCİ, daha önceki aşamalarda gecikmiş olmasına rağmen İşler'in tümünü Ek – 05 Ana İş Programı'nda belirtilen tarihte bitirmiş olursa, İŞVEREN'in münhasır takdirine bağlı olmak ve İŞVEREN'in Sözleşme hükümlerince bu yönde hiçbir kat'i yükümlülüğü bulunmamak kaydıyla daha önce uygulanmış gecikme cezaları YÜKLENİCİ'ye iade edilebilir. Gecikme cezalarının azami oranı Sözleşme Bedelinin %30 (yüzde otuz)'u ile sınırlıdır. Gecikme cezalarının toplamı Sözleşme Bedeli'nin %30 (yüzde otuz)'u geçmesi durumunda İŞVEREN, münhasır takdirine bağlı olmak ve Madde 36.1'deki hakları saklı kalmak kaydıyla; uygulanmakta olan günlük gecikme cezası oranını % 0,8 (bindesekiz)'e çıkararak YÜKLENİCİ'nin İşler'in ifasına devam etmesini isteyebilir veya Madde 36.1'deki seçimlik haklarından herhangi birini kullanabilir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.2.", "Bu madde kullanılmamıştır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.3.", "Bu madde kullanılmamıştır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.4.", "YÜKLENİCİ, Madde 14 hükümlerine istinaden, İşler'in süresinde tamamlanması için İşyeri'nde bulundurmakla yükümlü olduğu asgari Ekipmanı bulundurmaması halinde, söz konusu Ekipman'ın İşyeri'nde bulunmadığı beher Gün için Ekipman başına 3,000 TL (üçbinTürkLirası) tutarında ceza ödemekle yükümlüdür.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.5.", "Bu madde kullanılmamaıştır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.8.", "Bu madde kullanılmamıştır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.9.", "Bu madde kullanılmamıştır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.10.", "Geçici Kabul Komisyonu'nun, Madde 30.2 kapsamında tespit ettiği Geçici Kabul eksiklikleri ve kusurları, YÜKLENİCİ tarafından tutanakta bildirilen tarih itibariyle giderilmemiş olursa; YÜKLENİCİ, bu tarihten sonra eksikliklerin giderilmesine kadar geçecek beher Gün için, işbu Sözleşme Bedeli'nin %0,2 (bindeiki)'si oranında ceza ödemekle yükümlüdür.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "34.11.", "Kesin Kabul Komisyonu'nun, Madde 30.7 kapsamında tespit ettiği Kesin Kabul eksiklikleri ve kusurları, YÜKLENİCİ tarafından tutanakta bildirilen süre içerisinde giderilmemiş olursa; YÜKLENİCİ, bu sürenin bitiminden sonra eksikliklerin giderilmesine kadar geçecek beher Gün için, işbu Sözleşme Bedeli'nin %0,2 (bindeiki)'si oranında ceza ödemekle yükümlüdür.");
                    break;

                case 35:
                    AddSectionHeader(body, "35.", "İŞLERİN GEÇİCİ OLARAK DURDURULMASI");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "35.1.", "İŞVEREN, YÜKLENİCİ'ye sebeplerini önceden yazılı olarak bildirmek şartıyla, İşler'in bir kısmını veya tamamını herhangi bir zamanda erteleyebilir veya durdurabilir. Bu durumda işin durma noktasına kadar tedarik edilen Malzemeler, yapılan imalatlar ve işçiliklerin bedelleri, Sözleşme hükümlerine uygun olarak hakedişe bağlanmak suretiyle YÜKLENİCİ'ye ödenebilir. YÜKLENİCİ bunlar dışında İşler'in ertelenmesi / durdurulması dolayısıyla İŞVEREN'den herhangi bir ek bedel / ödeme talep edemez ve İşler'in geçici olarak durdurulması, TARAFLAR'ı, Sözleşme'deki diğer yükümlülüklerini yerine getirmekten men etmez.");
                    break;

                case 36:
                    AddSectionHeader(body, "36.", "SÖZLEŞMENİN FESHİ VE SONUÇLARI");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "36.1.1.", "YÜKLENİCİ'nin Sözleşme ve / veya Ekleri hükümlerinden herhangi birine uymaması veya ihlal etmesi veya İŞVEREN'in Sözleşme'nin uygulanması ile ilgili vereceği talimatlara ve / veya Yürürlükteki Mevzuat hükümlerine riayet etmemesi durumunda; veya");
                    AddNumberedParagraph(body, "36.1.2.", "YÜKLENİCİ'nin Madde 9 hükümleri uyarınca İşler'in ifasına zamanında başlamaması veya İşler'in ifasından vazgeçmesi; veya");
                    AddNumberedParagraph(body, "36.1.3.", "YÜKLENİCİ'nin İşler'in herhangi bir bölümünü veya tamamını, Sözleşme ve Ekleri'nde belirtilen sürelerde tamamlamaması veya İŞVEREN'in münhasır takdirine bağlı olmak üzere tamamlayamayacağına kanaat getirilmesi durumunda; veya");
                    AddNumberedParagraph(body, "36.1.4.", "YÜKLENİCİ'nin iflası, iflas erteleme talebi, tasfiyesi, kayyum atanması vs. bir nedenle yönetsel yetkilerini kaybetmesi (birleşme ya da yeniden yapılanma amaçları için gönüllü tasfiye dışında) ve / veya borçlarını ödemede acze düşmesi veya daha sonra alacaklılarıyla anlaşmaya varsa bile, resmi kurumlar nezdinde aleyhinde haciz veya iflasa ilişkin takip başlatılması veya Malzemeler'in ve / veya Ekipmanlar'ın ya da taahhütlerinin herhangi bir kısmı için alıcı belirlendiyse veya borcu sonucunda benzer bir işleme maruz kalması halinde; veya");
                    AddNumberedParagraph(body, "36.1.5.", "YÜKLENİCİ'nin Sözleşme'nin hükümlerine aykırı olacak şekilde Sözleşme'yi veya Sözleşme'deki herhangi bir hakkı ya da menfaatini temlik ya da devretmesi halinde,");
                    AddNumberedParagraph(body, "36.1.6.", "İŞVEREN, YÜKLENİCİ'ye ihlali bildiren ve durumun düzeltilmesini veya telafisini isteyen yazılı bir ihtarda bulunur. Eğer YÜKLENİCİ, işbu ihtarda belirtilecek süre içinde durumu düzeltemez/ telafi edemez ya da söz konusu durumu düzeltmek/telafi etmek için gerekli tedbirleri aldığına dair yeterli kanıt sunamazsa; İŞVEREN, Sözleşme'ye aykırı eksik ve / veya ayıplı İşler'i, tüm risk, masraf ve sorumluluğu YÜKLENİCİ'ye ait olmak üzere (YÜKLENİCİ nam ve hesabına) kendi elemanlarına veya 3. şahıslara yaptıracağı gibi, Sözleşme'yi kısmen veya tamamen, diğer her türlü talep, dava, tazminat ve müracaat hakkı saklı kalmak kaydıyla, derhal ve haklı nedenle feshetme hakkına sahiptir. İŞVEREN'in Sözleşme'yi fesih yoluna gitmesi ya da Sözleşme'ye aykırı eksik ve / veya ayıplı İşler'i YÜKLENİCİ nam ve hesabına kendi elemanlarına veya 3. şahıslara yaptırma hakkını kullanması durumlarında, bu işlerin yaptırılmasından kaynaklanan tüm masrafları ve bu nedenle uğranılan tüm zararları YÜKLENİCİ, İŞVEREN tarafından yapılan yazılı bildirimi müteakip 15 (onbeş) gün içerisinde nakden ve defaten İŞVEREN'e ödemekle yükümlüdür. Bundan başka İŞVEREN, takdir hakkı münhasıran kendine ait olmak üzere, söz konusu masraf ve zararları, (varsa) YÜKLENİCİ'ye yapılacak ödemelerden keserek karşılayabilir. Ayrıca İŞVEREN, söz konusu masraf ve zararlar YÜKLENİCİ tarafından karşılanıncaya kadar, İşler'in ifası için İnşaat Sahası'nda bulunan YÜKLENİCİ'ye ait her türlü Ekipmanı muhafaza altına alma hakkına sahiptir.");
                    AddNumberedParagraph(body, "36.1.7.", "Bir sona erdirme bildiriminde bulunulması halinde, bu Sözleşme Madde 36.1.7 hükümlerine uygun olarak sona erdirilecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "36.2.", "İŞVEREN, YÜKLENİCİ tarafından İş'in ifasına devam edildiği sürede, onun çalışmalarından dolayı, İDARE'ce tahakkuk ettirilebilecek cezalar ile diğer kesinti ve zararların tamamı için YÜKLENİCİ'ye rücu etmek suretiyle İşler'i devam ettirmeye veya YÜKLENİCİ'nin işine son vermeye yetkili olacaktır.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "36.3.", "i. Proje'nin İŞVEREN'den kaynaklanmayan herhangi bir nedenle sona erdirilmesi / iptal edilmesi durumunda; İŞVEREN, YÜKLENİCİ'ye önceden yazılı olarak bildirmek kaydı ile Sözleşme'yi tek taraflı ve tazminatsız olarak sona erdirebilir.\nii. İŞVEREN, İşlerin devamı süresince herhangi bir safhada İşler'in yapılmasından vazgeçerek İşler'i Sözleşme'de belirtilen şart ve şekilde durdurabilir ve işbu Sözleşme'yi tek taraflı, tazminatsız ve derhal etkili olacak şekilde feshedebilir. YÜKLENİCİ, İŞVEREN'in bu hakkını, başka hangi ad altında olursa olsun, hiçbir itiraz ileri sürmeksizin kabul edeceğini şimdiden beyan ve taahüt eder.\nİşbu Madde 36'da yazılan haklar, İŞVEREN'in kanunlardan doğan ve Sözleşme'de belirtilen diğer haklarını hiçbir şekilde sınırlamaz ve / veya ortadan kaldırmaz.");
                    break;

                case 37:
                    AddSectionHeader(body, "37.", "VERGİ, RESİM VE HARÇLAR");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "37.1.", "Aksi Sözleşme'de açıkça belirtilmediği sürece, İşler'in ifası ile ilgili olarak doğacak her türlü vergi, stopaj, resim, harç (noter harçları dahil), ücret, sosyal sigorta ödemeleri ile Sözleşme'nin imzalanması, uzatılması, uygulanması ve / veya devrinden doğacak stopaj ve bu sayılanlarla sınırlı olmamak üzere diğer her türlü vergi, resim, harç vb. mali ve vergisel yükümlülüklerin zamanında ve eksiksiz olarak ödenmesinden münhasıran YÜKLENİCİ sorumlu olacaktır. Ödemelere ilişkin tüm belge ve kayıtlar talebi halinde derhal İŞVEREN'e ibraz edilecektir.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "37.2.", GetVergiDescription(sozlesme));
                    break;

                case 38:
                    AddSectionHeader(body, "38.", "FİKRİ HAKLAR VE GİZLİLİK");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "38.1.", "YÜKLENİCİ, İşler'in ifası nedeniyle, İŞVEREN'e temin ve teslim etmiş olduğu bilgi ve belgelerin mülkiyetinin İŞVEREN'e geçtiğini ve bu bilgi ve belgelerin içerdiği fikri mülkiyet haklarının da, ek bir bedel ödenmesine gerek kalmaksızın İŞVEREN'e ait olacağını kabul, beyan ve taahhüt eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "38.2.", "YÜKLENİCİ, İŞVEREN tarafından sağlanan teknik belgelerin Fikri ve Sınai mülkiyetinin korunması açısından İŞVEREN ile aynı yasal sorumluluk ve sözleşmesel yükümlülüğe sahiptir. YÜKLENİCİ, Sözleşme nedeniyle öğrendiği, İŞVEREN'e ait her tür bilgi ve belgeyi gizli tutmayı, üçüncü kişilerle herhangi bir şekilde paylaşmamayı ve Sözleşme dışı başka bir amaçla kullanmamayı kabul, beyan ve taahhüt eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "38.3.", "YÜKLENİCİ, işbu Madde 38'e konu yükümlülüklerinin Sözleşme'nin -her ne şekilde olursa olsun- sona ermesi halinde dahi, herhangi bir süre sınırlandırmasına tabi olmaksızın geçerli olarak yürürlükte kalmaya devam edeceğini kabul, beyan ve taahhüt eder. Bahse konu yükümlülüklerin, kısmen veya tamamen, YÜKLENİCİ ve / veya personeli veya YÜKLENİCİ'nin nam ve hesabına hareket eden tüm gerçek veya tüzel kişiler tarafından ihlal edilmesi halinde İŞVEREN, Sözleşme'yi hiçbir ihtar ve ihbara gerek kalmaksızın tek taraflı ve tazminatsız olarak feshedebileceği gibi YÜKLENİCİ, İŞVEREN'in bu nedenle uğradığı her türlü zararı tazmin etmeyi ve bununla birlikte Sözleşme Bedeli'nin %15'ini cezai şart olarak İŞVEREN'e ödemeyi bila kaydı şart ve gayrı kabili rücu kabul, beyan ve taahhüt eder.");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "38.4.", "İşler'in ifası sırasında kullanılacak bilgisayar yazılımlarına ait lisanslar, YÜKLENİCİ tarafından temin edilecektir. Lisanssız yazılım kullanıldığının ya da lisans kapsamında belirtilen kopya sayısından daha fazla sayıda kopyalama yapıldığının tespiti durumunda; YÜKLENİCİ, İŞVEREN'in bu nedenle uğradığı her türlü zararı tazmin etmeyi ve bununla birlikte Sözleşme Bedeli'nin %15'ini cezai şart olarak İŞVEREN'e ödemeyi bila kaydı şart ve gayrı kabili rücu kabul, beyan ve taahhüt eder.");
                    break;

                case 39:
                    AddSectionHeader(body, "39.", "SÖZLEŞMENİN YORUMU, YÜKLENİCİ'NİN KABULÜ");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "39.1.", "YÜKLENİCİ'nin, Sözleşme'yi müzakere, kabul ve imza ederken basiretli bir iş insanı gibi hareket ettiği ve İşler'i yapmaya ve Sözleşme'den doğan tüm borçlarını yerine getirmeye muktedir olduğu öncelikle kabul edildiğinden, İşler'in ihtiva ettiği zanaat veya zanaatlarda mutat olan tabirlerin veya ifadelerin yanlış tefsir edilmesi gibi sebeplerle, Sözleşme'de herhangi bir değişikliğe müsaade edilmeyecektir. Herhangi bir değişiklik halinde YÜKLENİCİ, bu değişiklikten meydana gelen her türlü zarar, ziyan, gecikme tazminatı, munzam zarar / masraf ve sair neticelerden münhasıran kendisinin sorumlu olacağını kabul, beyan ve taahhüt eder.");
                    break;

                case 40:
                    AddSectionHeader(body, "40.", "HAKLARDAN FERAGAT");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "40.1.", "YÜKLENİCİ'nin Sözleşme'ye aykırı davranması halinde, İŞVEREN'in bu aykırılığa itiraz etmemesi veya yasal bir talepte bulunmaması veya İŞVEREN'in, Sözleşme'nin herhangi bir hükmünü uygulamada ihmal, tehir, gecikme veya müsamaha göstermesi, hiçbir şekilde bu aykırılığa muvafakat edildiği veya yasal veya Sözleşme'ye bağlı talep haklarından feragat edildiği şeklinde yorumlanamaz.");
                    break;

                case 41:
                    AddSectionHeader(body, "41.", "HÜKÜMLERİN AYRILIĞI");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "41.1.", "İşbu Sözleşme'nin hükümlerinden herhangi birinin geçersiz veya uygulanamaz olması halinde Sözleşme diğer hükümleriyle birlikte TARAFLAR için geçerli ve bağlayıcı olmaya devam edecek olup, gerekli düzenlemeler yazılı protokol ile yapılacaktır.");
                    break;

                case 42:
                    AddSectionHeader(body, "42.", "UYUŞMAZLIKLARIN ÇÖZÜMÜ, YETKİLİ MAHKEME VE UYGULANACAK HUKUK");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "42.1.", "İşbu Sözleşme'nin uygulanmasından ve yorumlanmasından doğabilecek olan uyuşmazlıklarda TARAFLAR, uyuşmazlığı öncelikle iyi niyet çerçevesinde ve uzlaşma yolu ile ortadan kaldırmaya gayret gösterecektir. TARAFLAR'dan herhangi birinin uyuşmazlığın ortaya çıkmasına ilişkin diğerine yapacağı yazılı bildirimi müteakip 20 (yirmi) gün içerisinde TARAFLAR bir araya gelerek uyuşmazlığı iyi niyet çerçevesinde çözümlemeye çalışacaklardır. Uyuşmazlığın bu şekil ve sürede ortadan kaldırılamaması durumunda takip eden 15 (onbeş) gün içerisinde TARAFLAR'dan her biri uyuşmazlığın meydana geldiği konuda uzman ve otorite kabul edilen 1 er adet bilirkişi atayacak ve atanan bu bilirkişiler tarafından 3. bir bilirkişi seçilerek \"Bilirkişi Heyeti\" oluşturulacaktır. Bilirkişi Heyeti, teşkilini müteakip 15 (onbeş) gün içerisinde, uzlaşmazlık konusunu değerlendirecek ve buna ilişkin bir rapor hazırlayarak çözüm önerilerini TARAFLAR'a bildirecektir. Bu şekil ve sürede hazırlanarak TARAFLAR'a tebliğ edilen Bilirkişi Heyeti raporunun TARAFLAR'dan en az biri tarafından kabul görmemesi ve uyuşmazlığın devamı durumunda, uyuşmazlığın çözümü için münhasıran Ankara (Merkez) Mahkemeleri ve İcra Daireleri yetkili olacaktır. İşbu Sözleşme'ye uygulanacak hukuk, kanunlar ihtilafı kuralları dikkate alınmaksızın, Türk Hukuku olacaktır.");
                    break;

                case 43:
                    AddSectionHeader(body, "43.", "BİLDİRİMLER");
                    AddEmptyParagraph(body);
                    AddNumberedParagraph(body, "43.1.", "Sözleşme uyarınca yapılması gereken bütün bildirimler ve her türlü muhaberat TARAFLAR'ın Sözleşme Madde 1'de belirtilen adreslerine yapılacaktır. Bu adreslere yapılacak her türlü tebligat, kanuni ikametgahlarına yapılmış tebligat olarak kabul edilecektir. TARAFLAR arasında yollanan herhangi bir mesaj veya bildirimler iadeli taahhütlü posta şeklinde olur ve tebliği tarihinden itibaren ilgili tarafa yapılmış sayılır. TARAFLAR'ın İşyeri'ndeki temsilcilerine verilmiş yazılı bildirimler de yasal adreslere yapılmış tebligatlar olarak addedilecektir. TARAFLAR, söz konusu adreslerinde herhangi bir değişiklik olması durumunda, yeni tebligat adresini diğer TARAF'a en geç 5 (beş) gün içerisinde yazılı olarak bildirecektir. TARAFLAR'dan herhangi biri adres değişikliğini diğer TARAF'a yazılı olarak bildirmediği sürece, bu adreslere yapılan tebligatların yasal olarak usulüne uygun yapılmış ve geçerli olacağını kabul, beyan ve taahhüt eder.");
                    break;

                case 44:
                    AddSectionHeader(body, "44.", "SON HÜKÜM");
                    AddEmptyParagraph(body);
                    var finalText = $"Toplam 44 (kırkdört) maddeden oluşan işbu Sözleşme TARAFLAR'ca 1 (bir) nüsha olarak {sozlesme.SozlesmeImzaTarihi:dd.MM.yyyy} tarihinde tanzim ve imza edilmiş ve işbu Sözleşme Madde 5 hükümleri saklı kalmak kaydıyla, imzalandığı tarihten itibaren yürürlüğe girmiştir. Sözleşme'nin ıslak imzalı nüshası İŞVEREN tarafından muhafaza edilecek olup fotokopisi YÜKLENİCİ'ye verilecektir.";
                    AddNumberedParagraph(body, "44.1.", finalText);
                    break;
            }
        }

        private void AddFinalSignatureSection(Body body, Sozlesme sozlesme)
        {
            AddEmptyParagraph(body);
            AddEmptyParagraph(body);

            var signatureTable = new Table();
            var tableProps = new TableProperties();
            tableProps.Append(new TableBorders(
                new TopBorder() { Val = BorderValues.Single, Size = 4 },
                new BottomBorder() { Val = BorderValues.Single, Size = 4 },
                new LeftBorder() { Val = BorderValues.Single, Size = 4 },
                new RightBorder() { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder() { Val = BorderValues.Single, Size = 4 }
            ));
            tableProps.Append(new TableWidth() { Width = "0", Type = TableWidthUnitValues.Auto });
            signatureTable.Append(tableProps);

            var signatureRow = new TableRow();

            // Contractor signature cell
            var contractorCell = new TableCell();
            contractorCell.Append(new TableCellProperties(new TableCellWidth() { Type = TableWidthUnitValues.Dxa, Width = "4500" }));
            contractorCell.Append(new Paragraph(
                new ParagraphProperties(new Justification() { Val = JustificationValues.Center }),
                new Run(new RunProperties(new Bold()), new Text("YÜKLENİCİ"))
            ));
            contractorCell.Append(new Paragraph(
                new ParagraphProperties(new Justification() { Val = JustificationValues.Center }),
                new Run(new RunProperties(new Bold()), new Text(sozlesme.Sirket?.Ad?.ToUpper() ?? ""))
            ));

            // Add signature spaces
            for (int i = 0; i < 8; i++)
            {
                contractorCell.Append(new Paragraph(new Run(new Text(""))));
            }

            // Employer signature cell
            var employerCell = new TableCell();
            employerCell.Append(new TableCellProperties(new TableCellWidth() { Type = TableWidthUnitValues.Dxa, Width = "4500" }));
            employerCell.Append(new Paragraph(
                new ParagraphProperties(new Justification() { Val = JustificationValues.Center }),
                new Run(new RunProperties(new Bold()), new Text("İŞVEREN"))
            ));
            employerCell.Append(new Paragraph(
                new ParagraphProperties(new Justification() { Val = JustificationValues.Center }),
                new Run(new RunProperties(new Bold()), new Text(sozlesme.Proje?.Musteri?.Unvan?.ToUpper() ?? ""))
            ));

            // Add signature spaces
            for (int i = 0; i < 8; i++)
            {
                employerCell.Append(new Paragraph(new Run(new Text(""))));
            }

            signatureRow.Append(contractorCell, employerCell);
            signatureTable.Append(signatureRow);
            body.Append(signatureTable);
        }

        #region Helper Methods
        private void AddContractSummaryRow(Table table, string label, string value, bool isHeader = false)
        {
            var row = new TableRow();
            // Label cell
            var labelCell = new TableCell();
            var labelProps = new TableCellProperties();
            labelProps.Append(new TableCellWidth() { Type = TableWidthUnitValues.Dxa, Width = "3500" });
            if (isHeader)
            {
                labelProps.Append(new Shading() { Val = ShadingPatternValues.Clear, Fill = "E7E6E6" });
            }
            labelCell.Append(labelProps);
            var labelPara = new Paragraph();
            var labelRun = new Run();
            if (isHeader)
                labelRun.Append(new RunProperties(new Bold()));
            labelRun.Append(new Text(label));
            labelPara.Append(labelRun);
            labelCell.Append(labelPara);
            // Value cell
            var valueCell = new TableCell();
            var valueProps = new TableCellProperties();
            valueProps.Append(new TableCellWidth() { Type = TableWidthUnitValues.Dxa, Width = "6500" });
            if (isHeader)
            {
                valueProps.Append(new Shading() { Val = ShadingPatternValues.Clear, Fill = "E7E6E6" });
            }
            valueCell.Append(valueProps);
            var valuePara = new Paragraph();
            var valueRun = new Run();
            if (isHeader)
                valueRun.Append(new RunProperties(new Bold()));
            valueRun.Append(new Text(value ?? ""));
            valuePara.Append(valueRun);
            valueCell.Append(valuePara);
            row.Append(labelCell, valueCell);
            table.Append(row);
        }

        private void AddSectionHeader(Body body, string number, string title)
        {
            var para = new Paragraph();
            para.Append(new ParagraphProperties(new ParagraphStyleId() { Val = "SectionHeader" }));
            var run = new Run();
            run.Append(new RunProperties(new Bold()));
            run.Append(new Text(number));
            run.Append(new TabChar());
            run.Append(new Text(title));
            para.Append(run);
            body.Append(para);
        }

        private void AddSubsectionHeader(Body body, string number, string title)
        {
            var para = new Paragraph();
            para.Append(new ParagraphProperties(new ParagraphStyleId() { Val = "Subsection" }));
            var run = new Run();
            run.Append(new RunProperties(new Bold()));
            run.Append(new Text(number));
            run.Append(new TabChar());
            run.Append(new Text(title));
            para.Append(run);
            body.Append(para);
        }

        private void AddNumberedParagraph(Body body, string number, string text)
        {
            var para = new Paragraph();
            para.Append(new ParagraphProperties(new ParagraphStyleId() { Val = "Normal" }));
            var run = new Run();
            run.Append(new Text(number));
            run.Append(new TabChar());
            run.Append(new Text(text));
            para.Append(run);
            body.Append(para);
        }

        private void AddTabParagraph(Body body, string label, string value)
        {
            var para = new Paragraph();
            para.Append(new ParagraphProperties(new ParagraphStyleId() { Val = "Normal" }));
            var run = new Run();
            run.Append(new Text(label));
            run.Append(new TabChar());
            run.Append(new Text(": "));
            run.Append(new Text(value));
            para.Append(run);
            body.Append(para);
        }

        private void AddParagraph(Body body, string text, string styleId, bool isBold = false)
        {
            var para = new Paragraph();
            if (!string.IsNullOrEmpty(styleId))
            {
                para.Append(new ParagraphProperties(new ParagraphStyleId() { Val = styleId }));
            }
            var run = new Run();
            if (isBold)
            {
                run.Append(new RunProperties(new Bold()));
            }
            run.Append(new Text(text));
            para.Append(run);
            body.Append(para);
        }

        private void AddCenteredParagraph(Body body, string text, string styleId, bool isBold = false)
        {
            var para = new Paragraph();
            var paraProps = new ParagraphProperties(new Justification() { Val = JustificationValues.Center });
            if (!string.IsNullOrEmpty(styleId))
            {
                paraProps.Append(new ParagraphStyleId() { Val = styleId });
            }
            para.Append(paraProps);
            var run = new Run();
            if (isBold)
            {
                run.Append(new RunProperties(new Bold()));
            }
            run.Append(new Text(text));
            para.Append(run);
            body.Append(para);
        }

        private void AddEmptyParagraph(Body body)
        {
            body.Append(new Paragraph(new Run(new Text(""))));
        }

        private void AddPageBreak(Body body)
        {
            body.Append(new Paragraph(new Run(new Break() { Type = BreakValues.Page })));
        }

        // FIXED: Data helper methods - Updated to use correct property names and Sirket relationship
        private string GetYukleniciDetayBilgileri(Sozlesme sozlesme)
        {
            // FIXED: Use contractor details from Sirket relationship instead
            return GetContractorDetails(sozlesme);
        }

        private string GetContractorDetails(Sozlesme sozlesme)
        {
            if (sozlesme.Sirket == null)
                return "";

            var details = new List<string>();

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciAdres))
                details.Add($"Adres: {sozlesme.YukleniciAdres}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciTelefon))
                details.Add($"Telefon: {sozlesme.YukleniciTelefon}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciEmail))
                details.Add($"E-posta: {sozlesme.YukleniciEmail}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciVergiNo))
                details.Add($"Vergi No: {sozlesme.YukleniciVergiNo}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciVergiDaire))
                details.Add($"Vergi Dairesi: {sozlesme.YukleniciVergiDaire}");

            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciMersisNo))
                details.Add($"MERSİS No: {sozlesme.YukleniciMersisNo}");

            return string.Join(" | ", details);
        }

        private string GetYukleniciVergiInfo(Sozlesme sozlesme)
        {
            if (!string.IsNullOrWhiteSpace(sozlesme.YukleniciVergiDaire) && !string.IsNullOrWhiteSpace(sozlesme.YukleniciVergiNo))
                return $"{sozlesme.YukleniciVergiDaire} / {sozlesme.YukleniciVergiNo}";

            return "V.D. / Vergi No";
        }

        private string GetIsverenVergiInfo(Sozlesme sozlesme)
        {
            // You can expand this to get employer tax info from project/customer if available
            return "V.D. / Vergi No";
        }

        private string GetIdareInfo(Sozlesme sozlesme)
        {
            return sozlesme.Proje?.Musteri?.Unvan ?? "İdare";
        }

        private string GetEnumDisplayName(Enum enumValue)
        {
            if (enumValue == null) return "";
            var field = enumValue.GetType().GetField(enumValue.ToString());
            var attribute = field?.GetCustomAttributes(typeof(DisplayAttribute), false)
                .FirstOrDefault() as DisplayAttribute;
            return attribute?.Name ?? enumValue.ToString();
        }

        private string GetCurrencySymbol(Domain.Enums.EnumDovizTuru dovizTuru)
        {
            return dovizTuru switch
            {
                Domain.Enums.EnumDovizTuru.USD => "USD",
                Domain.Enums.EnumDovizTuru.EUR => "EUR",
                Domain.Enums.EnumDovizTuru.GBP => "GBP",
                Domain.Enums.EnumDovizTuru.TRY => "TL",
                _ => "TL"
            };
        }

        private string GetCurrencyName(Domain.Enums.EnumDovizTuru dovizTuru)
        {
            return dovizTuru switch
            {
                Domain.Enums.EnumDovizTuru.USD => "Amerikan Doları",
                Domain.Enums.EnumDovizTuru.EUR => "Euro",
                Domain.Enums.EnumDovizTuru.GBP => "İngiliz Sterlini",
                Domain.Enums.EnumDovizTuru.TRY => "Türk Lirası",
                _ => "Türk Lirası"
            };
        }

        private string NumberToWords(decimal number)
        {
            var wholeNumber = (long)Math.Floor(number);
            if (wholeNumber == 0) return "sıfır";

            var ones = new[] { "", "bir", "iki", "üç", "dört", "beş", "altı", "yedi", "sekiz", "dokuz" };
            var tens = new[] { "", "", "yirmi", "otuz", "kırk", "elli", "altmış", "yetmiş", "seksen", "doksan" };
            var teens = new[] { "on", "onbir", "oniki", "onüç", "ondört", "onbeş", "onaltı", "onyedi", "onsekiz", "ondokuz" };

            if (wholeNumber < 10)
                return ones[wholeNumber];
            else if (wholeNumber < 20)
                return teens[wholeNumber - 10];
            else if (wholeNumber < 100)
                return tens[wholeNumber / 10] + (wholeNumber % 10 > 0 ? ones[wholeNumber % 10] : "");
            else if (wholeNumber < 1000)
            {
                var hundreds = wholeNumber / 100;
                var remainder = wholeNumber % 100;
                var result = (hundreds == 1 ? "yüz" : ones[hundreds] + "yüz");
                if (remainder > 0)
                    result += NumberToWords(remainder);
                return result;
            }
            else if (wholeNumber < 1000000)
            {
                var thousands = wholeNumber / 1000;
                var remainder = wholeNumber % 1000;
                var result = (thousands == 1 ? "bin" : NumberToWords(thousands) + "bin");
                if (remainder > 0)
                    result += NumberToWords(remainder);
                return result;
            }
            else if (wholeNumber < 1000000000)
            {
                var millions = wholeNumber / 1000000;
                var remainder = wholeNumber % 1000000;
                var result = (millions == 1 ? "birmilyon" : NumberToWords(millions) + "milyon");
                if (remainder > 0)
                    result += NumberToWords(remainder);
                return result;
            }
            return wholeNumber.ToString();
        }

        // FIXED: Financial description methods - Updated to use correct calculated property names
        private string GetAvansDescription(Sozlesme sozlesme)
        {
            if (sozlesme.AvansTutariYuzde <= 0)
                return "İşlerin tamamlanması sonrasında düzenlenecek hakedişe istinaden ödeme yapılacaktır.";

            var avansAmount = sozlesme.SozlesmeBedeli * sozlesme.AvansTutariYuzde / 100;
            return $"%{sozlesme.AvansTutariYuzde.ToString("N2", _culture)} ({avansAmount.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})";
        }

        private string GetAvansKesintisiDescription(Sozlesme sozlesme)
        {
            if (sozlesme.AvansKesintisiYuzde <= 0)
                return "İşlerin ifası sırasında düzenlenecek ilk hakedişten nakden kesilecektir.";

            return $"%{sozlesme.AvansKesintisiYuzde.ToString("N2", _culture)} oranında avans kesintisi uygulanacaktır.";
        }

        private string GetIhzaratDescription(Sozlesme sozlesme)
        {
            if (sozlesme.IhzaratMiktariYuzde <= 0)
                return "İhzarat Verilmeyecektir.";

            return $"%{sozlesme.IhzaratMiktariYuzde.ToString("N2", _culture)} oranında ihzarat kesilecektir.";
        }

        private string GetAvansTeminatDescription(Sozlesme sozlesme)
        {
            if (sozlesme.AvansTeminatMektubuMiktari <= 0)
                return "Avans Teminat Mektubu, çeki veya senedi alınmayacaktır.";

            return $"{sozlesme.AvansTeminatMektubuMiktari.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} - {sozlesme.AvansTeminatMektubuSuresiGun} gün";
        }

        private string GetKesinTeminatDescription(Sozlesme sozlesme)
        {
            if (sozlesme.KesinTeminatMektubuMiktari <= 0)
                return "Kesin Teminat Mektubu, çeki veya senedi alınmayacaktır.";

            return $"{sozlesme.KesinTeminatMektubuMiktari.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} - {sozlesme.KesinTeminatMektubuSuresiGun} gün";
        }

        private string GetNakitTeminatDescription(Sozlesme sozlesme)
        {
            if (sozlesme.NakitTeminatYuzde <= 0)
                return "Nakit teminat kesintisi yapılmayacaktır.";

            var nakitAmount = sozlesme.SozlesmeBedeli * sozlesme.NakitTeminatYuzde / 100;
            return $"%{sozlesme.NakitTeminatYuzde.ToString("N2", _culture)} ({nakitAmount.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})";
        }

        // FIXED: Updated to use DamgaVergisiTutari instead of DamgaVergisi
        private string GetDamgaVergisiDescription(Sozlesme sozlesme)
        {
            if (sozlesme.DamgaVergisiTutari <= 0)
                return "İŞVEREN tarafından ödenecek olup, YÜKLENİCİ'nin alacağı çeklerden mahsup edilmiştir.";

            return $"{sozlesme.DamgaVergisiTutari.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} İŞVEREN tarafından ödenecektir.";
        }

        // FIXED: Updated to use StopajTutari instead of Stopaj
        private string GetStopajDescription(Sozlesme sozlesme)
        {
            if (sozlesme.StopajTutari <= 0)
                return "Yıllara sari olmadığından ötürü stopaj kesintisi yapılmayacaktır.";

            return $"{sozlesme.StopajTutari.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} stopaj kesilecektir.";
        }

        // FIXED: Updated to use KDVTevkifatiTutari instead of KDVTevkifati
        private string GetKdvTevkifatiDescription(Sozlesme sozlesme)
        {
            if (sozlesme.KDVTevkifatiTutari <= 0)
                return "KDV tevkifatı uygulanmayacaktır.";

            return $"Yürürlükteki Mevzuat Gereği {sozlesme.KDVTevkifatiTutari.ToString("N2", _culture)} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} KDV Tevkifatı uygulanmıştır.";
        }

        private string GetContractorObligation(int obligationNumber, Sozlesme sozlesme)
        {
            // Return the specific contractor obligation text based on the number from the old format
            var obligations = new Dictionary<int, string>
    {
        {1, "YÜKLENİCİ, sözleşme konusu işin tamamlanması için gerekli olan tüm malzeme, işçilik, ekipman ve hizmetleri sağlamakla yükümlüdür."},
        {2, "YÜKLENİCİ, işlerin zamanında ve kaliteli bir şekilde tamamlanmasından sorumludur."},
        {3, "YÜKLENİCİ, Sözleşme ve Ekleri'nde kendisine atfedilen tüm yükümlülüklerin yanında, işbu Madde 7 kapsamında aşağıda belirtilen ve Sözleşme'de ve / veya Ekleri'nde açıkça belirtilmemiş olsa bile, İş'in doğası, ulusal / uluslararası standart ve normlar ve ilgili bilcümle Mevzuat gereği kendi uhdesinde olan diğer tüm yükümlülük ve taahhütler ile kanuna, adaba, ahlaka aykırı olmadıkları sürece İŞVEREN'ce verilecek her türlü talimatın yerine getirilmesinden de sorumludur."},
        {4, "YÜKLENİCİ, İŞVEREN tarafından İşler'in yapılması için belirlenmiş bulunan İş Güvenliği ve İSG konularından Sözleşme ve Ekleri'nde açıkça belirtilmemiş olsa bile, Yürürlükteki Mevzuat gereği kendi uhdesinde bulunan ve İş'in mahiyeti itibariyle alınması zorunlu olan tüm önlem ve tedbirleri almakla yükümlüdür."},
        {5, "YÜKLENİCİ, işin yapılması sırasında çevresel etkileri minimize etmek için gerekli önlemleri almakla yükümlüdür."},
        {6, "YÜKLENİCİ, işin yapılması sırasında üçüncü şahıslara verebileceği zararlardan sorumludur."},
        {7, "YÜKLENİCİ, işin yapılması için gerekli olan izin ve ruhsatları almakla yükümlüdür."},
        {8, "YÜKLENİCİ, işin yapılması sırasında yürürlükteki tüm kanun ve yönetmeliklere uymakla yükümlüdür."},
        {9, "YÜKLENİCİ, işin yapılması için gerekli olan sigorta poliçelerini yaptırmakla yükümlüdür."},
        {10, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek değişiklikleri İŞVEREN'e bildirmekle yükümlüdür."},
        {11, "YÜKLENİCİ, işin teslimi sırasında gerekli olan tüm belgeleri İŞVEREN'e teslim etmekle yükümlüdür."},
        {12, "YÜKLENİCİ, garanti süresi boyunca ortaya çıkabilecek kusurları gidermekle yükümlüdür."},
        {13, "YÜKLENİCİ, işin yapılması sırasında İŞVEREN'in temsilcileri ile işbirliği yapmakla yükümlüdür."},
        {14, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek sorunları derhal İŞVEREN'e bildirmekle yükümlüdür."},
        {15, "YÜKLENİCİ, işin yapılması için belirlenen zaman çizelgesine uymakla yükümlüdür."},
        {16, "YÜKLENİCİ, işin yapılması sırasında kalite kontrollerini yapmakla yükümlüdür."},
        {17, "YÜKLENİCİ, işin yapılması için gerekli olan test ve deneymleri yapmakla yükümlüdür."},
        {18, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek atıkları uygun şekilde bertaraf etmekle yükümlüdür."},
        {19, "YÜKLENİCİ, işin yapılması sırasında gizlilik yükümlülüklerini yerine getirmekle yükümlüdür."},
        {20, "YÜKLENİCİ, işin yapılması için gerekli olan eğitimleri almakla ve personeline aldırmakla yükümlüdür."},
        {21, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek hasar ve kayıpları önlemek için gerekli tedbirleri almakla yükümlüdür."},
        {22, "YÜKLENİCİ, işin yapılması için belirlenen teknik şartnamelere uymakla yükümlüdür."},
        {23, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek ek maliyetlerden sorumludur."},
        {24, "YÜKLENİCİ, işin yapılması için gerekli olan bakım ve onarım işlemlerini yapmakla yükümlüdür."},
        {25, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek gecikmelerin sorumluluğunu üstlenir."},
        {26, "YÜKLENİCİ, işin yapılması için gerekli olan malzeme kalite kontrollerini yapmakla yükümlüdür."},
        {27, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek değişiklik taleplerini değerlendirmekle yükümlüdür."},
        {28, "YÜKLENİCİ, işin yapılması için gerekli olan proje yönetimi faaliyetlerini yürütmekle yükümlüdür."},
        {29, "YÜKLENİCİ, işin yapılması sırasında ortaya çıkabilecek risk yönetimi faaliyetlerini yürütmekle yükümlüdür."},
        {30, "YÜKLENİCİ, sözleşme kapsamındaki tüm yükümlülüklerini eksiksiz olarak yerine getirmekle sorumludur."}
    };

            return obligations.ContainsKey(obligationNumber) ? obligations[obligationNumber] : $"YÜKLENİCİ yükümlülüğü {obligationNumber}";
        }

        private string GetAvansPaymentDescription(Sozlesme sozlesme)
        {
            if (sozlesme.AvansTutariYuzde <= 0)
                return "İşbu Sözleşme kapsamında Avans ödemesi yapılmayacaktır.";

            return $"İşbu Sözleşme kapsamında %{sozlesme.AvansTutariYuzde.ToString("N2", _culture)} oranında avans ödemesi yapılacaktır.";
        }

        private string GetIhzaratPaymentDescription(Sozlesme sozlesme)
        {
            if (sozlesme.IhzaratMiktariYuzde <= 0)
                return "İşbu Sözleşme kapsamında ihzarat ödemesi yapılmayacaktır.";

            return $"İşbu Sözleşme kapsamında %{sozlesme.IhzaratMiktariYuzde.ToString("N2", _culture)} oranında ihzarat kesilecektir.";
        }

        private string GetTeminatDescription(Sozlesme sozlesme)
        {
            if (sozlesme.KesinTeminatMektubuMiktari <= 0 && sozlesme.AvansTeminatMektubuMiktari <= 0)
                return "İşbu Sözleşme kapsamında, Kesin Teminat Mektubu, çeki veya senedi alınmayacaktır.";

            var descriptions = new List<string>();
            if (sozlesme.KesinTeminatMektubuMiktari > 0)
                descriptions.Add($"Kesin Teminat: {sozlesme.KesinTeminatMektubuMiktari:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}");
            if (sozlesme.AvansTeminatMektubuMiktari > 0)
                descriptions.Add($"Avans Teminatı: {sozlesme.AvansTeminatMektubuMiktari:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}");

            return $"İşbu Sözleşme kapsamında {string.Join(", ", descriptions)} teminat mektubu alınacaktır.";
        }

        private string GetTeminatIadeDescription(Sozlesme sozlesme)
        {
            if (sozlesme.KesinTeminatTutari <= 0 && sozlesme.AvansTeminatMektubuMiktari <= 0)
                return "İşbu Sözleşme kapsamında herhangi bir teminat olmadığından ötürü, iade prosedürleri oluşturulmamıştır.";

            return "Teminat mektupları, kesin kabulün tamamlanması ve garanti süresinin dolması sonrasında iade edilecektir.";
        }

        // FIXED: Updated to use DamgaVergisiTutari instead of DamgaVergisi
        private string GetVergiDescription(Sozlesme sozlesme)
        {
            if (sozlesme.DamgaVergisiTutari > 0)
                return $"Sözleşmenin imzalanmasından ötürü doğacak {sozlesme.DamgaVergisiTutari:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)} damga vergisi İŞVEREN tarafından ödenecektir.";

            return "Sözleşmenin imzalanmasından ötürü doğacak damga vergisi İŞVEREN tarafından ödenecek olup, YÜKLENİCİ'nin ödemelerinden kesilmiştir.";
        }

        // ADDITIONAL HELPER METHOD FOR PERCENTAGE-BASED CALCULATIONS
        private string GetPercentageBasedTaxDescription(Sozlesme sozlesme)
        {
            var descriptions = new List<string>();

            if (sozlesme.DamgaVergisiYuzde > 0)
                descriptions.Add($"Damga Vergisi: %{sozlesme.DamgaVergisiYuzde:N2} ({sozlesme.DamgaVergisiTutari:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})");

            if (sozlesme.StopajYuzde > 0)
                descriptions.Add($"Stopaj: %{sozlesme.StopajYuzde:N2} ({sozlesme.StopajTutari:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})");

            if (sozlesme.KDVTevkifatiYuzde > 0)
                descriptions.Add($"KDV Tevkifatı: %{sozlesme.KDVTevkifatiYuzde:N2} ({sozlesme.KDVTevkifatiTutari:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)})");

            if (descriptions.Count == 0)
                return "Vergi kesintisi uygulanmayacaktır.";

            return string.Join(", ", descriptions);
        }

        private string GetFinancialSummaryDescription(Sozlesme sozlesme)
        {
            var summary = new StringBuilder();
            summary.AppendLine($"Sözleşme Bedeli: {sozlesme.SozlesmeBedeli:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}");
            summary.AppendLine($"Toplam Kesintiler: {sozlesme.ToplamKesintiler:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}");
            summary.AppendLine($"Net Ödenecek Tutar: {sozlesme.NetOdenecekTutar:N2} {GetCurrencySymbol(sozlesme.EnumDovizTuru)}");

            return summary.ToString();
        }
        #endregion
    }
}