
﻿using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuTree
{
    public class GetIsGrubuTreeQueryHandler : IRequestHandler<GetIsGrubuTreeQueryRequest, GetIsGrubuTreeQueryResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public GetIsGrubuTreeQueryHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<GetIsGrubuTreeQueryResponse> Handle(GetIsGrubuTreeQueryRequest request, CancellationToken cancellationToken)
        {
            var tree = await _isGrubuService.GetTreeByProjeIdAsync(request.ProjeId, cancellationToken);

            return new GetIsGrubuTreeQueryResponse
            {
                Tree = tree
            };
        }
    }
}