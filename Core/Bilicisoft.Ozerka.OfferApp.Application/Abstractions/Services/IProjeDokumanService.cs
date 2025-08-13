using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IProjeDokumanService
    {
        Task<List<ProjeDokuman>> GetProjeDokumansAsync(long projeId, EnumProjeDokumanTuru? dokumanTuru, CancellationToken cancellationToken);
        Task<(bool result, long id)> UploadProjeDokumanAsync(long projeId, IFormFile file, EnumProjeDokumanTuru dokumanTuru, string klasorYolu, CancellationToken cancellationToken);
        Task<bool> DeleteProjeDokumanAsync(long id, CancellationToken cancellationToken);
        Task<bool> CreateKlasorAsync(long projeId, string klasorYolu, string klasorAdi, CancellationToken cancellationToken);
        Task<bool> DeleteKlasorAsync(long projeId, string klasorYolu, CancellationToken cancellationToken);
        Task<List<DokumanKlasorVM>> GetKlasorYapiAsync(long projeId, CancellationToken cancellationToken);
        Task<(bool success, byte[] fileData, string fileName, string contentType)> DownloadProjeDokumanAsync(long id, CancellationToken cancellationToken);
        Task<(bool success, byte[] fileData, string fileName, string contentType)> PreviewProjeDokumanAsync(long id, CancellationToken cancellationToken);
        Task<(bool success, ProjeDokuman dokuman)> GetProjeDokumanByIdAsync(long id, CancellationToken cancellationToken);
    }
}