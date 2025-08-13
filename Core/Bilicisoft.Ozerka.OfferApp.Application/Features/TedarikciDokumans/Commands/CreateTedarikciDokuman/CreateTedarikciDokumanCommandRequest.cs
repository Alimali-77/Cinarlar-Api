using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Commands.CreateTedarikciDokuman
{
    public class CreateTedarikciDokumanCommandRequest : IRequest<SingleResponse<CreateTedarikciDokumanCommandResponse>>
    {
        public long TedarikciId { get; set; }
        public string Ad { get; set; }
        public string Etikets { get; set; } = "[]";
        public string Aciklama { get; set; }
        public IFormCollection Files { get; set; }
    }
}
