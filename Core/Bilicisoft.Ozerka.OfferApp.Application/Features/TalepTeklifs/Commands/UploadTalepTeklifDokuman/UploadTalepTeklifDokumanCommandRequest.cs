using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Commands.UploadTalepTeklifDokuman
{
    public class UploadTalepTeklifDokumanCommandRequest : IRequest<SingleResponse<UploadTalepTeklifDokumanCommandResponse>>
    {
        public bool IsFatura { get; set; } = false;
        public bool IsIrsaliye { get; set; } = false;
        public long SiparisId { get; set; }
        public string Ad { get; set; }
        public string TalepTeklifNo { get; set; }
        public long TalepTeklifId { get; set; }
        public IFormCollection Files { get; set; }
    }
}
