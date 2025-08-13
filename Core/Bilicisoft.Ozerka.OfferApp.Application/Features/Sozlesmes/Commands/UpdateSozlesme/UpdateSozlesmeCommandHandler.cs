using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.UpdateSozlesme
{

    public class UpdateSozlesmeCommandHandler : IRequestHandler<UpdateSozlesmeCommandRequest, UpdateSozlesmeCommandResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;
        private readonly IMapper _mapper;

        public UpdateSozlesmeCommandHandler(ISozlesmeService sozlesmeService, IMapper mapper)
        {
            _sozlesmeService = sozlesmeService;
            _mapper = mapper;
        }

        public async Task<UpdateSozlesmeCommandResponse> Handle(UpdateSozlesmeCommandRequest request, CancellationToken cancellationToken)
        {
            var sozlesme = _mapper.Map<Sozlesme>(request);
            var isSuccess = await _sozlesmeService.UpdateAsync(sozlesme, cancellationToken);

            return new UpdateSozlesmeCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}