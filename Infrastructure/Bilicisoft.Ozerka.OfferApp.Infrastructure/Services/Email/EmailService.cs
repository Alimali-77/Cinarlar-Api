using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Email;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;

namespace Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Email
{
    public class EmailService : IEmailService
    {
        IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<bool> SendTedarikciOdemeMail(TalepTeklifSelectResultVM tedarikci)
        {
            bool result = true;
            MailMessage message = new MailMessage();
            SmtpClient smtp = new SmtpClient(_configuration["Email:hostName"], Convert.ToInt32(_configuration["Email:port"]));
            try
            {
                message.From = new MailAddress(_configuration["Email:mail"]);

                // message.Bcc.Add(new MailAddress("adem.kale@bilicisoft.com")); // ToDo

                message.Bcc.Add(new MailAddress(tedarikci.TedarikciEmail));
                message.Subject = $"Teklif App | {tedarikci.TalepAd} - {tedarikci.TedarikciAd}";
                message.IsBodyHtml = true; //to make message body as html
                var _mailBody = $"Merhaba <b> {tedarikci.TedarikciAd} </b>, ödeme işleminiz gerçekleşmiştir.";
                _mailBody += "</br> </br> Teşekkürler, İyi Çalışmalar";
                message.Body = _mailBody;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(_configuration["Email:userName"], _configuration["Email:password"]);
                if (_configuration["Email:type"] == "1")
                    smtp.Send(message);

            }
            catch (Exception)
            {
                result = false;
                throw;
            }
            return await Task.FromResult(result);
        }

        public async Task<bool> SendTedarikciMailAsync(TalepTeklifSelectResultVM tedarikci)
        {
            bool result = true;
            MailMessage message = new MailMessage();
            SmtpClient smtp = new SmtpClient(_configuration["Email:hostName"], Convert.ToInt32(_configuration["Email:port"]));
            try
            {
                message.From = new MailAddress(_configuration["Email:mail"]);

                // message.Bcc.Add(new MailAddress("adem.kale@bilicisoft.com")); // ToDo

                message.Bcc.Add(new MailAddress(tedarikci.TedarikciEmail));
                message.Subject = $"Teklif App | {tedarikci.TalepAd} - {tedarikci.TedarikciAd}";
                message.IsBodyHtml = true; //to make message body as html
                var _mailBody = $"Merhaba <b> {tedarikci.TedarikciAd} </b>, teklifiniz onaylanmıştır. </br> </br>";
                _mailBody += "Bu linke";
                _mailBody += $"<a href='{_configuration["Email:url2"]}/{tedarikci.TalepTeklifNo}'> tıklayarak </a>";
                _mailBody += "sipariş formunu görebilirsiniz.";
                _mailBody += "</br> </br> Teşekkürler, İyi Çalışmalar";
                message.Body = _mailBody;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(_configuration["Email:userName"], _configuration["Email:password"]);
                if (_configuration["Email:type"] == "1")
                    smtp.Send(message);

            }
            catch (Exception)
            {
                result = false;
                throw;
            }
            return await Task.FromResult(result);
        }

