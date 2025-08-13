// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\IIhaleService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IIhaleService
    {
        Task<(int totalCount, List<Ihale> datas)> GetFilterAsync(int page, int size, long? projeId, string query, DateTime? baslangicTarihi, DateTime? bitisTarihi, CancellationToken cancellationToken);
        Task<Ihale> GetByIdAsync(long id, CancellationToken cancellationToken);
        Task<(bool result, long id, string message)> CreateAsync(Ihale model, CancellationToken cancellationToken);
        Task<(bool result, string message)> UpdateAsync(Ihale model, CancellationToken cancellationToken);
        Task<List<IhaleDokuman>> GetIhaleDokumansAsync(long ihaleId, CancellationToken cancellationToken);
        Task<(bool result, long id)> UploadIhaleDokumanAsync(long ihaleId, IFormFile file, EnumIhaleDokumanTuru dokumanTuru, CancellationToken cancellationToken);
        Task<bool> DeleteIhaleDokumanAsync(long id, CancellationToken cancellationToken);
        bool ValidateYillikOdenekDilimleri(string yillikOdenekDilimleriJson);
        bool ValidatePercentageFields(EnumAvansDurumu avansDurumu, decimal? avanYuzdesi);
        bool ValidateIsDeneyimOrani(decimal isDeneyimOrani);
        bool ValidateDovizKur(EnumDovizTuru dovizTuru, decimal kur);
        decimal GetDefaultKurForDoviz(EnumDovizTuru dovizTuru);
        string GetDovizTuruDisplayName(EnumDovizTuru dovizTuru);
    }
}