using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.UploadProjeDokuman
{
    public class UploadProjeDokumanCommandRequest : IRequest<UploadProjeDokumanCommandResponse>
    {
        public long ProjeId { get; set; }
        public IFormFile File { get; set; }
        public EnumProjeDokumanTuru DokumanTuru { get; set; }
        public string KlasorYolu { get; set; }
    }
}