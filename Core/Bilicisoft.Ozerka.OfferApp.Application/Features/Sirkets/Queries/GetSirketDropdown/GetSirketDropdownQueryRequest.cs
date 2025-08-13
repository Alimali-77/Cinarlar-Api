// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Queries/GetSirketDropdown/GetSirketDropdownQueryRequest.cs

using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketDropdown
{
    public class GetSirketDropdownQueryRequest
        : IRequest<ListResponse<GetSirketDropdownQueryResponse>>
    {
    }
}
