using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlsDropdown
{
    public class GetIlsDropdownQueryRequest : IRequest<List<GetIlsDropdownQueryResponse>>
    {
    }
}