// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Commands\DeletePozMetrajHesaplama\DeletePozMetrajHesaplamaCommandRequest.cs
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.DeletePozMetrajHesaplama
{
    public class DeletePozMetrajHesaplamaCommandRequest : IRequest<DeletePozMetrajHesaplamaCommandResponse>
    {
        public long Id { get; set; }
    }
}