using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.DeleteMusteriYetkiliKisi
{
    public class DeleteMusteriYetkiliKisiCommandRequest : IRequest<DeleteMusteriYetkiliKisiCommandResponse>
    {
        public long Id { get; set; }
    }
}