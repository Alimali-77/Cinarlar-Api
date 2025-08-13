using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.UpdateIsGrubu
{
    public class UpdateIsGrubuCommandHandler : IRequestHandler<UpdateIsGrubuCommandRequest, UpdateIsGrubuCommandResponse>
    {
        private readonly IIsGrubuService _isGrubuService;
        private readonly IMapper _mapper;

        public UpdateIsGrubuCommandHandler(IIsGrubuService isGrubuService, IMapper mapper)
        {
            _isGrubuService = isGrubuService;
            _mapper = mapper;
        }

        public async Task<UpdateIsGrubuCommandResponse> Handle(UpdateIsGrubuCommandRequest request, CancellationToken cancellationToken)
        {
            var isGrubu = _mapper.Map<IsGrubu>(request);
            var isSuccess = await _isGrubuService.UpdateAsync(isGrubu, cancellationToken);

            return new UpdateIsGrubuCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}