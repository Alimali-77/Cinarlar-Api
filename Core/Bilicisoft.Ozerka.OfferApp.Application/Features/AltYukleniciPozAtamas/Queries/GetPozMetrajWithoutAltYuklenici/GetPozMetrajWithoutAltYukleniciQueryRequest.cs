using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Queries.GetPozMetrajWithoutAltYuklenici
{
    public class GetPozMetrajWithoutAltYukleniciQueryRequest : IRequest<GetPozMetrajWithoutAltYukleniciQueryResponse>
    {
        public long ProjeId { get; set; }
    }
}
