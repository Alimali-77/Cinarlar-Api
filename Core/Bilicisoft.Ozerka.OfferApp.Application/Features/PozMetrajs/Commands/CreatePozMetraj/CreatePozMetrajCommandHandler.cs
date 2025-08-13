// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\CreatePozMetraj\CreatePozMetrajCommandHandler.cs (UPDATED)
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.CreatePozMetraj
{
    public class CreatePozMetrajCommandHandler : IRequestHandler<CreatePozMetrajCommandRequest, CreatePozMetrajCommandResponse>
    {
        private readonly IPozMetrajService _pozMetrajService;
        private readonly IMapper _mapper;

        public CreatePozMetrajCommandHandler(IPozMetrajService pozMetrajService, IMapper mapper)
        {
            _pozMetrajService = pozMetrajService;
            _mapper = mapper;
        }

        public async Task<CreatePozMetrajCommandResponse> Handle(CreatePozMetrajCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // Ensure non-null strings
                request.PozNo = request.PozNo ?? "";
                request.ImalatinCinsi = request.ImalatinCinsi ?? "";
                request.Mahal = request.Mahal ?? "";

                var pozMetraj = _mapper.Map<PozMetraj>(request);

                // NEW: Ensure Teknik Ofis fields are properly set
                pozMetraj.IscilikNakliyeMontaj = request.IscilikNakliyeMontaj;
                pozMetraj.Malzeme = request.Malzeme;

                var (isSuccess, id) = await _pozMetrajService.CreatePozMetrajAsync(pozMetraj, cancellationToken);

                return new CreatePozMetrajCommandResponse
                {
                    IsSuccess = isSuccess,
                    Id = id
                };
            }
            catch (Exception)
            {
                return new CreatePozMetrajCommandResponse
                {
                    IsSuccess = false,
                    Id = 0
                };
            }
        }
    }
}