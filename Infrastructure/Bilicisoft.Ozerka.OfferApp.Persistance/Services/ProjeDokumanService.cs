using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class ProjeDokumanService : IProjeDokumanService
    {
        private readonly IProjeDokumanReadRepository _projeDokumanReadRepository;
        private readonly IProjeDokumanWriteRepository _projeDokumanWriteRepository;
        private readonly IDokumanWriteRepository _dokumanWriteRepository;
        private readonly IDokumanReadRepository _dokumanReadRepository;
        private readonly IProjeReadRepository _projeReadRepository;
        private readonly ILogger<ProjeDokumanService> _logger;

        public ProjeDokumanService(
            IProjeDokumanReadRepository projeDokumanReadRepository,
            IProjeDokumanWriteRepository projeDokumanWriteRepository,
            IDokumanWriteRepository dokumanWriteRepository,
            IDokumanReadRepository dokumanReadRepository,
            IProjeReadRepository projeReadRepository,
            ILogger<ProjeDokumanService> logger)
        {
            _projeDokumanReadRepository = projeDokumanReadRepository;
            _projeDokumanWriteRepository = projeDokumanWriteRepository;
            _dokumanWriteRepository = dokumanWriteRepository;
            _dokumanReadRepository = dokumanReadRepository;
            _projeReadRepository = projeReadRepository;
            _logger = logger;
        }

        public async Task<List<ProjeDokuman>> GetProjeDokumansAsync(
            long projeId, EnumProjeDokumanTuru? dokumanTuru, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Getting documents for project ID {ProjeId}", projeId);

                var baseQuery = _projeDokumanReadRepository
                    .GetWhere(d => d.ProjeId == projeId && d.Durum == CommonStatus.Active);

                if (dokumanTuru.HasValue)
                {
                    baseQuery = baseQuery.Where(d => d.EnumProjeDokumanTuru == dokumanTuru.Value);
                }

                var query = baseQuery.Include(d => d.Dokuman);

                var projeDokumans = await query.ToListAsync(cancellationToken);
                _logger.LogInformation("Found {Count} documents for project ID {ProjeId}", projeDokumans.Count, projeId);

                return projeDokumans;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving documents for project ID {ProjeId}", projeId);
                return new List<ProjeDokuman>();
            }
        }

        public async Task<(bool result, long id)> UploadProjeDokumanAsync(
            long projeId, IFormFile file, EnumProjeDokumanTuru dokumanTuru,
            string klasorYolu, CancellationToken cancellationToken)
        {
            try
            {
                if (file == null)
                {
                    _logger.LogWarning("Upload failed: File is null for project ID {ProjeId}", projeId);
                    return (false, 0);
                }

                var proje = await _projeReadRepository.GetWhere(p => p.Id == projeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    _logger.LogWarning("Upload failed: Project with ID {ProjeId} not found or inactive", projeId);
                    return (false, 0);
                }

                var folders = await GetKlasorYapiAsync(projeId, cancellationToken);

                if (!string.IsNullOrEmpty(klasorYolu))
                {
                    bool folderExists = ValidateFolderPath(folders, klasorYolu);
                    if (!folderExists)
                    {
                        _logger.LogWarning("Upload failed: Folder path '{KlasorYolu}' does not exist for project ID {ProjeId}",
                            klasorYolu, projeId);
                        return (false, 0);
                    }

                    var folderWithPath = FindFolderByPath(folders, klasorYolu);
                    if (folderWithPath != null && folderWithPath.HasSubfolders)
                    {
                        _logger.LogWarning("Upload failed: Cannot add files to folder '{KlasorYolu}' because it contains subfolders",
                            klasorYolu);
                        return (false, 0);
                    }
                }

                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream, cancellationToken);
                byte[] fileData = memoryStream.ToArray();

                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    var dokuman = new Dokuman
                    {
                        Ad = file.FileName,
                        Type = file.ContentType,
                        Base64String = Convert.ToBase64String(fileData),
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now
                    };

                    (bool dokumanResult, Dokuman dokumanEntity) = await _dokumanWriteRepository.InsertAsync(dokuman, cancellationToken);
                    if (!dokumanResult)
                    {
                        _logger.LogWarning("Upload failed: Could not insert document for project ID {ProjeId}", projeId);
                        return (false, 0);
                    }

                    await _dokumanWriteRepository.SaveAsync();

                    var projeDokuman = new ProjeDokuman
                    {
                        ProjeId = projeId,
                        DokumanId = dokumanEntity.Id,
                        EnumProjeDokumanTuru = dokumanTuru,
                        KlasorYolu = klasorYolu ?? "",
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now,
                        EkleyenId = 0
                    };

                    (bool projeDokumanResult, ProjeDokuman projeDokumanEntity) =
                        await _projeDokumanWriteRepository.InsertAsync(projeDokuman, cancellationToken);

                    if (!projeDokumanResult)
                    {
                        _logger.LogWarning("Upload failed: Could not insert project document for project ID {ProjeId}", projeId);
                        return (false, 0);
                    }

                    await _projeDokumanWriteRepository.SaveAsync();

                    scope.Complete();

                    _logger.LogInformation("Document uploaded successfully for project ID {ProjeId}", projeId);
                    return (true, projeDokumanEntity.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UploadProjeDokumanAsync for project ID {ProjeId}: {ErrorMessage}",
                    projeId, ex.Message);
                return (false, 0);
            }
        }

        public async Task<bool> DeleteProjeDokumanAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var projeDokuman = await _projeDokumanReadRepository.GetWhere(d => d.Id == id)
                    .Include(d => d.Dokuman)
                    .FirstOrDefaultAsync(cancellationToken);

                if (projeDokuman == null)
                {
                    _logger.LogWarning("Delete failed: Project document with ID {Id} not found", id);
                    return false;
                }

                var isFolder = projeDokuman.Dokuman.Type == "application/folder";

                if (isFolder)
                {
                    var hasSubItems = await _projeDokumanReadRepository
                        .GetWhere(d => d.ProjeId == projeDokuman.ProjeId &&
                                      d.Durum == CommonStatus.Active &&
                                      d.KlasorYolu.StartsWith(projeDokuman.KlasorYolu + "/"))
                        .AnyAsync(cancellationToken);

                    if (hasSubItems)
                    {
                        _logger.LogWarning("Delete failed: Folder contains items and cannot be deleted");
                        return false;
                    }
                }

                projeDokuman.Durum = CommonStatus.Deactive;
                projeDokuman.GuncellemeTarih = DateTime.Now;

                bool result = await _projeDokumanWriteRepository.UpdateAsync(projeDokuman);

                if (result)
                {
                    await _projeDokumanWriteRepository.SaveAsync();
                    _logger.LogInformation("Document with ID {Id} deleted successfully", id);
                }
                else
                {
                    _logger.LogWarning("Delete failed: Could not update project document with ID {Id}", id);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteProjeDokumanAsync for document ID {Id}: {ErrorMessage}",
                    id, ex.Message);
                return false;
            }
        }

        public async Task<bool> CreateKlasorAsync(
            long projeId, string klasorYolu, string klasorAdi, CancellationToken cancellationToken)
        {
            try
            {
                var proje = await _projeReadRepository.GetWhere(p => p.Id == projeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    _logger.LogWarning("Create folder failed: Project with ID {ProjeId} not found or inactive", projeId);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(klasorAdi) || klasorAdi.Contains("/"))
                {
                    _logger.LogWarning("Create folder failed: Invalid folder name '{KlasorAdi}'", klasorAdi);
                    return false;
                }

                var folders = await GetKlasorYapiAsync(projeId, cancellationToken);

                string newFolderPath = string.IsNullOrEmpty(klasorYolu) ? klasorAdi : $"{klasorYolu}/{klasorAdi}";

                if (FolderExists(folders, newFolderPath))
                {
                    _logger.LogWarning("Create folder failed: Folder path '{NewFolderPath}' already exists", newFolderPath);
                    return false;
                }

                if (!string.IsNullOrEmpty(klasorYolu))
                {
                    if (!FolderExists(folders, klasorYolu))
                    {
                        _logger.LogWarning("Create folder failed: Parent folder '{KlasorYolu}' does not exist", klasorYolu);
                        return false;
                    }

                    var parentFolder = FindFolderByPath(folders, klasorYolu);

                    if (parentFolder != null && parentFolder.HasFiles)
                    {
                        _logger.LogWarning("Create folder failed: Parent folder '{KlasorYolu}' contains files and cannot have subfolders",
                            klasorYolu);
                        return false;
                    }
                }

                if (!string.IsNullOrEmpty(klasorYolu) && !FolderExists(folders, klasorYolu))
                {
                    _logger.LogInformation("Parent folder '{KlasorYolu}' does not exist, creating it first", klasorYolu);

                    var segments = klasorYolu.Split('/');
                    string currentPath = "";

                    for (int i = 0; i < segments.Length; i++)
                    {
                        string segment = segments[i];

                        if (i == 0)
                            currentPath = segment;
                        else
                            currentPath = $"{currentPath}/{segment}";

                        if (!FolderExists(folders, currentPath))
                        {
                            bool parentCreated = await CreateFolderInDbAsync(projeId, currentPath, cancellationToken);
                            if (!parentCreated)
                            {
                                _logger.LogWarning("Failed to create parent folder '{CurrentPath}'", currentPath);
                                return false;
                            }

                            folders = await GetKlasorYapiAsync(projeId, cancellationToken);
                        }
                    }
                }

                bool result = await CreateFolderInDbAsync(projeId, newFolderPath, cancellationToken);

                _logger.LogInformation("Folder '{NewFolderPath}' created successfully for project ID {ProjeId}",
                    newFolderPath, projeId);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateKlasorAsync for project ID {ProjeId}: {ErrorMessage}",
                    projeId, ex.Message);
                return false;
            }
        }

        private async Task<bool> CreateFolderInDbAsync(long projeId, string folderPath, CancellationToken cancellationToken)
        {
            string folderName = folderPath.Contains("/")
                ? folderPath.Substring(folderPath.LastIndexOf('/') + 1)
                : folderPath;

            var dokumanTuru = MapFolderNameToDocumentType(folderName);

            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var dokuman = new Dokuman
                {
                    Ad = folderName,
                    Type = "application/folder",
                    Base64String = "",
                    Durum = CommonStatus.Active,
                    EklemeTarih = DateTime.Now
                };

                (bool dokumanResult, Dokuman dokumanEntity) = await _dokumanWriteRepository.InsertAsync(dokuman, cancellationToken);
                if (!dokumanResult)
                {
                    _logger.LogWarning("Create folder failed: Could not insert document for folder '{FolderPath}'", folderPath);
                    return false;
                }

                await _dokumanWriteRepository.SaveAsync();

                var folderDokuman = new ProjeDokuman
                {
                    ProjeId = projeId,
                    DokumanId = dokumanEntity.Id,
                    EnumProjeDokumanTuru = dokumanTuru,
                    KlasorYolu = folderPath,
                    Durum = CommonStatus.Active,
                    EklemeTarih = DateTime.Now
                };

                bool folderResult = await _projeDokumanWriteRepository.AddAsync(folderDokuman, cancellationToken);
                if (!folderResult)
                {
                    _logger.LogWarning("Create folder failed: Could not add project document for folder '{FolderPath}'", folderPath);
                    return false;
                }

                await _projeDokumanWriteRepository.SaveAsync();

                scope.Complete();

                return true;
            }
        }

        public async Task<bool> DeleteKlasorAsync(long projeId, string klasorYolu, CancellationToken cancellationToken)
        {
            try
            {
                var proje = await _projeReadRepository.GetWhere(p => p.Id == projeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null || string.IsNullOrEmpty(klasorYolu))
                {
                    _logger.LogWarning("Delete folder failed: Project with ID {ProjeId} not found or folder path is empty",
                        projeId);
                    return false;
                }

                var documentsInFolder = await _projeDokumanReadRepository
                    .GetWhere(d => d.ProjeId == projeId &&
                              d.Durum == CommonStatus.Active &&
                              (d.KlasorYolu == klasorYolu || d.KlasorYolu.StartsWith(klasorYolu + "/")))
                    .ToListAsync(cancellationToken);

                if (!documentsInFolder.Any())
                {
                    _logger.LogWarning("Delete folder failed: No documents found in folder '{KlasorYolu}' for project ID {ProjeId}",
                        klasorYolu, projeId);
                    return false;
                }

                using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    foreach (var doc in documentsInFolder)
                    {
                        doc.Durum = CommonStatus.Deactive;
                        doc.GuncellemeTarih = DateTime.Now;

                        bool updated = await _projeDokumanWriteRepository.UpdateAsync(doc);
                        if (!updated)
                        {
                            _logger.LogWarning("Delete folder failed: Could not update document {DocId}", doc.Id);
                            return false;
                        }
                    }

                    await _projeDokumanWriteRepository.SaveAsync();

                    scope.Complete();

                    _logger.LogInformation("Folder '{KlasorYolu}' deleted successfully for project ID {ProjeId}",
                        klasorYolu, projeId);
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteKlasorAsync for project ID {ProjeId}: {ErrorMessage}",
                    projeId, ex.Message);
                return false;
            }
        }

        public async Task<List<DokumanKlasorVM>> GetKlasorYapiAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Getting folder structure for project ID {ProjeId}", projeId);

                var allDocuments = await _projeDokumanReadRepository
                    .GetWhere(d => d.ProjeId == projeId && d.Durum == CommonStatus.Active)
                    .Include(d => d.Dokuman)
                    .ToListAsync(cancellationToken);

                var docDetailsDict = allDocuments.ToDictionary(d => d.Id, d => d);

                var folderPaths = new HashSet<string>();
                foreach (var doc in allDocuments)
                {
                    if (!string.IsNullOrEmpty(doc.KlasorYolu))
                    {
                        folderPaths.Add(doc.KlasorYolu);

                        string path = doc.KlasorYolu;
                        while (path.Contains("/"))
                        {
                            path = path.Substring(0, path.LastIndexOf('/'));
                            folderPaths.Add(path);
                        }
                    }
                }

                var rootFolders = new List<DokumanKlasorVM>();
                var allFolders = new Dictionary<string, DokumanKlasorVM>();

                foreach (var path in folderPaths.OrderBy(p => p))
                {
                    var lastSlashIndex = path.LastIndexOf('/');
                    var folderName = lastSlashIndex >= 0 ? path.Substring(lastSlashIndex + 1) : path;
                    var parentPath = lastSlashIndex >= 0 ? path.Substring(0, lastSlashIndex) : "";

                    var folder = new DokumanKlasorVM
                    {
                        KlasorYolu = path,
                        KlasorAdi = folderName,
                        IsKlasor = true,
                        AltKlasorler = new List<DokumanKlasorVM>(),
                        Dokumanlar = new List<DokumanVM>(),
                        HasFiles = allDocuments.Any(d => d.KlasorYolu == path && d.Dokuman.Type != "application/folder"),
                        HasSubfolders = false
                    };

                    allFolders[path] = folder;

                    if (string.IsNullOrEmpty(parentPath))
                    {
                        rootFolders.Add(folder);
                    }
                    else if (allFolders.ContainsKey(parentPath))
                    {
                        allFolders[parentPath].AltKlasorler.Add(folder);
                        allFolders[parentPath].HasSubfolders = true;
                    }
                }

                foreach (var doc in allDocuments.Where(d => d.Dokuman.Type != "application/folder"))
                {
                    var docVm = new DokumanVM
                    {
                        Id = doc.Id,
                        DokumanAdi = doc.Dokuman.Ad,
                        DokumanYolu = doc.KlasorYolu,
                        DokumanTuru = GetDokumanTuruName(doc.EnumProjeDokumanTuru),
                        EklemeTarih = doc.EklemeTarih,
                        EkleyenAdSoyad = doc.EkleyenId.HasValue ? "Kullanıcı" : "Sistem"
                    };

                    if (string.IsNullOrEmpty(doc.KlasorYolu))
                    {
                        var rootFolder = rootFolders.FirstOrDefault(f => f.KlasorAdi == "Root");

                        if (rootFolder == null)
                        {
                            rootFolder = new DokumanKlasorVM
                            {
                                KlasorYolu = "",
                                KlasorAdi = "Root",
                                IsKlasor = true,
                                AltKlasorler = new List<DokumanKlasorVM>(),
                                Dokumanlar = new List<DokumanVM>(),
                                HasFiles = true,
                                HasSubfolders = false
                            };

                            rootFolders.Add(rootFolder);
                        }

                        rootFolder.Dokumanlar.Add(docVm);
                        rootFolder.HasFiles = true;
                    }
                    else if (allFolders.ContainsKey(doc.KlasorYolu))
                    {
                        allFolders[doc.KlasorYolu].Dokumanlar.Add(docVm);
                        allFolders[doc.KlasorYolu].HasFiles = true;
                    }
                }

                _logger.LogInformation("Retrieved folder structure for project ID {ProjeId}, found {Count} root folders",
                    projeId, rootFolders.Count);

                return rootFolders;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetKlasorYapiAsync for project ID {ProjeId}: {ErrorMessage}",
                    projeId, ex.Message);
                return new List<DokumanKlasorVM>();
            }
        }

        public async Task<(bool success, byte[] fileData, string fileName, string contentType)> DownloadProjeDokumanAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var projeDokuman = await _projeDokumanReadRepository
                    .GetWhere(d => d.Id == id && d.Durum == CommonStatus.Active)
                    .Include(d => d.Dokuman)
                    .FirstOrDefaultAsync(cancellationToken);

                if (projeDokuman == null || projeDokuman.Dokuman == null)
                {
                    _logger.LogWarning("Download failed: Project document with ID {Id} not found", id);
                    return (false, null, null, null);
                }

                if (projeDokuman.Dokuman.Type == "application/folder")
                {
                    _logger.LogWarning("Download failed: Cannot download folder with ID {Id}", id);
                    return (false, null, null, null);
                }

                byte[] fileData = Convert.FromBase64String(projeDokuman.Dokuman.Base64String);

                _logger.LogInformation("Document with ID {Id} downloaded successfully", id);
                return (true, fileData, projeDokuman.Dokuman.Ad, projeDokuman.Dokuman.Type);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DownloadProjeDokumanAsync for document ID {Id}: {ErrorMessage}",
                    id, ex.Message);
                return (false, null, null, null);
            }
        }

        public async Task<(bool success, byte[] fileData, string fileName, string contentType)> PreviewProjeDokumanAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var projeDokuman = await _projeDokumanReadRepository
                    .GetWhere(d => d.Id == id && d.Durum == CommonStatus.Active)
                    .Include(d => d.Dokuman)
                    .FirstOrDefaultAsync(cancellationToken);

                if (projeDokuman == null || projeDokuman.Dokuman == null)
                {
                    _logger.LogWarning("Preview failed: Project document with ID {Id} not found", id);
                    return (false, null, null, null);
                }

                if (projeDokuman.Dokuman.Type == "application/folder")
                {
                    _logger.LogWarning("Preview failed: Cannot preview folder with ID {Id}", id);
                    return (false, null, null, null);
                }

                byte[] fileData = Convert.FromBase64String(projeDokuman.Dokuman.Base64String);

                _logger.LogInformation("Document with ID {Id} preview data retrieved successfully", id);
                return (true, fileData, projeDokuman.Dokuman.Ad, projeDokuman.Dokuman.Type);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PreviewProjeDokumanAsync for document ID {Id}: {ErrorMessage}",
                    id, ex.Message);
                return (false, null, null, null);
            }
        }

        public async Task<(bool success, ProjeDokuman dokuman)> GetProjeDokumanByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var projeDokuman = await _projeDokumanReadRepository
                    .GetWhere(d => d.Id == id && d.Durum == CommonStatus.Active)
                    .Include(d => d.Dokuman)
                    .FirstOrDefaultAsync(cancellationToken);

                if (projeDokuman == null)
                {
                    _logger.LogWarning("Project document with ID {Id} not found", id);
                    return (false, null);
                }

                _logger.LogInformation("Project document with ID {Id} retrieved successfully", id);
                return (true, projeDokuman);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetProjeDokumanByIdAsync for document ID {Id}: {ErrorMessage}",
                    id, ex.Message);
                return (false, null);
            }
        }

        private bool ValidateFolderPath(List<DokumanKlasorVM> folders, string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath))
                return true;

            return FolderExists(folders, folderPath);
        }

        private bool FolderExists(List<DokumanKlasorVM> folders, string folderPath)
        {
            foreach (var folder in folders)
            {
                if (folder.KlasorYolu == folderPath)
                    return true;

                if (FolderExists(folder.AltKlasorler, folderPath))
                    return true;
            }

            return false;
        }

        private DokumanKlasorVM FindFolderByPath(List<DokumanKlasorVM> folders, string folderPath)
        {
            foreach (var folder in folders)
            {
                if (folder.KlasorYolu == folderPath)
                    return folder;

                var subResult = FindFolderByPath(folder.AltKlasorler, folderPath);
                if (subResult != null)
                    return subResult;
            }

            return null;
        }

        private string GetDokumanTuruName(EnumProjeDokumanTuru dokumanTuru)
        {
            return dokumanTuru switch
            {
                EnumProjeDokumanTuru.Ihale => "İhale",
                EnumProjeDokumanTuru.SartnameVeProjeler => "Şartname ve Projeler",
                EnumProjeDokumanTuru.Kesif => "Keşif",
                EnumProjeDokumanTuru.Sozlesme => "Sözleşme",
                EnumProjeDokumanTuru.YerTeslim => "Yer Teslim",
                EnumProjeDokumanTuru.IsProgrami => "İş Programı",
                EnumProjeDokumanTuru.Hakedis => "Hakediş",
                EnumProjeDokumanTuru.GenelIsTakibi => "Genel İş Takibi",
                EnumProjeDokumanTuru.Raporlar => "Raporlar",
                EnumProjeDokumanTuru.GelenYazi => "Gelen Yazı",
                EnumProjeDokumanTuru.GidenYazi => "Giden Yazı",
                EnumProjeDokumanTuru.Taseronlar => "Taşeronlar",
                EnumProjeDokumanTuru.Diger => "Diğer",
                _ => "Bilinmeyen"
            };
        }

        private EnumProjeDokumanTuru MapFolderNameToDocumentType(string folderName)
        {
            return folderName switch
            {
                "İhale" => EnumProjeDokumanTuru.Ihale,
                "Şartname ve Projeler" => EnumProjeDokumanTuru.SartnameVeProjeler,
                "Keşif" => EnumProjeDokumanTuru.Kesif,
                "Sözleşme" => EnumProjeDokumanTuru.Sozlesme,
                "Yer Teslim" => EnumProjeDokumanTuru.YerTeslim,
                "İş Programı" => EnumProjeDokumanTuru.IsProgrami,
                "Hakediş" => EnumProjeDokumanTuru.Hakedis,
                "Genel İş Takibi" => EnumProjeDokumanTuru.GenelIsTakibi,
                "Raporlar" => EnumProjeDokumanTuru.Raporlar,
                "Gelen Yazı" => EnumProjeDokumanTuru.GelenYazi,
                "Giden Yazı" => EnumProjeDokumanTuru.GidenYazi,
                "Taşeronlar" => EnumProjeDokumanTuru.Taseronlar,
                _ => EnumProjeDokumanTuru.Diger
            };
        }
    }
}