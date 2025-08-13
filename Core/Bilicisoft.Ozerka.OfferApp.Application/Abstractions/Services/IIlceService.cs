using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ilces;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IIlceService
    {
        Task<(int totalCount, List<Ilce> datas)> GetFilterAsync(int page, int size, string query, long? sehirId, CancellationToken cancellationToken);
        Task<Ilce> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Ilce model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Ilce model, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
        Task<List<IlceDropdownVM>> GetIlcesBySehirIdAsync(long sehirId, CancellationToken cancellationToken);
        Task<List<IlceDropdownVM>> GetIlcesDropdownAsync(CancellationToken cancellationToken);
    }
}