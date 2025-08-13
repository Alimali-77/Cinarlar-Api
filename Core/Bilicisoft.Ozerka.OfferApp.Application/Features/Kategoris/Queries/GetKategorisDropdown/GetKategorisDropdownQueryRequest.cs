using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisDropdown
{
    public class GetKategorisDropdownQueryRequest : IRequest<ListResponse<GetKategorisDropdownQueryResponse>>
    {
        public long UstKategoriId { get; set; }
    }
}
