using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoris;

public class GetKategorisQueryHandler : IRequestHandler<GetKategorisQueryRequest, ListResponse<GetKategorisQueryResponse>>
{
    private readonly IKategoriService _kategoriService;
    private readonly IMapper _mapper;
    public GetKategorisQueryHandler(IKategoriService kategoriService, IMapper mapper)
    {
        _kategoriService = kategoriService;
        _mapper = mapper;
    }

    public async Task<ListResponse<GetKategorisQueryResponse>> Handle(GetKategorisQueryRequest request, CancellationToken cancellationToken)
    {
        List<Kategori> datas = await _kategoriService.GetKategorisAsync(request.UstKategoriId, request.IsAll, cancellationToken);
        List<GetKategorisQueryResponse> mapDatas = _mapper.Map<List<GetKategorisQueryResponse>>(datas);
        return new ListSuccessResponse<GetKategorisQueryResponse>().Success(mapDatas);
    }
}
