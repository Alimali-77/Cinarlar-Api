// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\SendToSatinalma\SendToSatinalmaCommandHandler.cs (UPDATED)
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.SendToSatinalma
{
    public class SendToSatinalmaCommandHandler : IRequestHandler<SendToSatinalmaCommandRequest, SendToSatinalmaCommandResponse>
    {
        private readonly IPozMetrajService _pozMetrajService;

        public SendToSatinalmaCommandHandler(IPozMetrajService pozMetrajService)
        {
            _pozMetrajService = pozMetrajService;
        }

        public async Task<SendToSatinalmaCommandResponse> Handle(SendToSatinalmaCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // Validate request
                if (request.PozMetrajIds == null || !request.PozMetrajIds.Any() || request.PozMetrajIds.All(id => id <= 0))
                {
                    return new SendToSatinalmaCommandResponse
                    {
                        IsSuccess = false,
                        PozMetrajSatinalmas = new List<PozMetrajSatinalmaVM>()
                    };
                }

                var pozMetrajSatinalmas = await _pozMetrajService.SendToSatinalmaAsync(
                    request.PozMetrajIds, cancellationToken);

                return new SendToSatinalmaCommandResponse
                {
                    IsSuccess = pozMetrajSatinalmas?.Count > 0,
                    PozMetrajSatinalmas = pozMetrajSatinalmas ?? new List<PozMetrajSatinalmaVM>()
                };
            }
            catch (Exception)
            {
                return new SendToSatinalmaCommandResponse
                {
                    IsSuccess = false,
                    PozMetrajSatinalmas = new List<PozMetrajSatinalmaVM>()
                };
            }
        }
    }
}