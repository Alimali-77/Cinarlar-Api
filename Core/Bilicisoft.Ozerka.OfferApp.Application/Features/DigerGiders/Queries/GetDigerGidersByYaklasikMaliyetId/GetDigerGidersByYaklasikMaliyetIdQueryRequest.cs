using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Queries.GetDigerGidersByYaklasikMaliyetId
{
    public class GetDigerGidersByYaklasikMaliyetIdQueryRequest : IRequest<GetDigerGidersByYaklasikMaliyetIdQueryResponse>
    {
        public long YaklasikMaliyetId { get; set; }
        public EnumGiderTuru? GiderTuru { get; set; }
    }

}