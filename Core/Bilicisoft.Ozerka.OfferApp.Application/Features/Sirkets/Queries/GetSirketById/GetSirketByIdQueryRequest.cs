
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Queries/GetSirketById/GetSirketByIdQueryRequest.cs
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketById
{
    public class GetSirketByIdQueryRequest : IRequest<SingleResponse<GetSirketByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}