
// File: Bilicisoft.Ozerka.OfferApp.Application/Abstractions/Services/ISirketService.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ISirketService
    {
        Task<List<SirketListDropdownVM>> GetSirketsByDropdownAsync(CancellationToken cancellationToken);
        Task<(long id, bool success)> CreateSirketAsync(Sirket entity, IFormFile? file, List<long>? tedarikciIds = null);
        Task<bool> UpdateSirketAsync(Sirket entity, IFormFile? file);
        Task<bool> DeleteSirketAsync(long id);
        Task<Sirket?> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(List<Sirket> data, int totalCount)> GetAllSirketsAsync(
            string? keyword, int page, int size, long? tedarikciId, CancellationToken cancellationToken);

        // New methods for Sirket-Tedarikci relationship
        Task<List<TedarikciBriefVM>> GetAssociatedTedarikcisAsync(long sirketId, CancellationToken cancellationToken);
    }
}
