using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.UpdateBulkPrices
{
    public class UpdateBulkPricesCommandRequest : IRequest<UpdateBulkPricesCommandResponse>
    {
        public long PozKitabiId { get; set; }
        public decimal Oran { get; set; }
    }
}