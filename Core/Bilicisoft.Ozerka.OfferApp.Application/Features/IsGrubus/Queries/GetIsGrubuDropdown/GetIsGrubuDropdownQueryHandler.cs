using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuDropdown
{
    public class GetIsGrubuDropdownQueryHandler : IRequestHandler<GetIsGrubuDropdownQueryRequest, GetIsGrubuDropdownQueryResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public GetIsGrubuDropdownQueryHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<GetIsGrubuDropdownQueryResponse> Handle(GetIsGrubuDropdownQueryRequest request, CancellationToken cancellationToken)
        {
            var dropdown = await _isGrubuService.GetDropdownByProjeIdAsync(request.ProjeId, cancellationToken);

            return new GetIsGrubuDropdownQueryResponse
            {
                IsGrublari = dropdown
            };
        }
    }
}