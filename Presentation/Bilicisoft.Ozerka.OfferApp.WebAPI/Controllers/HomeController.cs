using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.ParaBirim;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetaysBildirim;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IParaBirimService _paraBirimService;
        private readonly IMediator _mediator;
        public HomeController(IParaBirimService paraBirimService, IMediator mediator)
        {
            _paraBirimService = paraBirimService;
            _mediator = mediator;
        }
        private readonly string dosyaYolu = "D:\\Project\\2023\\teklifApp\\teklifApp-back-end\\src\\Presentation\\Bilicisoft.Ozerka.OfferApp.WebAPI\\wwwroot\\KIRAATHANE MİMARİ - Autocad orn-2.dwg"; // DWG dosyasının fiziksel yolunu belirtin

        [HttpGet]
        public IActionResult WorkAPI()
        {
            return Ok(true);
        }

        [HttpGet("kur-test")]
        public async Task<IActionResult> ParaTest()
        {
            var data = await _paraBirimService.GetCurrentParaBirimsAsync();
            return Ok(data.datas);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("/api/talep-detay-bildirim")]
        public async Task<IActionResult> GetBildirim([FromQuery] GetTalepDetaysBildirimQueryRequest getTalepDetaysBildirimQueryRequest)
        {
            SingleResponse<GetTalepDetaysBildirimQueryResponse> response = await _mediator.Send(getTalepDetaysBildirimQueryRequest);
            return Ok(response);
        }

        [HttpGet("/api/dwg-download")]
        public IActionResult DwgDownload([FromQuery] string path)
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes("wwwroot\\" + path);
            MemoryStream ms = new MemoryStream(fileBytes);

            return File(ms, "application/octet-stream", "doc-file.dwg");

        }
    }
}
