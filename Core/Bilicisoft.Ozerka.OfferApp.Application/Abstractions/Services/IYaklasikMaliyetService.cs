// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\IYaklasikMaliyetService.cs (UPDATED)
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IYaklasikMaliyetService
    {
        Task<(int totalCount, List<YaklasikMaliyet> datas)> GetFilterAsync(int page, int size, long projeId, string query, CancellationToken cancellationToken);
        Task<YaklasikMaliyet> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(YaklasikMaliyet model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(YaklasikMaliyet model, CancellationToken cancellationToken);

        Task<List<DigerGider>> GetDigerGidersAsync(long yaklasikMaliyetId, EnumGiderTuru? giderTuru, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateDigerGiderAsync(DigerGider model, CancellationToken cancellationToken);
        Task<bool> UpdateDigerGiderAsync(DigerGider model, CancellationToken cancellationToken);
        Task<bool> DeleteDigerGiderAsync(long id, CancellationToken cancellationToken);

        Task<YaklasikMaliyetOzetVM> GetYaklasikMaliyetOzetAsync(long yaklasikMaliyetId, CancellationToken cancellationToken);
        Task<PursantajTablosuVM> GetPursantajTablosuAsync(long yaklasikMaliyetId, CancellationToken cancellationToken);
    }
}