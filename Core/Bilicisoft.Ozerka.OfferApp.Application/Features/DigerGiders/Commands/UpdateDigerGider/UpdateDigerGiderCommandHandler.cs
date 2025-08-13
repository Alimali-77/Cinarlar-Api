using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.UpdateDigerGider
{
    public class UpdateDigerGiderCommandHandler : IRequestHandler<UpdateDigerGiderCommandRequest, UpdateDigerGiderCommandResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;
        private readonly IMapper _mapper;

        public UpdateDigerGiderCommandHandler(IYaklasikMaliyetService yaklasikMaliyetService, IMapper mapper)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
            _mapper = mapper;
        }

        public async Task<UpdateDigerGiderCommandResponse> Handle(UpdateDigerGiderCommandRequest request, CancellationToken cancellationToken)
        {
            var digerGider = _mapper.Map<DigerGider>(request);
            var isSuccess = await _yaklasikMaliyetService.UpdateDigerGiderAsync(digerGider, cancellationToken);

            return new UpdateDigerGiderCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
