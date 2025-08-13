using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoriById
{
    public class GetKategoriByIdQueryHandler : IRequestHandler<GetKategoriByIdQueryRequest, SingleResponse<GetKategoriByIdQueryResponse>>
    {
        private readonly IKategoriService _kategoriService;
        private readonly IMapper _mapper;
        public GetKategoriByIdQueryHandler(IKategoriService kategoriService, IMapper mapper)
        {
            _mapper = mapper;
            _kategoriService = kategoriService;
        }

        public async Task<SingleResponse<GetKategoriByIdQueryResponse>> Handle(GetKategoriByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _kategoriService.GetByIdAsync(request.Id, cancellationToken);
            var mapData = _mapper.Map<GetKategoriByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetKategoriByIdQueryResponse>().Success(mapData);
        }
    }
}
