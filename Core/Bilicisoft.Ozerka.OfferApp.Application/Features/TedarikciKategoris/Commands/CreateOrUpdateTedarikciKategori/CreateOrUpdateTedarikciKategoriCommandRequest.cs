using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKategoris.Commands.CreateOrUpdateTedarikciKategori
{
    public class CreateOrUpdateTedarikciKategoriCommandRequest : IRequest<SingleResponse<CreateOrUpdateTedarikciKategoriCommandResponse>>
    {
        public long TedarikciId { get; set; }
        public List<long> SelectedKategoris { get; set; }
        public List<long> DeletedKategoris { get; set; }
    }
}
