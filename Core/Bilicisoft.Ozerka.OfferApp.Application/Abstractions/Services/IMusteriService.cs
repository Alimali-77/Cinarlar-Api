using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Musteris;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IMusteriService
    {
        Task<(int totalCount, List<Musteri> datas)> GetFilterAsync(int page, int size, string query, CancellationToken cancellationToken);
        Task<Musteri> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(Musteri model, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Musteri model, CancellationToken cancellationToken);
        Task<List<MusteriDropdownVM>> GetMusterisDropdownAsync(CancellationToken cancellationToken);
        Task<List<MusteriYetkiliKisi>> GetMusteriYetkiliKisisAsync(long musteriId, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateMusteriYetkiliKisiAsync(MusteriYetkiliKisi model, CancellationToken cancellationToken);
        Task<bool> UpdateMusteriYetkiliKisiAsync(MusteriYetkiliKisi model, CancellationToken cancellationToken);
        Task<bool> DeleteMusteriYetkiliKisiAsync(long id, CancellationToken cancellationToken);
    }
}
