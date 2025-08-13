using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Commands.UpdatePozMetrajPricesFromTeklif
{
    public class UpdatePozMetrajPricesFromTeklifCommandRequest : IRequest<UpdatePozMetrajPricesFromTeklifCommandResponse>
    {
        public long TalepTeklifId { get; set; }
    }

}