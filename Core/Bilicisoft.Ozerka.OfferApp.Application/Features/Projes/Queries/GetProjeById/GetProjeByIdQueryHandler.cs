using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeById
{
    public class GetProjeByIdQueryHandler : IRequestHandler<GetProjeByIdQueryRequest, GetProjeByIdQueryResponse>
    {
        private readonly IProjeService _projeService;
        private readonly IMapper _mapper;
        private readonly ILogger<GetProjeByIdQueryHandler> _logger;

        public GetProjeByIdQueryHandler(IProjeService projeService, IMapper mapper, ILogger<GetProjeByIdQueryHandler> logger)
        {
            _projeService = projeService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<GetProjeByIdQueryResponse> Handle(GetProjeByIdQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Handling GetProjeById request for ID: {Id}", request.Id);

                // Get the basic project information (without ProjeOnays and ProjeYetkiliKisis)
                var proje = await _projeService.GetByIdAsync(request.Id, cancellationToken);

                if (proje == null)
                {
                    _logger.LogWarning("Project with ID {Id} not found", request.Id);
                    return new GetProjeByIdQueryResponse { Proje = null };
                }

                // Load ProjeOnays and ProjeYetkiliKisis separately to avoid Include issues
                var projeOnays = await _projeService.GetProjeOnaysAsync(request.Id, cancellationToken);
                var projeYetkiliKisis = await _projeService.GetProjeYetkiliKisisAsync(request.Id, cancellationToken);

                // Map the main project to DetailVM
                var projeDetail = _mapper.Map<ProjeDetailVM>(proje);
                if (projeDetail != null)
                {
                    // Map and assign the related collections
                    projeDetail.ProjeOnays = _mapper.Map<List<ProjeOnayVM>>(projeOnays ?? new List<ProjeOnay>());
                    projeDetail.ProjeYetkiliKisis = _mapper.Map<List<ProjeYetkiliKisiVM>>(projeYetkiliKisis ?? new List<ProjeYetkiliKisi>());
                }

                _logger.LogInformation("Successfully mapped project data for ID: {Id}", request.Id);

                return new GetProjeByIdQueryResponse
                {
                    Proje = projeDetail
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetProjeByIdQueryHandler for ID: {Id}", request.Id);
                return new GetProjeByIdQueryResponse { Proje = null };
            }
        }
    }
}