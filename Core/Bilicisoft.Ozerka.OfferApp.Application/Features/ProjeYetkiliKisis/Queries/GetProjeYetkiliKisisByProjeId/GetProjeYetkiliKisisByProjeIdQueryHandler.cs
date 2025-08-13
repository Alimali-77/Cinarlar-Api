using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Queries.GetProjeYetkiliKisisByProjeId
{
    public class GetProjeYetkiliKisisByProjeIdQueryHandler : IRequestHandler<GetProjeYetkiliKisisByProjeIdQueryRequest, List<GetProjeYetkiliKisisByProjeIdQueryResponse>>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;

        public GetProjeYetkiliKisisByProjeIdQueryHandler(IProjeService projeService, IMapper mapper)
        {
            _projeService = projeService;
            _mapper = mapper;
        }

        public async Task<List<GetProjeYetkiliKisisByProjeIdQueryResponse>> Handle(GetProjeYetkiliKisisByProjeIdQueryRequest request, CancellationToken cancellationToken)
        {
            var yetkiliKisis = await _projeService.GetProjeYetkiliKisisAsync(request.ProjeId, cancellationToken);
            var mappedData = _mapper.Map<List<ProjeYetkiliKisiVM>>(yetkiliKisis);

            var result = new List<GetProjeYetkiliKisisByProjeIdQueryResponse>();
            foreach (var item in mappedData)
            {
                result.Add(new GetProjeYetkiliKisisByProjeIdQueryResponse { YetkiliKisi = item });
            }

            return result;
        }
    }
}