
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Queries/GetSirketById/GetSirketByIdQueryHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketById
{
    public class GetSirketByIdQueryHandler : IRequestHandler<GetSirketByIdQueryRequest, SingleResponse<GetSirketByIdQueryResponse>>
    {
        private readonly ISirketService _sirketService;
        private readonly IMapper _mapper;

        public GetSirketByIdQueryHandler(ISirketService sirketService, IMapper mapper)
        {
            _sirketService = sirketService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetSirketByIdQueryResponse>> Handle(GetSirketByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var sirket = await _sirketService.GetByIdAsync(request.Id, cancellationToken);
            if (sirket == null)
            {
                return new SingleErrorResponse<GetSirketByIdQueryResponse>().Fail("Şirket bulunamadı.", 404);
            }

            var mapped = _mapper.Map<GetSirketByIdQueryResponse>(sirket);

            // Add associated tedarikci information
            mapped.AssociatedTedarikcis = await _sirketService.GetAssociatedTedarikcisAsync(request.Id, cancellationToken);

            return new SingleSuccessResponse<GetSirketByIdQueryResponse>().Success(mapped);
        }
    }
}