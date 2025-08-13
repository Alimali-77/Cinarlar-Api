
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/SirketTedarikcis/Queries/GetSirketTedarikciById/GetSirketTedarikciByIdQueryRequest.cs
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciById
{
    public class GetSirketTedarikciByIdQueryRequest : IRequest<SingleResponse<GetSirketTedarikciByIdQueryResponse>>
    {
        public long Id { get; set; }
    }
}
