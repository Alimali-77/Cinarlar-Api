// File: Bilicisoft.Ozerka.OfferApp.Application/Abstractions/Services/ITedarikciService.cs
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface ITedarikciService
    {
        Task<List<TalepTedarikciListVM>> GetTedarikcisByIdsAsync(List<long> tedarikciIds);
        Task<TedarikciDetailVM> GetDetailByIdAsync(long tedarikciId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Tedarikci model, List<long>? sirketIds, CancellationToken cancellationToken);
        Task<TedarikciSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(int totalCount, List<TedarikciListVM> datas)> GetFilterAsync(int page, int size, string? query, KategoriFilterSearchVM searchModel, long? sirketId, CancellationToken cancellationToken);
        Task<(int totalCount, List<TedarikciTalepListVM> datas)> GetFilterByKategoriAsync(int page, int size, List<long> kategoris, long? sirketId, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Tedarikci model, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id);

        // New methods for Sirket-Tedarikci relationship
        Task<List<SirketBriefVM>> GetAssociatedSirketsAsync(long tedarikciId, CancellationToken cancellationToken);
    }
}