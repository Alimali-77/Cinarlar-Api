
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/SirketTedarikcis/Queries/GetSirketTedarikciById/GetSirketTedarikciByIdQueryHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciById
{
    public class GetSirketTedarikciByIdQueryHandler : IRequestHandler<GetSirketTedarikciByIdQueryRequest, SingleResponse<GetSirketTedarikciByIdQueryResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IMapper _mapper;

        public GetSirketTedarikciByIdQueryHandler(ISirketTedarikciService sirketTedarikciService, IMapper mapper)
        {
            _sirketTedarikciService = sirketTedarikciService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetSirketTedarikciByIdQueryResponse>> Handle(GetSirketTedarikciByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _sirketTedarikciService.GetByIdAsync(request.Id, cancellationToken);

            if (data == null)
            {
                return new SingleErrorResponse<GetSirketTedarikciByIdQueryResponse>().Fail("İlişki bulunamadı.", 404);
            }

            var mappedData = _mapper.Map<GetSirketTedarikciByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetSirketTedarikciByIdQueryResponse>().Success(mappedData);
        }
    }
}
