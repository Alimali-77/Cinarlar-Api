using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeBySef
{
    public class GetSantiyeBySefQueryRequest : IRequest<ListResponse<GetSantiyeBySefQueryResponse>>
    {
        public bool All { get; set; } = false;
    }
}
