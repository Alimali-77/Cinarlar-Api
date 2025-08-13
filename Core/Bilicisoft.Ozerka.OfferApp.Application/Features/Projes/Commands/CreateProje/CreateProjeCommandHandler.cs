using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.CreateProje
{
    public class CreateProjeCommandHandler : IRequestHandler<CreateProjeCommandRequest, CreateProjeCommandResponse>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;

        public CreateProjeCommandHandler(IProjeService projeService, IMapper mapper)
        {
            _projeService = projeService;
            _mapper = mapper;
        }

        public async Task<CreateProjeCommandResponse> Handle(CreateProjeCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var proje = _mapper.Map<Proje>(request);
                if (proje == null)
                {
                    return new CreateProjeCommandResponse { IsSuccess = false, Id = 0 };
                }

                var (isSuccess, id) = await _projeService.CreateAsync(proje, cancellationToken);

                return new CreateProjeCommandResponse
                {
                    IsSuccess = isSuccess,
                    Id = id
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateProjeCommandHandler: {ex.Message}");
                return new CreateProjeCommandResponse { IsSuccess = false, Id = 0 };
            }
        }
    }
}