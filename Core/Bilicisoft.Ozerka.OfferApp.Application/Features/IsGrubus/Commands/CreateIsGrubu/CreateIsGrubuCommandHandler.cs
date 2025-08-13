using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CreateIsGrubu
{
    public class CreateIsGrubuCommandHandler : IRequestHandler<CreateIsGrubuCommandRequest, CreateIsGrubuCommandResponse>
    {
        private readonly IIsGrubuService _isGrubuService;
        private readonly IMapper _mapper;

        public CreateIsGrubuCommandHandler(IIsGrubuService isGrubuService, IMapper mapper)
        {
            _isGrubuService = isGrubuService;
            _mapper = mapper;
        }

        public async Task<CreateIsGrubuCommandResponse> Handle(CreateIsGrubuCommandRequest request, CancellationToken cancellationToken)
        {
            var isGrubu = _mapper.Map<IsGrubu>(request);
            var (isSuccess, id) = await _isGrubuService.CreateAsync(isGrubu, cancellationToken);

            return new CreateIsGrubuCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}