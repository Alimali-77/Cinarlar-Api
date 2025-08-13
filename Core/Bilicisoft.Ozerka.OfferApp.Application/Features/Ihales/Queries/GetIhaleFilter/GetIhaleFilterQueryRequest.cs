using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Queries.GetIhaleFilter
{

    public class GetIhaleFilterQueryRequest : IRequest<GetIhaleFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long? ProjeId { get; set; }
        public string Query { get; set; }
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
    }

}
