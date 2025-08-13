using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ils;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IIlService
    {
        Task<(int totalCount, List<Il> datas)> GetFilterAsync(int page, int size, string query, CancellationToken cancellationToken);
        Task<Il> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Il model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Il model, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
        Task<List<IlDropdownVM>> GetIlsDropdownAsync(CancellationToken cancellationToken);
    }
}