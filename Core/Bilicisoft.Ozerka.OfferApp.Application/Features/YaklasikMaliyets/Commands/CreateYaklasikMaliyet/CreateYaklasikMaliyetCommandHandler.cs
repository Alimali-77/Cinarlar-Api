using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.CreateYaklasikMaliyet
{
    public class CreateYaklasikMaliyetCommandHandler : IRequestHandler<CreateYaklasikMaliyetCommandRequest, CreateYaklasikMaliyetCommandResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;
        private readonly IMapper _mapper;

        public CreateYaklasikMaliyetCommandHandler(IYaklasikMaliyetService yaklasikMaliyetService, IMapper mapper)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
            _mapper = mapper;
        }

        public async Task<CreateYaklasikMaliyetCommandResponse> Handle(CreateYaklasikMaliyetCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                // Ensure non-null strings
                request.Ad = request.Ad ?? "";
                request.Aciklama = request.Aciklama ?? "";

                var yaklasikMaliyet = _mapper.Map<YaklasikMaliyet>(request);
                var (isSuccess, id) = await _yaklasikMaliyetService.CreateAsync(yaklasikMaliyet, cancellationToken);

                return new CreateYaklasikMaliyetCommandResponse
                {
                    IsSuccess = isSuccess,
                    Id = id
                };
            }
            catch (Exception)
            {
                return new CreateYaklasikMaliyetCommandResponse
                {
                    IsSuccess = false,
                    Id = 0
                };
            }
        }
    }
}