// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Services\PdfComponents\CompactAltYukleniciSozlesmeReportDocument.cs
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using System.Globalization;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services.PdfComponents
{
    public class CompactAltYukleniciSozlesmeReportDocument : IDocument
    {
        private readonly AltYukleniciSozlesme _altYukleniciSozlesme;
        private readonly CultureInfo _culture;

        public CompactAltYukleniciSozlesmeReportDocument(AltYukleniciSozlesme altYukleniciSozlesme, CultureInfo culture)
        {
            _altYukleniciSozlesme = altYukleniciSozlesme ?? throw new ArgumentNullException(nameof(altYukleniciSozlesme));
            _culture = culture ?? new CultureInfo("tr-TR");
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container
                .Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20, Unit.Millimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().Element(ComposeFooter);
                });
        }

        void ComposeHeader(IContainer container)
        {
            container.Column(column =>
            {
                // Main Title
                column.Item().AlignCenter().PaddingBottom(10).Text("ALT YÜKLENİCİ SÖZLEŞME BİLGİLERİ")
                    .FontSize(16).Bold().FontColor(Colors.Red.Darken2);

                // Contract Number
                column.Item().AlignCenter().PaddingBottom(5).Text($"Sözleşme No: {_altYukleniciSozlesme.SozlesmeNumarasi}")
                    .FontSize(12).SemiBold().FontColor(Colors.Red.Medium);

                // Main Contract Reference
                column.Item().AlignCenter().PaddingBottom(10).Text($"Ana Sözleşme: {_altYukleniciSozlesme.Sozlesme?.SozlesmeNumarasi ?? ""}")
                    .FontSize(10).FontColor(Colors.Grey.Darken1);

                // Separator Line
                column.Item().PaddingVertical(5).LineHorizontal(1).LineColor(Colors.Red.Medium);
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Contract Parties Section
                column.Item().Element(ComposePartiesSection);

                // Basic Information Section
                column.Item().PaddingTop(15).Element(ComposeBasicInfoSection);

                // Date Information Section
                column.Item().PaddingTop(15).Element(ComposeDateSection);

                // Financial Information Section
                column.Item().PaddingTop(15).Element(ComposeFinancialSection);

                // Guarantee Information Section
                column.Item().PaddingTop(15).Element(ComposeGuaranteeSection);

                // Notes Section (if exists)
                if (!string.IsNullOrWhiteSpace(_altYukleniciSozlesme.Notlar))
                {
                    column.Item().PaddingTop(15).Element(ComposeNotesSection);
                }
            });
        }

        void ComposePartiesSection(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TARAFLAR").FontSize(12).Bold().FontColor(Colors.Red.Darken1);
                column.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                column.Item().PaddingTop(8).Row(row =>
                {
                    // İşveren (Sirket from main contract)
                    row.RelativeItem().Column(leftColumn =>
                    {
                        leftColumn.Item().Text("İŞVEREN (Ana Yüklenici)").FontSize(10).Bold().FontColor(Colors.Red.Darken1);
                        leftColumn.Item().PaddingTop(3).Text(_altYukleniciSozlesme.Sozlesme?.Sirket?.Ad ?? "").FontSize(9).SemiBold();

                        if (_altYukleniciSozlesme.Sozlesme?.Sirket != null)
                        {
                            var sirket = _altYukleniciSozlesme.Sozlesme.Sirket;
                            if (!string.IsNullOrWhiteSpace(sirket.Adres))
                                leftColumn.Item().Text($"Adres: {sirket.Adres}").FontSize(8).FontColor(Colors.Grey.Darken1);
                            if (!string.IsNullOrWhiteSpace(sirket.Telefon))
                                leftColumn.Item().Text($"Telefon: {sirket.Telefon}").FontSize(8).FontColor(Colors.Grey.Darken1);
                            if (!string.IsNullOrWhiteSpace(sirket.VergiNo))
                                leftColumn.Item().Text($"Vergi No: {sirket.VergiNo}").FontSize(8).FontColor(Colors.Grey.Darken1);
                        }
                    });

                    row.ConstantItem(20);

                    // Alt Yüklenici (Tedarikci)
                    row.RelativeItem().Column(rightColumn =>
                    {
                        rightColumn.Item().Text("ALT YÜKLENİCİ").FontSize(10).Bold().FontColor(Colors.Red.Darken1);
                        rightColumn.Item().PaddingTop(3).Text(_altYukleniciSozlesme.Tedarikci?.Ad ?? "").FontSize(9).SemiBold();

                        if (_altYukleniciSozlesme.Tedarikci != null)
                        {
                            var tedarikci = _altYukleniciSozlesme.Tedarikci;
                            if (!string.IsNullOrWhiteSpace(tedarikci.Unvan))
                                rightColumn.Item().Text($"Ünvan: {tedarikci.Unvan}").FontSize(8).FontColor(Colors.Grey.Darken1);
                            if (!string.IsNullOrWhiteSpace(tedarikci.Adres))
                                rightColumn.Item().Text($"Adres: {tedarikci.Adres}").FontSize(8).FontColor(Colors.Grey.Darken1);
                            if (!string.IsNullOrWhiteSpace(tedarikci.Telefon))
                                rightColumn.Item().Text($"Telefon: {tedarikci.Telefon}").FontSize(8).FontColor(Colors.Grey.Darken1);
                            if (!string.IsNullOrWhiteSpace(tedarikci.VergiNumara))
                                rightColumn.Item().Text($"Vergi No: {tedarikci.VergiNumara}").FontSize(8).FontColor(Colors.Grey.Darken1);
                        }
                    });
                });
            });
        }

        void ComposeBasicInfoSection(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TEMEL BİLGİLER").FontSize(12).Bold().FontColor(Colors.Red.Darken1);
                column.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                column.Item().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(4);
                    });

                    AddTableRow(table, "Sözleşme Konusu:", _altYukleniciSozlesme.SozlesmeKonusu);
                    AddTableRow(table, "Sözleşme Cinsi:", GetEnumDisplayName(_altYukleniciSozlesme.EnumSozlesmeTuru));
                    AddTableRow(table, "Ödeme Şekli:", GetEnumDisplayName(_altYukleniciSozlesme.EnumOdemeSekli));
                    AddTableRow(table, "Döviz Türü:", GetEnumDisplayName(_altYukleniciSozlesme.EnumDovizTuru));
                    AddTableRow(table, "İmza Durumu:", GetEnumDisplayName(_altYukleniciSozlesme.EnumSozlesmeImzaDurumu));
                    AddTableRow(table, "Proje Adı:", _altYukleniciSozlesme.Sozlesme?.Proje?.ProjeAdi ?? "");
                });
            });
        }

        void ComposeDateSection(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TARİH BİLGİLERİ").FontSize(12).Bold().FontColor(Colors.Red.Darken1);
                column.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                column.Item().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(4);
                    });

                    AddTableRow(table, "İmza Tarihi:", _altYukleniciSozlesme.SozlesmeImzaTarihi.ToString("dd/MM/yyyy", _culture));
                    AddTableRow(table, "Başlangıç Tarihi:", _altYukleniciSozlesme.SozlesmeBaslangicTarihi.ToString("dd/MM/yyyy", _culture));
                    AddTableRow(table, "Bitiş Tarihi:", _altYukleniciSozlesme.SozlesmeBitisTarihi.ToString("dd/MM/yyyy", _culture));
                    AddTableRow(table, "İş Süresi:", $"{_altYukleniciSozlesme.IsinSuresiGun} gün");

                    if (_altYukleniciSozlesme.YerTeslimTarihi.HasValue)
                        AddTableRow(table, "Yer Teslim Tarihi:", _altYukleniciSozlesme.YerTeslimTarihi.Value.ToString("dd/MM/yyyy", _culture));

                    var kalanGun = (_altYukleniciSozlesme.SozlesmeBitisTarihi - DateTime.Now).Days;
                    AddTableRow(table, "Kalan Gün:", kalanGun > 0 ? $"{kalanGun} gün" : "Süresi dolmuş", kalanGun <= 0 ? Colors.Red.Medium : Colors.Black);
                });
            });
        }

        void ComposeFinancialSection(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("FİNANSAL BİLGİLER").FontSize(12).Bold().FontColor(Colors.Red.Darken1);
                column.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                column.Item().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(4);
                    });

                    var currencySymbol = GetCurrencySymbol(_altYukleniciSozlesme.EnumDovizTuru);

                    AddTableRow(table, "Sözleşme Bedeli:", $"{_altYukleniciSozlesme.SozlesmeBedeli:N2} {currencySymbol}", Colors.Green.Darken2);

                    if (_altYukleniciSozlesme.AvansTutariYuzde > 0)
                    {
                        AddTableRow(table, "Avans Tutarı:",
                            $"{_altYukleniciSozlesme.AvansTutariYuzde:N2}% ({_altYukleniciSozlesme.AvansTutari:N2} {currencySymbol})");
                    }

                    if (_altYukleniciSozlesme.AvansKesintisiYuzde > 0)
                    {
                        AddTableRow(table, "Avans Kesintisi:",
                            $"{_altYukleniciSozlesme.AvansKesintisiYuzde:N2}% ({_altYukleniciSozlesme.AvansKesintisi:N2} {currencySymbol})",
                            Colors.Red.Medium);
                    }

                    var netOdenecek = _altYukleniciSozlesme.SozlesmeBedeli - _altYukleniciSozlesme.AvansKesintisi;
                    AddTableRow(table, "Net Ödenecek:", $"{netOdenecek:N2} {currencySymbol}", Colors.Blue.Darken2);
                });
            });
        }

        void ComposeGuaranteeSection(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("TEMİNAT BİLGİLERİ").FontSize(12).Bold().FontColor(Colors.Red.Darken1);
                column.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);

                column.Item().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(4);
                    });

                    var currencySymbol = GetCurrencySymbol(_altYukleniciSozlesme.EnumDovizTuru);

                    AddTableRow(table, "Kesin Teminat Türü:", GetEnumDisplayName(_altYukleniciSozlesme.EnumKesinTeminatTuru));

                    if (_altYukleniciSozlesme.KesinTeminatTutari > 0)
                    {
                        AddTableRow(table, "Kesin Teminat Tutarı:", $"{_altYukleniciSozlesme.KesinTeminatTutari:N2} {currencySymbol}");
                    }

                    if (_altYukleniciSozlesme.KesinTeminatTarihi.HasValue)
                    {
                        AddTableRow(table, "Kesin Teminat Tarihi:", _altYukleniciSozlesme.KesinTeminatTarihi.Value.ToString("dd/MM/yyyy", _culture));
                        var bitisTarihi = _altYukleniciSozlesme.KesinTeminatBitisTarihi;
                        if (bitisTarihi.HasValue)
                        {
                            AddTableRow(table, "Kesin Teminat Bitiş:", bitisTarihi.Value.ToString("dd/MM/yyyy", _culture));
                        }
                    }

                    if (_altYukleniciSozlesme.AvansTeminatTarihi.HasValue)
                    {
                        AddTableRow(table, "Avans Teminat Türü:", GetEnumDisplayName(_altYukleniciSozlesme.EnumAvansTeminatTuru));
                        AddTableRow(table, "Avans Teminat Tarihi:", _altYukleniciSozlesme.AvansTeminatTarihi.Value.ToString("dd/MM/yyyy", _culture));
                        var avansBitisTarihi = _altYukleniciSozlesme.AvansTeminatBitisTarihi;
                        if (avansBitisTarihi.HasValue)
                        {
                            AddTableRow(table, "Avans Teminat Bitiş:", avansBitisTarihi.Value.ToString("dd/MM/yyyy", _culture));
                        }
                    }
                });
            });
        }

        void ComposeNotesSection(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("NOTLAR").FontSize(12).Bold().FontColor(Colors.Red.Darken1);
                column.Item().PaddingTop(5).LineHorizontal(0.5f).LineColor(Colors.Grey.Medium);
                column.Item().PaddingTop(8).Text(_altYukleniciSozlesme.Notlar).FontSize(9).FontColor(Colors.Grey.Darken2);
            });
        }

        void ComposeFooter(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().AlignLeft().Text($"Rapor Tarihi: {DateTime.Now.ToString("dd/MM/yyyy HH:mm", _culture)}")
                    .FontSize(8).FontColor(Colors.Grey.Darken1);

                row.RelativeItem().AlignCenter().Text($"Sayfa 1")
                    .FontSize(8).FontColor(Colors.Grey.Darken1);

                row.RelativeItem().AlignRight().Text($"Alt Yüklenici: {_altYukleniciSozlesme.Tedarikci?.Ad ?? ""}")
                    .FontSize(8).FontColor(Colors.Grey.Darken1);
            });
        }

        void AddTableRow(TableDescriptor table, string label, string value, Color? valueColor = null)
        {
            table.Cell().PaddingVertical(2).Text(label).FontSize(9).SemiBold();
            table.Cell().PaddingVertical(2).Text(value).FontSize(9).FontColor(valueColor ?? Colors.Black);
        }

        private string GetEnumDisplayName(Enum enumValue)
        {
            if (enumValue == null) return "";

            var field = enumValue.GetType().GetField(enumValue.ToString());
            var attribute = field?.GetCustomAttributes(typeof(DisplayAttribute), false)
                .FirstOrDefault() as DisplayAttribute; // Fixed: Removed 'Async' as it is not applicable for synchronous collections.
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