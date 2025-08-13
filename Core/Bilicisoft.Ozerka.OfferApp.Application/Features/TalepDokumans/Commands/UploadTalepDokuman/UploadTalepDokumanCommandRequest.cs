using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Commands.UploadTalepDokuman
{
    public class UploadTalepDokumanCommandRequest : IRequest<SingleResponse<UploadTalepDokumanCommandResponse>>
    {
        public string TalepNo { get; set; }
        public long? TalepId { get; set; }
        public string Ad { get; set; }
        public bool IsFirmaGorsun { get; set; } = false;
        public IFormCollection Files { get; set; }
    }
}
