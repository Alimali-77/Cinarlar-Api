// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Queries\GetIsGrubuById\GetIsGrubuByIdQueryHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuById
{
    public class GetIsGrubuByIdQueryHandler : IRequestHandler<GetIsGrubuByIdQueryRequest, GetIsGrubuByIdQueryResponse>
    {
        private readonly IIsGrubuService _isGrubuService;
        private readonly IMapper _mapper;

        public GetIsGrubuByIdQueryHandler(IIsGrubuService isGrubuService, IMapper mapper)
        {
            _isGrubuService = isGrubuService;
            _mapper = mapper;
        }

        public async Task<GetIsGrubuByIdQueryResponse> Handle(GetIsGrubuByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var isGrubu = await _isGrubuService.GetByIdAsync(request.Id, cancellationToken);
            var mappedData = _mapper.Map<IsGrubuListVM>(isGrubu);

            return new GetIsGrubuByIdQueryResponse
            {
                IsGrubu = mappedData,
                IsSuccess = isGrubu != null
            };
        }
    }
}