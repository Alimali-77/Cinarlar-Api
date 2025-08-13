
// File: Bilicisoft.Ozerka.OfferApp.Application/Features/Sirkets/Commands/UpdateSirket/UpdateSirketCommandHandler.cs
using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.UpdateSirket
{
    public class UpdateSirketCommandHandler : IRequestHandler<UpdateSirketCommandRequest, SingleResponse<UpdateSirketCommandResponse>>
    {
        private readonly ISirketService _sirketService;
        private readonly IMapper _mapper;

        public UpdateSirketCommandHandler(ISirketService sirketService, IMapper mapper)
        {
            _sirketService = sirketService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateSirketCommandResponse>> Handle(UpdateSirketCommandRequest request, CancellationToken cancellationToken)
        {
            var dto = request.Model;

            // check existence
            var existing = await _sirketService.GetByIdAsync(dto.Id, cancellationToken);
            if (existing == null)
            {
                return new SingleErrorResponse<UpdateSirketCommandResponse>().Fail("Şirket bulunamadı.", 404);
            }

            // manually map
            existing.Ad = dto.Ad;
            existing.Kod = dto.Kod;
            existing.KisAd = dto.KisAd;
            existing.Adres = dto.Adres;
            existing.Telefon = dto.Telefon;
            existing.Email = dto.Email;
            existing.VergiNo = dto.VergiNo;
            existing.VergiDaire = dto.VergiDaire;
            existing.MersisNo = dto.MersisNo;

            var updated = await _sirketService.UpdateSirketAsync(existing, dto.Logo);
            if (!updated)
            {
                return new SingleErrorResponse<UpdateSirketCommandResponse>().Fail("Şirket güncellenemedi.", 500);
            }

            return new SingleSuccessResponse<UpdateSirketCommandResponse>().Success(new() { IsUpdated = true });
        }
    }
}