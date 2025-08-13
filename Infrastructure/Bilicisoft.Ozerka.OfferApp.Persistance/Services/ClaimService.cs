using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Claims;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimReadRepository _claimReadRepository;
    private readonly IClaimWriteRepository _claimWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    public ClaimService(
        IClaimReadRepository claimReadRepository,
        IClaimWriteRepository claimWriteRepository,
        IUnitOfWork unitOfWork
        )
    {
        _claimReadRepository = claimReadRepository;
        _claimWriteRepository = claimWriteRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Claim>> GetClaims(CancellationToken cancellationToken)
    {
        List<Claim> claims = await _claimReadRepository.Query.ToListAsync(cancellationToken);
        return claims;
    }
}
