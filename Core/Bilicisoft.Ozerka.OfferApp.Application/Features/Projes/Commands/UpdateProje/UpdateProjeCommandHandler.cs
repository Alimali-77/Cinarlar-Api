using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.UpdateProje
{
    public class UpdateProjeCommandHandler : IRequestHandler<UpdateProjeCommandRequest, UpdateProjeCommandResponse>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;

        public UpdateProjeCommandHandler(IProjeService projeService, IMapper mapper)
        {
            _projeService = projeService;
            _mapper = mapper;
        }

        public async Task<UpdateProjeCommandResponse> Handle(UpdateProjeCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var proje = _mapper.Map<Proje>(request);
                if (proje == null)
                {
                    return new UpdateProjeCommandResponse { IsSuccess = false };
                }

                var isSuccess = await _projeService.UpdateAsync(proje, cancellationToken);

                return new UpdateProjeCommandResponse
                {
                    IsSuccess = isSuccess
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateProjeCommandHandler: {ex.Message}");
                return new UpdateProjeCommandResponse { IsSuccess = false };
            }
        }
    }
}