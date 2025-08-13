using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.UpdateYaklasikMaliyet
{
    public class UpdateYaklasikMaliyetCommandHandler : IRequestHandler<UpdateYaklasikMaliyetCommandRequest, UpdateYaklasikMaliyetCommandResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;
        private readonly IMapper _mapper;

        public UpdateYaklasikMaliyetCommandHandler(IYaklasikMaliyetService yaklasikMaliyetService, IMapper mapper)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
            _mapper = mapper;
        }

        public async Task<UpdateYaklasikMaliyetCommandResponse> Handle(UpdateYaklasikMaliyetCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // Ensure non-null strings
                request.Ad = request.Ad ?? "";
                request.Aciklama = request.Aciklama ?? "";

                var yaklasikMaliyet = _mapper.Map<YaklasikMaliyet>(request);
                var isSuccess = await _yaklasikMaliyetService.UpdateAsync(yaklasikMaliyet, cancellationToken);

                return new UpdateYaklasikMaliyetCommandResponse
                {
                    IsSuccess = isSuccess
                };
            }
            catch (Exception)
            {
                return new UpdateYaklasikMaliyetCommandResponse
                {
                    IsSuccess = false
                };
            }
        }
    }
}