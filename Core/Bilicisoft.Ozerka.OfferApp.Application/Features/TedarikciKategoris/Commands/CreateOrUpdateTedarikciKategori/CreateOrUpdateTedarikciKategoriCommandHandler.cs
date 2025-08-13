using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKategoris.Commands.CreateOrUpdateTedarikciKategori
{
    public class CreateOrUpdateTedarikciKategoriCommandHandler : IRequestHandler<CreateOrUpdateTedarikciKategoriCommandRequest, SingleResponse<CreateOrUpdateTedarikciKategoriCommandResponse>>
    {
        private readonly ITedarikciKategoriService _tedarikciKategoriService;
        private readonly IMapper _mapper;
        public CreateOrUpdateTedarikciKategoriCommandHandler(ITedarikciKategoriService tedarikciKategoriService, IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciKategoriService = tedarikciKategoriService;
        }

        public async Task<SingleResponse<CreateOrUpdateTedarikciKategoriCommandResponse>> Handle(CreateOrUpdateTedarikciKategoriCommandRequest request, CancellationToken cancellationToken)
        {
            bool data = await _tedarikciKategoriService.CreateOrUpdateAsync(request.TedarikciId, request.SelectedKategoris, request.DeletedKategoris, cancellationToken);
            return new SingleSuccessResponse<CreateOrUpdateTedarikciKategoriCommandResponse>().Success(new() { Result = data });
        }
    }
}
