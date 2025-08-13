using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalepBySatis
{
    public class UpdateTalepBySatisCommandHandler: IRequestHandler<UpdateTalepBySatisCommandRequest, SingleResponse<UpdateTalepBySatisCommandResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public UpdateTalepBySatisCommandHandler(
            ITalepService talepService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepService = talepService;
        }

        public async Task<SingleResponse<UpdateTalepBySatisCommandResponse>> Handle(UpdateTalepBySatisCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<TalepTeklifUpdateModel>(request);
            var data = await _talepService.UpdateAsync(request.Id, mapModel, cancellationToken);
            return new SingleSuccessResponse<UpdateTalepBySatisCommandResponse>().Success(new() { Result = data });
        }
    }
}
