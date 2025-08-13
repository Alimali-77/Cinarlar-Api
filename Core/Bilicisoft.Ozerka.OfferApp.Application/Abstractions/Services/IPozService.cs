using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IPozService
    {
        Task<List<PozKitabi>> GetPozKitabisAsync(CancellationToken cancellationToken);
        Task<(int totalCount, List<Poz> datas)> GetFilterAsync(PozFilterModel filterModel, CancellationToken cancellationToken);
        Task<Poz> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<Poz> GetByKodAsync(string pozNo, long? pozKitabiId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Poz model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Poz model, CancellationToken cancellationToken);
        Task<bool> UpdateBulkPricesAsync(long pozKitabiId, decimal oran, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreatePozKitabiAsync(PozKitabi model, CancellationToken cancellationToken);
        Task<bool> UpdatePozKitabiAsync(PozKitabi model, CancellationToken cancellationToken);

        // IsGrubu integration methods
        Task<List<Poz>> GetByIsGrubuIdAsync(long isGrubuId, bool includeChildren, CancellationToken cancellationToken);
        Task<bool> BulkUpdateIsGrubuAsync(List<long> pozIds, long? isGrubuId, CancellationToken cancellationToken);
        Task<int> GetCountByIsGrubuAsync(long isGrubuId, bool includeChildren, CancellationToken cancellationToken);
    }
}