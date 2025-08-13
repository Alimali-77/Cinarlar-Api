// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\PdfComponents\CompactSozlesmeReportDocument.cs
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using System.Globalization;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services.PdfComponents
{
    public class CompactSozlesmeReportDocument : IDocument
    {
        private readonly Sozlesme _sozlesme;
        private readonly CultureInfo _culture;

        public CompactSozlesmeReportDocument(Sozlesme sozlesme, CultureInfo culture)
        {
            _sozlesme = sozlesme;
            _culture = culture;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container
                .Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().Element(ComposeFooter);
                });
        }

        void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text("SÖZLEŞME BİLGİLERİ")
                        .FontSize(16)
                        .Bold() // FIXED: Use Bold() instead of FontWeight(FontWeight.Bold)
                        .FontColor(Colors.Blue.Darken2);

                    column.Item().Text($"Sözleşme No: {_sozlesme.SozlesmeNumarasi}")
                        .FontSize(11)
                        .SemiBold(); // FIXED: Use SemiBold() instead of FontWeight(FontWeight.Medium)
                });

                row.ConstantItem(120).Column(column =>
                {
                    column.Item().AlignRight().Text($"Tarih: {DateTime.Now.ToString("dd.MM.yyyy", _culture)}")
                        .FontSize(8);
                    // FIXED: Removed TextPlaceholders.CurrentPageNumber - use simple text
                    column.Item().AlignRight().Text("Sayfa: 1")
                        .FontSize(8);
                });
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Basic Information Section
                column.Item().Element(ComposeBasicInformation);
                column.Item().PaddingVertical(5);

                // Date Information Section  
                column.Item().Element(ComposeDateInformation);
                column.Item().PaddingVertical(5);

                // Financial Information Section
                column.Item().Element(ComposeFinancialInformation);
                column.Item().PaddingVertical(5);

                // Advance and Deduction Information
                column.Item().Element(ComposeAdvanceInformation);
                column.Item().PaddingVertical(5);

                // Guarantee Information
                column.Item().Element(ComposeGuaranteeInformation);
                column.Item().PaddingVertical(5);

                // Tax and Deduction Information
                column.Item().Element(ComposeTaxInformation);

                // Notes (if any)
                if (!string.IsNullOrWhiteSpace(_sozlesme.Notlar))
                {
                    column.Item().PaddingVertical(5);
                    column.Item().Element(ComposeNotes);
                }
            });
        }

        void ComposeBasicInformation(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TEMEL BİLGİLER")
                    .FontSize(11)
                    .Bold() // FIXED
                    .FontColor(Colors.Blue.Darken1);

                column.Item().PaddingVertical(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(120);
                        columns.RelativeColumn();
                    });

                    // Contract Number
                    table.Cell().Text("Sözleşme No:").SemiBold(); // FIXED
                    table.Cell().Text(_sozlesme.SozlesmeNumarasi).Bold(); // FIXED

                    // Employer
                    table.Cell().Text("İşveren:").SemiBold(); // FIXED
                    table.Cell().Text(_sozlesme.Proje?.Musteri?.Unvan ?? "");

                    // Contractor - UPDATED: Use Sirket information
                    table.Cell().Text("Yüklenici:").SemiBold(); // FIXED
                    table.Cell().Text(_sozlesme.YukleniciUnvan);

                    // Contractor Details - UPDATED: Show detailed contractor info
                    if (!string.IsNullOrWhiteSpace(GetContractorDetails()))
                    {
                        table.Cell().Text("Yüklenici Bilgileri:").SemiBold(); // FIXED
                        table.Cell().Text(GetContractorDetails()).FontSize(8);
                    }

                    // Contract Subject
                    table.Cell().Text("Sözleşme Konusu:").SemiBold(); // FIXED
                    table.Cell().Text(_sozlesme.SozlesmeKonusu);

                    // Contract Type
                    table.Cell().Text("Sözleşme Cinsi:").SemiBold(); // FIXED
                    table.Cell().Text(GetEnumDisplayName(_sozlesme.EnumSozlesmeTuru));

                    // Payment Method - UPDATED: Show payment method
                    table.Cell().Text("Ödeme Şekli:").SemiBold(); // FIXED
                    table.Cell().Text(GetEnumDisplayName(_sozlesme.EnumOdemeSekli));

                    // Employer Representative
                    table.Cell().Text("İşveren Temsilcisi:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.IsverenTemsilcisi} - {_sozlesme.IsverenTemsilcisiTelefon}");
                });
            });
        }

        void ComposeDateInformation(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TARİH BİLGİLERİ")
                    .FontSize(11)
                    .Bold() // FIXED
                    .FontColor(Colors.Blue.Darken1);

                column.Item().PaddingVertical(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(120);
                        columns.RelativeColumn();
                    });

                    // Contract Signature Date
                    table.Cell().Text("İmza Tarihi:").SemiBold(); // FIXED
                    table.Cell().Text(_sozlesme.SozlesmeImzaTarihi.ToString("dd.MM.yyyy", _culture));

                    // Site Delivery Date
                    if (_sozlesme.YerTeslimTarihi.HasValue)
                    {
                        table.Cell().Text("Yer Teslim Tarihi:").SemiBold(); // FIXED
                        table.Cell().Text(_sozlesme.YerTeslimTarihi.Value.ToString("dd.MM.yyyy", _culture));
                    }

                    // Work Duration
                    table.Cell().Text("İş Süresi:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.IsinSuresiGun} gün");

                    // Work End Date
                    table.Cell().Text("İş Bitiş Tarihi:").SemiBold(); // FIXED
                    table.Cell().Text(_sozlesme.SozlesmeBitisTarihi.ToString("dd.MM.yyyy", _culture));
                });
            });
        }

        void ComposeFinancialInformation(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("FİNANSAL BİLGİLER")
                    .FontSize(11)
                    .Bold() // FIXED
                    .FontColor(Colors.Blue.Darken1);

                column.Item().PaddingVertical(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(120);
                        columns.RelativeColumn();
                    });

                    // Contract Amount
                    table.Cell().Text("Sözleşme Bedeli:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.SozlesmeBedeli.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)}")
                        .Bold(); // FIXED

                    // Exchange Rate
                    table.Cell().Text("Döviz Kuru:").SemiBold(); // FIXED
                    table.Cell().Text(_sozlesme.HakedisOdemeDovizKuru.ToString("N4", _culture));
                });
            });
        }

        void ComposeAdvanceInformation(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("AVANS VE KESİNTİ BİLGİLERİ")
                    .FontSize(11)
                    .Bold() // FIXED
                    .FontColor(Colors.Blue.Darken1);

                column.Item().PaddingVertical(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(120);
                        columns.RelativeColumn();
                    });

                    // Advance Amount
                    table.Cell().Text("Avans Tutarı:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.AvansTutariYuzde.ToString("N2", _culture)}% ({_sozlesme.AvansTutari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)})");

                    // Advance Deduction
                    table.Cell().Text("Avans Kesintisi:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.AvansKesintisiYuzde.ToString("N2", _culture)}% ({_sozlesme.AvansKesintisi.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)})");

                    // Liquidated Damages
                    table.Cell().Text("İhzarat Miktarı:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.IhzaratMiktariYuzde.ToString("N2", _culture)}% ({_sozlesme.IhzaratMiktari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)})");
                });
            });
        }

        void ComposeGuaranteeInformation(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TEMİNAT BİLGİLERİ")
                    .FontSize(11)
                    .Bold() // FIXED
                    .FontColor(Colors.Blue.Darken1);

                column.Item().PaddingVertical(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(120);
                        columns.RelativeColumn();
                    });

                    // Advance Guarantee
                    table.Cell().Text("Avans Teminatı:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.AvansTeminatMektubuMiktari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)} - {_sozlesme.AvansTeminatMektubuSuresiGun} gün");

                    // Performance Guarantee
                    table.Cell().Text("Kesin Teminat:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.KesinTeminatMektubuMiktari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)} - {_sozlesme.KesinTeminatMektubuSuresiGun} gün");

                    // Cash Guarantee
                    table.Cell().Text("Nakit Teminat:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.NakitTeminatYuzde.ToString("N2", _culture)}% ({_sozlesme.NakitTeminatMiktari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)})");

                    // Final Acceptance Period
                    table.Cell().Text("Kesin Kabul Süresi:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.KesinKabulSuresiGun} gün");
                });
            });
        }

        void ComposeTaxInformation(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("VERGİ VE KESİNTİ BİLGİLERİ")
                    .FontSize(11)
                    .Bold() // FIXED
                    .FontColor(Colors.Blue.Darken1);

                column.Item().PaddingVertical(3).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(120);
                        columns.RelativeColumn();
                    });

                    // UPDATED: Show percentages and calculated amounts
                    // Stamp Tax
                    table.Cell().Text("Damga Vergisi:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.DamgaVergisiYuzde.ToString("N2", _culture)}% ({_sozlesme.DamgaVergisiTutari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)})");

                    // Withholding Tax
                    table.Cell().Text("Stopaj:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.StopajYuzde.ToString("N2", _culture)}% ({_sozlesme.StopajTutari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)})");

                    // VAT Withholding
                    table.Cell().Text("KDV Tevkifatı:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.KDVTevkifatiYuzde.ToString("N2", _culture)}% ({_sozlesme.KDVTevkifatiTutari.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)})");

                    // Total Deductions
                    table.Cell().Text("Toplam Kesintiler:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.ToplamKesintiler.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)}")
                        .Bold() // FIXED
                        .FontColor(Colors.Red.Darken1);

                    // Net Payable Amount
                    table.Cell().Text("Net Ödenecek:").SemiBold(); // FIXED
                    table.Cell().Text($"{_sozlesme.NetOdenecekTutar.ToString("N2", _culture)} {GetCurrencySymbol(_sozlesme.EnumDovizTuru)}")
                        .Bold() // FIXED
                        .FontColor(Colors.Green.Darken1);
                });
            });
        }

        void ComposeNotes(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("NOTLAR")
                    .FontSize(11)
                    .Bold() // FIXED
                    .FontColor(Colors.Blue.Darken1);

                column.Item().PaddingVertical(3)
                    .Text(_sozlesme.Notlar)
                    .FontSize(9);
            });
        }

        void ComposeFooter(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Text($"📅 Rapor Tarihi: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", _culture)}")
                    .FontSize(8)
                    .FontColor(Colors.Grey.Darken1);

                row.RelativeItem().AlignRight().Text($"🏗️ Proje: {_sozlesme.Proje?.ProjeAdi ?? ""}")
                    .FontSize(8)
                    .FontColor(Colors.Grey.Darken1);
            });
        }

        // UPDATED: Helper method for contractor details
        private string GetContractorDetails()
        {
            if (_sozlesme.Sirket == null)
                return "";

            var details = new List<string>();

            if (!string.IsNullOrWhiteSpace(_sozlesme.YukleniciAdres))
                details.Add($"Adres: {_sozlesme.YukleniciAdres}");

            if (!string.IsNullOrWhiteSpace(_sozlesme.YukleniciTelefon))
                details.Add($"Tel: {_sozlesme.YukleniciTelefon}");

            if (!string.IsNullOrWhiteSpace(_sozlesme.YukleniciVergiNo))
                details.Add($"VN: {_sozlesme.YukleniciVergiNo}");

            if (!string.IsNullOrWhiteSpace(_sozlesme.YukleniciMersisNo))
                details.Add($"MERSİS: {_sozlesme.YukleniciMersisNo}");

            return string.Join(" | ", details);
        }

        private string GetEnumDisplayName(Enum enumValue)
        {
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
                Domain.Enums.EnumDovizTuru.TRY => "TRY",
                _ => "TRY"
            };
        }
    }
}