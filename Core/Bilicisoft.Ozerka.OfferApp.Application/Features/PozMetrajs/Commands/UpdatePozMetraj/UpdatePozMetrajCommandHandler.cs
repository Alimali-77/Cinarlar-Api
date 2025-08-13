// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\UpdatePozMetraj\UpdatePozMetrajCommandHandler.cs (UPDATED)
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.UpdatePozMetraj
{
    public class UpdatePozMetrajCommandHandler : IRequestHandler<UpdatePozMetrajCommandRequest, UpdatePozMetrajCommandResponse>
    {
        private readonly IPozMetrajService _pozMetrajService;
        private readonly IPozMetrajReadRepository _pozMetrajReadRepository;
        private readonly IMapper _mapper;

        public UpdatePozMetrajCommandHandler(
            IPozMetrajService pozMetrajService,
            IPozMetrajReadRepository pozMetrajReadRepository,
            IMapper mapper)
        {
            _pozMetrajService = pozMetrajService;
            _pozMetrajReadRepository = pozMetrajReadRepository;
            _mapper = mapper;
        }

        public async Task<UpdatePozMetrajCommandResponse> Handle(UpdatePozMetrajCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine($"UpdatePozMetrajCommandHandler: Processing request for PozMetraj ID: {request.Id}");

                if (request.Id <= 0)
                {
                    Console.WriteLine("UpdatePozMetrajCommandHandler: Invalid ID: ID must be greater than 0");
                    return new UpdatePozMetrajCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Invalid ID: ID must be greater than 0"
                    };
                }

                // Get the existing PozMetraj to preserve TalepId and IsSatinalmaGonderildi
                var existingPozMetraj = await _pozMetrajReadRepository.GetWhere(p => p.Id == request.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingPozMetraj == null)
                {
                    Console.WriteLine($"UpdatePozMetrajCommandHandler: PozMetraj with ID {request.Id} not found");
                    return new UpdatePozMetrajCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = $"PozMetraj with ID {request.Id} not found"
                    };
                }

                // Validate and sanitize input
                request.PozNo = request.PozNo ?? "";
                request.ImalatinCinsi = request.ImalatinCinsi ?? "";
                request.Mahal = request.Mahal ?? "";

                // Apply safe defaults to prevent null/zero issues
                if (!request.SecilenFiyat.HasValue || request.SecilenFiyat.Value <= 0)
                {
                    request.SecilenFiyat = request.BirimFiyat > 0 ? request.BirimFiyat : 1;
                }

                Console.WriteLine($"UpdatePozMetrajCommandHandler: Mapping request for ID: {request.Id}");

                try
                {
                    var pozMetraj = _mapper.Map<PozMetraj>(request);

                    // Preserve the existing TalepId and IsSatinalmaGonderildi
                    pozMetraj.TalepId = existingPozMetraj.TalepId;
                    pozMetraj.IsSatinalmaGonderildi = existingPozMetraj.IsSatinalmaGonderildi;

                    // NEW: Ensure all fields including Teknik Ofis fields are properly set
                    pozMetraj.SatinalmaIscilik = request.SatinalmaIscilik;
                    pozMetraj.SatinalmaNakliye = request.SatinalmaNakliye;
                    pozMetraj.SatinalmaMontaj = request.SatinalmaMontaj;
                    pozMetraj.SatinalmaToplamFiyat = request.SatinalmaToplamFiyat;
                    pozMetraj.IscilikNakliyeMontaj = request.IscilikNakliyeMontaj;
                    pozMetraj.Malzeme = request.Malzeme;

                    Console.WriteLine($"UpdatePozMetrajCommandHandler: Mapped PozMetraj ID: {pozMetraj.Id}, preserved TalepId: {pozMetraj.TalepId}");
                    Console.WriteLine($"UpdatePozMetrajCommandHandler: Teknik Ofis fields - IscilikNakliyeMontaj: {pozMetraj.IscilikNakliyeMontaj}, Malzeme: {pozMetraj.Malzeme}");

                    var (isSuccess, errorMessage) = await _pozMetrajService.UpdatePozMetrajAsync(pozMetraj, cancellationToken);

                    if (!isSuccess)
                    {
                        Console.WriteLine($"UpdatePozMetrajCommandHandler: Service update failed: {errorMessage}");
                    }

                    return new UpdatePozMetrajCommandResponse
                    {
                        IsSuccess = isSuccess,
                        ErrorMessage = errorMessage ?? (isSuccess ? null : "Unknown error occurred during update")
                    };
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"UpdatePozMetrajCommandHandler: Mapping or service error: {ex.Message}");
                    return new UpdatePozMetrajCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = $"Error during mapping or service call: {ex.Message}"
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdatePozMetrajCommandHandler: Unhandled exception: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new UpdatePozMetrajCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"An unexpected error occurred in handler: {ex.Message}"
                };
            }
        }
    }
}