using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoris;

public class GetKategorisQueryRequest : IRequest<ListResponse<GetKategorisQueryResponse>>
{
    public bool IsAll { get; set; } = false;
    public long UstKategoriId { get; set; } = 0;
}
