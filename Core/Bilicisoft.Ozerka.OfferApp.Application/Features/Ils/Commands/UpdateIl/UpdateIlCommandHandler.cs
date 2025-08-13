using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.UpdateIl
{
    public class UpdateIlCommandHandler : IRequestHandler<UpdateIlCommandRequest, UpdateIlCommandResponse>
    {
        private readonly IIlService _ilService;
        private readonly IMapper _mapper;

        public UpdateIlCommandHandler(IIlService ilService, IMapper mapper)
        {
            _ilService = ilService;
            _mapper = mapper;
        }

        public async Task<UpdateIlCommandResponse> Handle(UpdateIlCommandRequest request, CancellationToken cancellationToken)
        {
            var il = _mapper.Map<Il>(request);
            var isSuccess = await _ilService.UpdateAsync(il, cancellationToken);

            return new UpdateIlCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}