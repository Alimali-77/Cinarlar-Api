using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeFilter
{
    public class GetProjeFilterQueryRequest : IRequest<GetProjeFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string Query { get; set; }
        public long? MusteriId { get; set; }
        public long? SirketId { get; set; }
        public string Ulke { get; set; }
        public string Il { get; set; }
        public EnumProjeDurum? Durum { get; set; }
    }
}