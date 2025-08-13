using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Commands.UploadSozlesmeDokuman
{
    public class UploadSozlesmeDokumanCommandRequest : IRequest<UploadSozlesmeDokumanCommandResponse>
    {
        public long SozlesmeId { get; set; }
        public IFormFile File { get; set; }
        public EnumSozlesmeDokumanTuru DokumanTuru { get; set; }
    }
}