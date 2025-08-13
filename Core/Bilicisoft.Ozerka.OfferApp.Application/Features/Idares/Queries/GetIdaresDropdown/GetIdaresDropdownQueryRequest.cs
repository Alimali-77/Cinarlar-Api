using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdaresDropdown
{
    public class GetIdaresDropdownQueryRequest : IRequest<ListResponse<GetIdaresDropdownQueryResponse>>
    {
    }
}
