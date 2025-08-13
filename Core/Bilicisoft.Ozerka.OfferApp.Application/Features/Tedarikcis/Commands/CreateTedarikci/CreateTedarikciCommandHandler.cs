using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.CreateTedarikci
{
    public class CreateTedarikciCommandHandler : IRequestHandler<CreateTedarikciCommandRequest, SingleResponse<CreateTedarikciCommandResponse>>
    {
        private readonly ITedarikciService _tedarikciService;
        private readonly IMapper _mapper;

        public CreateTedarikciCommandHandler(ITedarikciService tedarikciService, IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciService = tedarikciService;
        }

        public async Task<SingleResponse<CreateTedarikciCommandResponse>> Handle(CreateTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<Tedarikci>(request);
            var data = await _tedarikciService.CreateAsync(mapModel, request.SirketIds, cancellationToken);

            return new SingleSuccessResponse<CreateTedarikciCommandResponse>().Success(new()
            {
                Id = data.id,
                Result = data.result
            });
        }
    }
}
