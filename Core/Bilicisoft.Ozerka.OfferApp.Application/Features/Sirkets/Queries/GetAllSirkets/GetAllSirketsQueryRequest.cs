
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Queries/GetAllSirkets/GetAllSirketsQueryRequest.cs
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAllSirkets
{
    public class GetAllSirketsQueryRequest : IRequest<PagedResponse<GetAllSirketsQueryResponse>>
    {
        public string? Keyword { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long? TedarikciId { get; set; } // New: Filter by TedarikciId
    }
}