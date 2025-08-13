using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;

public interface IClaimService
{
    Task<List<Claim>> GetClaims(CancellationToken cancellationToken);
}
