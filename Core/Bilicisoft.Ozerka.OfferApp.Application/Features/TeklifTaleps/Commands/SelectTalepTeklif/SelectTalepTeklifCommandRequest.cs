using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Commands.SelectTalepTeklif
{
    public class SelectTalepTeklifCommandRequest : IRequest<SingleResponse<SelectTalepTeklifCommandResponse>>
    {
        public long Id { get; set; }
        public List<string>? Aciklamas { get; set; }
    }

    public class SelectTalepTeklifAciklama
    {
        public string Ad { get; set; }
    }
}
