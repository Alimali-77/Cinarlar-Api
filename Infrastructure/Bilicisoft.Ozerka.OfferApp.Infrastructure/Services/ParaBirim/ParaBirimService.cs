using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.ParaBirim;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.ParaBirims;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System;
using System.Globalization;
using System.Xml.Linq;

namespace Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.ParaBirim
{
    public class ParaBirimService : IParaBirimService
    {
        public async Task<(List<ParaBirimListVM> datas, string text)> GetCurrentParaBirimsAsync()
        {
            List<ParaBirimListVM> result = new List<ParaBirimListVM>();
            string _tarihAndBultenNo = "";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "https://www.tcmb.gov.tr/kurlar/today.xml";
                    string xmlData = await client.GetStringAsync(url);

                    // XML verisini işle
                    XDocument doc = XDocument.Parse(xmlData);
                    //var currenciesElement = doc.Element("Tarih_Date").Elements("Currency");


                    var _tarih = doc.Element("Tarih_Date").Attribute("Tarih");
                    var _bultenNo = doc.Element("Tarih_Date").Attribute("Bulten_No");

                    _tarihAndBultenNo = $"{_bultenNo.Value} - {_tarih.Value}";

                    XElement tarihDateElement2 = doc.Element("Tarih_Date");

                    var _paraBirims = Enum.GetValues(typeof(EnumParaBirim))
                            .Cast<EnumParaBirim>()
                            .Select(v => v.ToString())
                            .ToList();

                    foreach (var item in tarihDateElement2.Elements())
                    {
                        //var asas = item;
                        string currencyCode = item.Attribute("Kod").Value;
                        string currencyName = item.Element("Isim").Value;
                        string buyingRate = item.Element("ForexBuying").Value;
                        //string sellingRate = currency.Parent.Element("ForexSelling").Value;
                        //var ss = Double.Parse(buyingRate, new CultureInfo("es-ES"));
                        //string _buyingRate = ss.ToString().Replace(".", ",");
                        string _buyingRate = buyingRate.Replace(".", ",");
                        var _paraBirim = _paraBirims.Where(x => x == currencyCode).FirstOrDefault();
                        if (_paraBirim != null)
                            result.Add(new()
                            {
                                EnumParaBirimAd = _paraBirim == "USD" ? EnumParaBirim.USD.ToString() : EnumParaBirim.EUR.ToString(),
                                Deger = Math.Round(Convert.ToDouble(_buyingRate, new CultureInfo("tr-TR")), 2),
                                EnumParaBirim = _paraBirim == "USD" ? EnumParaBirim.USD : EnumParaBirim.EUR,
                                Tarih = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm")
                            });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
            }

            return (result, _tarihAndBultenNo);
        }

        private async Task<List<ParaBirimListVM>> OldGetCurrentParaBirimsAsync()
        {
            Random random = new Random();

            float min = 27.0f; // Minimum değer
            float max = 34.0f; // Maksimum değer

            // Rasgele bir float sayı üretmek için NextDouble() kullanabilirsiniz
            double randomDouble = random.NextDouble();

            // Ardından bu değeri belirlediğiniz aralığa dönüştürebilirsiniz
            float randomFloat = (float)(min + (randomDouble * (max - min)));

            List<ParaBirimListVM> result = new List<ParaBirimListVM>();
            result.Add(new()
            {
                EnumParaBirimAd = Domain.Enums.EnumParaBirim.USD.ToString(),
                Deger = randomFloat,
                EnumParaBirim = Domain.Enums.EnumParaBirim.USD,
                Tarih = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm")
            });
            return await Task.FromResult(result);
        }

        // Para Birime göre tutar döndüren metot
        public async Task<(double birimFiyat, double tutar)> ConvertTutarAsync(List<ParaBirimListVM> paraBirims, EnumParaBirim enumParaBirim, double miktar, double birimFiyat)
        {
            miktar = Math.Round(miktar, 2);
            birimFiyat = Math.Round(birimFiyat, 2);
            double _birimFiyat = 0;
            double _tutar = 0;
            if (enumParaBirim == EnumParaBirim.USD)
            {
                var _kur = paraBirims.Where(x => x.EnumParaBirim == enumParaBirim).FirstOrDefault();
                //_kur.Deger = Math.Round(_kur.Deger, 2);
                double _bf = Math.Round((birimFiyat * _kur.Deger), 2);
                _tutar = _bf * miktar; // (birimFiyat * _kur.Deger) * miktar;
                _birimFiyat = (birimFiyat * _kur.Deger);
            }
            else if (enumParaBirim == EnumParaBirim.EUR)
            {
                var _kur = paraBirims.Where(x => x.EnumParaBirim == enumParaBirim).FirstOrDefault();
                //_kur.Deger = Math.Round(_kur.Deger, 2);
                double _bf = Math.Round((birimFiyat * _kur.Deger), 2);
                _tutar = _bf * miktar; // (birimFiyat * _kur.Deger) * miktar;
                _birimFiyat = (birimFiyat * _kur.Deger);

                #region Çözüm Double
                //double _s2f = (birimFiyat * _kur.Deger);
                //double _sf = ((Convert.ToDouble(birimFiyat) * Convert.ToDouble(_kur.Deger)) * Convert.ToDouble(miktar));

                //var _s = ((birimFiyat * _kur.Deger) * miktar).ToString(CultureInfo.InvariantCulture);
                //var _s2 = (birimFiyat * _kur.Deger).ToString(CultureInfo.InvariantCulture);

                //double number1 = 45.69733;
                //double number2 = 5250.5;

                //// Çarpma işlemi
                //double result2 = number1 * number2;
                #endregion
            }
            else
            {
                _tutar = miktar * birimFiyat; // Convert.ToDouble(Math.Floor(miktar * birimFiyat));
                _birimFiyat = birimFiyat;
            }
            return await Task.FromResult((Math.Round(_birimFiyat, 3), Math.Round(_tutar, 3)));
        }
    }
}
