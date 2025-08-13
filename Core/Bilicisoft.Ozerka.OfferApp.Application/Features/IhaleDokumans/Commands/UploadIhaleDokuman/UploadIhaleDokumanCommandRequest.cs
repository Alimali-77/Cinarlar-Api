using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Commands.UploadIhaleDokuman
{
    public class UploadIhaleDokumanCommandRequest : IRequest<UploadIhaleDokumanCommandResponse>
    {
        public long IhaleId { get; set; }
        public IFormFile File { get; set; }
        public EnumIhaleDokumanTuru DokumanTuru { get; set; }
    }

}
