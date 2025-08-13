using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Commands.CreateTalepTeklif
{
    public class CreateTalepTeklifCommandRequest : TalepTeklifCreateModel, IRequest<SingleResponse<CreateTalepTeklifCommandResponse>>
    {
        public string Ad { get; set; }
        public IFormCollection Files { get; set; }
    }
}
