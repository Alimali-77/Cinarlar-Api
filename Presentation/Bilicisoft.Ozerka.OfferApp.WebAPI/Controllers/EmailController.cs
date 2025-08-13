using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Email;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;
        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> Deneme()
        {
            var _mails = new List<string>();
            _mails.Add("ademkalexxx84848@outlook.com.tr");
            var result = await _emailService.SendTedarikcisMailAsync(_mails);
            return Ok(result);
        }
    }
}
