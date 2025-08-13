using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.UpdateTedarikci
{
    public class UpdateTedarikciCommandHandler : IRequestHandler<UpdateTedarikciCommandRequest, SingleResponse<UpdateTedarikciCommandResponse>>
    {
        private readonly ITedarikciService _tedarikciService;
        private readonly IMapper _mapper;

        public UpdateTedarikciCommandHandler(ITedarikciService tedarikciService, IMapper mapper)
        {
            _tedarikciService = tedarikciService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateTedarikciCommandResponse>> Handle(UpdateTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<Tedarikci>(request);
            var data = await _tedarikciService.UpdateAsync(mapModel, cancellationToken);

            return new SingleSuccessResponse<UpdateTedarikciCommandResponse>().Success(new() { Result = data });
        }
    }
}