        public async Task<bool> SendTedarikcisMailAsync(List<TalepTeklifTedarikciVM> tedarikcis, string talepAd, bool isTeklifEkle, string? email)
        {
            bool result = true;
            //MailMessage message = new MailMessage();
            //SmtpClient smtp = new SmtpClient(_configuration["Email:hostName"], Convert.ToInt32(_configuration["Email:port"]));
            try
            {
                //message.From = new MailAddress(_configuration["Email:mail"]);

                //message.Bcc.Add(new MailAddress("adem.kale@bilicisoft.com")); // ToDo
                if (tedarikcis != null && tedarikcis.Count != 0)
                {
                    foreach (var item in tedarikcis)
                    {
                        MailMessage message = new MailMessage();
                        SmtpClient smtp = new SmtpClient(_configuration["Email:hostName"], Convert.ToInt32(_configuration["Email:port"]));
                        
                        message.From = new MailAddress(_configuration["Email:mail"]);

                        // message.Bcc.Add(new MailAddress("adem.kale@bilicisoft.com")); // ToDo

                        if (!isTeklifEkle)
                            message.Bcc.Add(new MailAddress(item.Email));
                        else
                            message.Bcc.Add(new MailAddress(email));

                        message.Subject = $"Teklif App | {talepAd} - {item.Ad}";
                        message.IsBodyHtml = true; //to make message body as html
                        var _mailBody = $"Merhaba <b> {item.Ad} </b>, bu bir teklif mailidir. </br> </br>";
                        _mailBody += "Bu linke";
                        _mailBody += $"<a href='{_configuration["Email:url"]}/{item.TedarikciGuid}/{item.TalepGuid}'> tıklayarak </a>";
                        _mailBody += "teklifinizi gönderebilirsiniz.";
                        _mailBody += "</br> </br> Teşekkürler, İyi Çalışmalar";
                        message.Body = _mailBody;
                        smtp.EnableSsl = true;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(_configuration["Email:userName"], _configuration["Email:password"]);
                        if (_configuration["Email:type"] == "1")
                            smtp.Send(message);
                    }
                }

            }
            catch (Exception)
            {
                result = false;
                throw;
            }
            return await Task.FromResult(result);
        }

        public async Task<bool> SendSingleTedarikciMailAsync(TalepTeklifTedarikciVM tedarikci, string talepAd, bool isTeklifEkle, string? email)
        {
            bool result = true;
            MailMessage message = new MailMessage();
            SmtpClient smtp = new SmtpClient(_configuration["Email:hostName"], Convert.ToInt32(_configuration["Email:port"]));
            try
            {
                message.From = new MailAddress(_configuration["Email:mail"]);

                // message.Bcc.Add(new MailAddress("adem.kale@bilicisoft.com")); // ToDo

                if (!isTeklifEkle)
                    message.Bcc.Add(new MailAddress(tedarikci.Email));
                else
                    message.Bcc.Add(new MailAddress(email));
                message.Subject = $"Teklif App | {talepAd} - {tedarikci.Ad}";
                message.IsBodyHtml = true; //to make message body as html
                var _mailBody = $"Merhaba <b> {tedarikci.Ad} </b>, bu bir teklif mailidir. </br> </br>";
                _mailBody += "Bu linke";
                _mailBody += $"<a href='{_configuration["Email:url"]}/{tedarikci.TedarikciGuid}/{tedarikci.TalepGuid}'> tıklayarak </a>";
                _mailBody += "teklifinizi gönderebilirsiniz.";
                _mailBody += "</br> </br> Teşekkürler, İyi Çalışmalar";
                message.Body = _mailBody;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(_configuration["Email:userName"], _configuration["Email:password"]);
                if (_configuration["Email:type"] == "1")
                    smtp.Send(message);

            }
            catch (Exception)
            {
                result = false;
                throw;
            }
            return await Task.FromResult(result);
        }

        public async Task<bool> SendTedarikcisMailAsync(List<string> mails)
        {
            bool result = true;
            MailMessage message = new MailMessage();
            SmtpClient smtp = new SmtpClient(_configuration["Email:hostName"], Convert.ToInt32(_configuration["Email:port"]));
            try
            {
                message.From = new MailAddress(_configuration["Email:mail"]);

                // message.Bcc.Add(new MailAddress("adem.kale@bilicisoft.com")); // ToDo
                if (mails != null && mails.Count != 0)
                {
                    foreach (var item in mails)
                    {
                        message.Bcc.Add(new MailAddress(item));
                    }
                }
                message.Subject = $"Teklif App Hk.";
                message.IsBodyHtml = true; //to make message body as html
                message.Body = "Merhaba, bu bir mail içeriğidir.";
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(_configuration["Email:userName"], _configuration["Email:password"]);
                if (_configuration["Email:type"] == "1")
                    smtp.Send(message);
            }
            catch (Exception)
            {
                result = false;
                throw;
            }
            return await Task.FromResult(result);
        }
    }
}
