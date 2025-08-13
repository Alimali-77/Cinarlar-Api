using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.CreateSirket
{
    public class CreateSirketCommandHandler : IRequestHandler<CreateSirketCommandRequest, SingleResponse<CreateSirketCommandResponse>>
    {
        private readonly ISirketService _sirketService;
        private readonly IMapper _mapper;

        public CreateSirketCommandHandler(ISirketService sirketService, IMapper mapper)
        {
            _sirketService = sirketService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<CreateSirketCommandResponse>> Handle(CreateSirketCommandRequest request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Sirket>(request.Model);
            var (id, success) = await _sirketService.CreateSirketAsync(entity, request.Model.Logo, request.Model.TedarikciIds);

            if (!success)
            {
                return new SingleErrorResponse<CreateSirketCommandResponse>().Fail("Şirket oluşturulamadı.", 500);
            }

            return new SingleSuccessResponse<CreateSirketCommandResponse>().Success(new() { CreatedId = id });
        }
    }
}