using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.DeleteKategori
{
    public class DeleteKategoriCommandRequest : IRequest<SingleResponse<DeleteKategoriCommandResponse>>
    {
        public long Id { get; set; }
    }
}
