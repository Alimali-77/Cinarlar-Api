using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Musteris;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeOnays;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class ProjeService : IProjeService
    {
        private readonly IProjeReadRepository _projeReadRepository;
        private readonly IProjeWriteRepository _projeWriteRepository;
        private readonly IProjeOnayReadRepository _projeOnayReadRepository;
        private readonly IProjeOnayWriteRepository _projeOnayWriteRepository;
        private readonly IProjeYetkiliKisiReadRepository _projeYetkiliKisiReadRepository;
        private readonly IProjeYetkiliKisiWriteRepository _projeYetkiliKisiWriteRepository;
        private readonly IMusteriReadRepository _musteriReadRepository;
        private readonly ISirketReadRepository _sirketReadRepository;
        private readonly ISantiyeReadRepository _santiyeReadRepository;
        private readonly IDokumanWriteRepository _dokumanWriteRepository;
        private readonly IProjeDokumanWriteRepository _projeDokumanWriteRepository;
        private readonly ILogger<ProjeService> _logger;

        public ProjeService(
            IProjeReadRepository projeReadRepository,
            IProjeWriteRepository projeWriteRepository,
            IProjeOnayReadRepository projeOnayReadRepository,
            IProjeOnayWriteRepository projeOnayWriteRepository,
            IProjeYetkiliKisiReadRepository projeYetkiliKisiReadRepository,
            IProjeYetkiliKisiWriteRepository projeYetkiliKisiWriteRepository,
            IMusteriReadRepository musteriReadRepository,
            ISirketReadRepository sirketReadRepository,
            ISantiyeReadRepository santiyeReadRepository,
            IDokumanWriteRepository dokumanWriteRepository,
            IProjeDokumanWriteRepository projeDokumanWriteRepository,
            ILogger<ProjeService> logger)
        {
            _projeReadRepository = projeReadRepository;
            _projeWriteRepository = projeWriteRepository;
            _projeOnayReadRepository = projeOnayReadRepository;
            _projeOnayWriteRepository = projeOnayWriteRepository;
            _projeYetkiliKisiReadRepository = projeYetkiliKisiReadRepository;
            _projeYetkiliKisiWriteRepository = projeYetkiliKisiWriteRepository;
            _musteriReadRepository = musteriReadRepository;
            _sirketReadRepository = sirketReadRepository;
            _santiyeReadRepository = santiyeReadRepository;
            _dokumanWriteRepository = dokumanWriteRepository;
            _projeDokumanWriteRepository = projeDokumanWriteRepository;
            _logger = logger;
        }

        public async Task<(int totalCount, List<Proje> datas)> GetFilterAsync(
            int page, int size, string query, long? musteriId, long? sirketId, string ulke, string il,
            EnumProjeDurum? durum, CancellationToken cancellationToken)
        {
            try
            {
                // Ensure valid paging parameters
                page = page <= 0 ? 1 : page;
                size = size <= 0 ? 10 : size;

                var filteredQuery = _projeReadRepository.GetAll(false)
                    .Include(p => p.Musteri)
                    .Include(p => p.Sirket)
                    .Include(p => p.Santiye)
                    .Where(p => p.Durum == CommonStatus.Active);

                if (!string.IsNullOrWhiteSpace(query))
                {
                    query = query.ToLower();
                    filteredQuery = filteredQuery.Where(p =>
                        (p.ProjeKod != null && p.ProjeKod.ToLower().Contains(query)) ||
                        (p.ProjeAdi != null && p.ProjeAdi.ToLower().Contains(query)) ||
                        (p.KisaAd != null && p.KisaAd.ToLower().Contains(query)) ||
                        (p.Musteri != null && p.Musteri.Unvan != null && p.Musteri.Unvan.ToLower().Contains(query)) ||
                        (p.Sirket != null && p.Sirket.Ad != null && p.Sirket.Ad.ToLower().Contains(query)) ||
                        (p.Santiye != null && p.Santiye.Ad != null && p.Santiye.Ad.ToLower().Contains(query)));
                }

                if (musteriId.HasValue && musteriId.Value > 0)
                {
                    filteredQuery = filteredQuery.Where(p => p.MusteriId == musteriId.Value);
                }

                if (sirketId.HasValue && sirketId.Value > 0)
                {
                    filteredQuery = filteredQuery.Where(p => p.SirketId == sirketId.Value);
                }

                if (!string.IsNullOrWhiteSpace(ulke))
                {
                    filteredQuery = filteredQuery.Where(p => p.Musteri != null &&
                                                            p.Musteri.Ulke != null &&
                                                            p.Musteri.Ulke.ToLower() == ulke.ToLower());
                }

                if (!string.IsNullOrWhiteSpace(il))
                {
                    filteredQuery = filteredQuery.Where(p => p.Musteri != null &&
                                                           p.Musteri.Il != null &&
                                                           p.Musteri.Il.ToLower() == il.ToLower());
                }

                if (durum.HasValue)
                {
                    filteredQuery = filteredQuery.Where(p => p.EnumProjeDurum == durum.Value);
                }

                var totalCount = await filteredQuery.CountAsync(cancellationToken);
                var datas = await filteredQuery
                    .OrderByDescending(p => p.EklemeTarih)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync(cancellationToken);

                return (totalCount, datas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetFilterAsync with query: {Query}", query);
                return (0, new List<Proje>());
            }
        }

        public async Task<Proje> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Attempting to get project with ID: {Id}", id);

                // FIXED: Removed problematic Include statements for ProjeOnays and ProjeYetkiliKisis
                // These are loaded separately by the handler anyway, so including them here
                // causes unnecessary complexity and potential Include issues
                var proje = await _projeReadRepository.GetWhere(p => p.Id == id && p.Durum == CommonStatus.Active)
                    .Include(p => p.Musteri)
                    .Include(p => p.Sirket)
                    .Include(p => p.Santiye)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    _logger.LogWarning("Project with ID {Id} not found or inactive", id);
                }
                else
                {
                    _logger.LogInformation("Successfully retrieved project with ID: {Id}, Name: {Name}",
                        id, proje.ProjeAdi);
                }

                return proje;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetByIdAsync for project ID: {Id}", id);
                return null;
            }
        }

        public async Task<(bool result, long id)> CreateAsync(Proje model, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Creating new project: {ProjeAdi}", model.ProjeAdi);

                // Set default values for new project
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;
                model.EnumProjeDurum = EnumProjeDurum.Taslak; // Default project status is Draft

                // Validate Musteri exists
                var musteri = await _musteriReadRepository.GetWhere(m => m.Id == model.MusteriId && m.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (musteri == null)
                {
                    _logger.LogWarning("CreateAsync failed: Customer with ID {MusteriId} not found or inactive", model.MusteriId);
                    return (false, 0);
                }

                // Validate Sirket exists
                var sirket = await _sirketReadRepository.GetWhere(s => s.Id == model.SirketId && s.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sirket == null)
                {
                    _logger.LogWarning("CreateAsync failed: Company with ID {SirketId} not found or inactive", model.SirketId);
                    return (false, 0);
                }

                // Validate Santiye exists if provided
                if (model.SantiyeId.HasValue && model.SantiyeId.Value > 0)
                {
                    var santiye = await _santiyeReadRepository.GetWhere(s => s.Id == model.SantiyeId.Value && s.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (santiye == null)
                    {
                        _logger.LogWarning("CreateAsync failed: Construction site with ID {SantiyeId} not found or inactive", model.SantiyeId.Value);
                        return (false, 0);
                    }
                }

                // Check for duplicate project code
                var existingProje = await _projeReadRepository.GetWhere(p => p.ProjeKod == model.ProjeKod && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingProje != null)
                {
                    _logger.LogWarning("CreateAsync failed: Project code {ProjeKod} already exists", model.ProjeKod);
                    return (false, 0);
                }

                (bool result, Proje entity) = await _projeWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _projeWriteRepository.SaveAsync();

                    // After creating the project, create default document folders
                    await CreateDefaultFolderStructureAsync(entity.Id, cancellationToken);

                    _logger.LogInformation("Project created successfully with ID: {Id}", entity.Id);
                    return (true, entity.Id);
                }

                _logger.LogWarning("Failed to create project");
                return (false, 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateAsync for project: {ProjeAdi}", model?.ProjeAdi);
                return (false, 0);
            }
        }

        // Creates the default folder structure for a new project
        private async Task<bool> CreateDefaultFolderStructureAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Creating default folder structure for project ID: {ProjeId}", projeId);

                // Create a folder for each document type in the enum
                var documentTypes = Enum.GetValues(typeof(EnumProjeDokumanTuru))
                    .Cast<EnumProjeDokumanTuru>()
                    .Where(dt => dt != EnumProjeDokumanTuru.Diger) // Skip the "Other" type
                    .ToList();

                foreach (var documentType in documentTypes)
                {
                    // Get the folder name for this document type
                    string folderName = GetFolderNameFromDocumentType(documentType);

                    // Create dokuman entity for the folder
                    var dokuman = new Dokuman
                    {
                        Ad = folderName,
                        Type = "application/folder",
                        Base64String = "", // Folders don't have content
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now
                    };

                    (bool dokumanResult, Dokuman dokumanEntity) = await _dokumanWriteRepository.InsertAsync(dokuman, cancellationToken);
                    if (!dokumanResult)
                    {
                        _logger.LogWarning("Failed to create document for folder: {FolderName}", folderName);
                        continue; // Continue with other folders
                    }

                    await _dokumanWriteRepository.SaveAsync();

                    // Create the folder link in ProjeDokuman
                    var projeDokuman = new ProjeDokuman
                    {
                        ProjeId = projeId,
                        DokumanId = dokumanEntity.Id,
                        EnumProjeDokumanTuru = documentType,
                        KlasorYolu = folderName, // Each folder is at the root level
                        Durum = CommonStatus.Active,
                        EklemeTarih = DateTime.Now
                    };

                    bool folderResult = await _projeDokumanWriteRepository.AddAsync(projeDokuman, cancellationToken);
                    if (!folderResult)
                    {
                        _logger.LogWarning("Failed to create project document for folder: {FolderName}", folderName);
                    }

                    await _projeDokumanWriteRepository.SaveAsync();
                    _logger.LogInformation("Created default folder: {FolderName} for project ID: {ProjeId}", folderName, projeId);
                }

                _logger.LogInformation("Completed creating default folder structure for project ID: {ProjeId}", projeId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating default folder structure for project ID: {ProjeId}", projeId);
                return false;
            }
        }

        // Helper method to get folder name from document type
        private string GetFolderNameFromDocumentType(EnumProjeDokumanTuru documentType)
        {
            return documentType switch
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
                _ => "Diğer"
            };
        }

        public async Task<bool> UpdateAsync(Proje model, CancellationToken cancellationToken)
        {
            try
            {
                var existingProje = await _projeReadRepository.GetWhere(p => p.Id == model.Id && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingProje == null)
                {
                    _logger.LogWarning("UpdateAsync failed: Project with ID {Id} not found or inactive", model.Id);
                    return false;
                }

                // Only allow updates when project is in Taslak or Reddedildi state
                if (existingProje.EnumProjeDurum != EnumProjeDurum.Taslak &&
                    existingProje.EnumProjeDurum != EnumProjeDurum.Reddedildi)
                {
                    _logger.LogWarning("UpdateAsync failed: Project with ID {Id} is not in editable state", model.Id);
                    return false;
                }

                // Validate Musteri exists
                var musteri = await _musteriReadRepository.GetWhere(m => m.Id == model.MusteriId && m.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (musteri == null)
                {
                    _logger.LogWarning("UpdateAsync failed: Customer with ID {MusteriId} not found or inactive", model.MusteriId);
                    return false;
                }

                // Validate Sirket exists
                var sirket = await _sirketReadRepository.GetWhere(s => s.Id == model.SirketId && s.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (sirket == null)
                {
                    _logger.LogWarning("UpdateAsync failed: Company with ID {SirketId} not found or inactive", model.SirketId);
                    return false;
                }

                // Validate Santiye exists if provided
                if (model.SantiyeId.HasValue && model.SantiyeId.Value > 0)
                {
                    var santiye = await _santiyeReadRepository.GetWhere(s => s.Id == model.SantiyeId.Value && s.Durum == CommonStatus.Active)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (santiye == null)
                    {
                        _logger.LogWarning("UpdateAsync failed: Construction site with ID {SantiyeId} not found or inactive", model.SantiyeId.Value);
                        return false;
                    }
                }

                // Check for duplicate project code (excluding current project)
                var duplicateProje = await _projeReadRepository.GetWhere(p => p.ProjeKod == model.ProjeKod &&
                                                                               p.Id != model.Id &&
                                                                               p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (duplicateProje != null)
                {
                    _logger.LogWarning("UpdateAsync failed: Project code {ProjeKod} already exists", model.ProjeKod);
                    return false;
                }

                // Update properties
                existingProje.ProjeKod = model.ProjeKod;
                existingProje.ProjeAdi = model.ProjeAdi;
                existingProje.KisaAd = model.KisaAd;
                existingProje.SonTarih = model.SonTarih;
                existingProje.Notlar = model.Notlar;
                existingProje.MusteriId = model.MusteriId;
                existingProje.SirketId = model.SirketId;
                existingProje.SantiyeId = model.SantiyeId;
                existingProje.GuncellemeTarih = DateTime.Now;

                bool result = await _projeWriteRepository.UpdateAsync(existingProje);

                if (result)
                {
                    await _projeWriteRepository.SaveAsync();
                    _logger.LogInformation("Project updated successfully with ID: {Id}", model.Id);
                }
                else
                {
                    _logger.LogWarning("Failed to update project with ID: {Id}", model.Id);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateAsync for project ID: {Id}", model.Id);
                return false;
            }
        }

        public async Task<bool> SendToApprovalAsync(long projeId, string aciklama, CancellationToken cancellationToken)
        {
            try
            {
                var proje = await _projeReadRepository.GetWhere(p => p.Id == projeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    _logger.LogWarning("SendToApprovalAsync failed: Project with ID {Id} not found or inactive", projeId);
                    return false;
                }

                // Only allow sending to approval when project is in Taslak or Reddedildi state
                if (proje.EnumProjeDurum != EnumProjeDurum.Taslak &&
                    proje.EnumProjeDurum != EnumProjeDurum.Reddedildi)
                {
                    _logger.LogWarning("SendToApprovalAsync failed: Project with ID {Id} is not in an approvable state", projeId);
                    return false;
                }

                // SIMPLIFIED WORKFLOW: Go directly to waiting for technical office manager approval
                proje.EnumProjeDurum = EnumProjeDurum.BirimMuduruOnayBekliyor;
                proje.GuncellemeTarih = DateTime.Now;

                bool result = await _projeWriteRepository.UpdateAsync(proje);

                if (result)
                {
                    await _projeWriteRepository.SaveAsync();
                    _logger.LogInformation("Project sent to approval successfully with ID: {Id}", projeId);
                }
                else
                {
                    _logger.LogWarning("Failed to send project to approval with ID: {Id}", projeId);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendToApprovalAsync for project ID: {Id}", projeId);
                return false;
            }
        }

        public async Task<bool> ApproveProjeAsync(
            long projeId, long onaylayanId, EnumProjeOnayTuru onayTuru,
            string aciklama, bool isApproved, CancellationToken cancellationToken)
        {
            try
            {
                var proje = await _projeReadRepository.GetWhere(p => p.Id == projeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    _logger.LogWarning("ApproveProjeAsync failed: Project with ID {Id} not found or inactive", projeId);
                    return false;
                }

                // Create approval record
                var projeOnay = new ProjeOnay
                {
                    ProjeId = projeId,
                    OnaylayanId = onaylayanId,
                    EnumProjeOnayDurumu = isApproved ? EnumProjeOnayDurumu.Onaylandi : EnumProjeOnayDurumu.Reddedildi,
                    OnayTarihi = DateTime.Now,
                    OnayAciklamasi = aciklama ?? string.Empty,
                    EnumProjeOnayTuru = onayTuru,
                    Durum = CommonStatus.Active,
                    EklemeTarih = DateTime.Now
                };

                (bool onayResult, _) = await _projeOnayWriteRepository.InsertAsync(projeOnay, cancellationToken);

                if (!onayResult)
                {
                    _logger.LogWarning("ApproveProjeAsync failed: Could not create approval record for project ID: {Id}", projeId);
                    return false;
                }

                await _projeOnayWriteRepository.SaveAsync();

                // SIMPLIFIED WORKFLOW: Direct approval without multiple levels
                if (isApproved)
                {
                    // For simplified workflow, any approval goes directly to approved state
                    proje.EnumProjeDurum = EnumProjeDurum.Onaylandi;
                }
                else
                {
                    // If rejected, go back to rejected state
                    proje.EnumProjeDurum = EnumProjeDurum.Reddedildi;
                }

                proje.GuncellemeTarih = DateTime.Now;

                bool projeResult = await _projeWriteRepository.UpdateAsync(proje);

                if (projeResult)
                {
                    await _projeWriteRepository.SaveAsync();
                    _logger.LogInformation("Project approval status updated successfully for ID: {Id}, Approved: {IsApproved}", projeId, isApproved);
                }
                else
                {
                    _logger.LogWarning("Failed to update project approval status for ID: {Id}", projeId);
                }

                return projeResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ApproveProjeAsync for project ID: {Id}", projeId);
                return false;
            }
        }

        public async Task<List<ProjeOnay>> GetProjeOnaysAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var projeOnays = await _projeOnayReadRepository
                    .GetWhere(po => po.ProjeId == projeId && po.Durum == CommonStatus.Active)
                    .Include(po => po.Onaylayan)
                    .OrderByDescending(po => po.OnayTarihi)
                    .ToListAsync(cancellationToken);

                return projeOnays;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetProjeOnaysAsync for project ID: {Id}", projeId);
                return new List<ProjeOnay>();
            }
        }

        public async Task<List<ProjeYetkiliKisi>> GetProjeYetkiliKisisAsync(long projeId, CancellationToken cancellationToken)
        {
            try
            {
                var yetkiliKisis = await _projeYetkiliKisiReadRepository
                    .GetWhere(y => y.ProjeId == projeId && y.Durum == CommonStatus.Active)
                    .Include(y => y.User)
                    .OrderBy(y => y.EnumProjeRolu)
                    .ToListAsync(cancellationToken);

                return yetkiliKisis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetProjeYetkiliKisisAsync for project ID: {Id}", projeId);
                return new List<ProjeYetkiliKisi>();
            }
        }

        public async Task<(bool result, long id)> CreateProjeYetkiliKisiAsync(ProjeYetkiliKisi model, CancellationToken cancellationToken)
        {
            try
            {
                model.Durum = CommonStatus.Active;
                model.EklemeTarih = DateTime.Now;

                // Check if proje exists
                var proje = await _projeReadRepository.GetWhere(p => p.Id == model.ProjeId && p.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (proje == null)
                {
                    _logger.LogWarning("CreateProjeYetkiliKisiAsync failed: Project with ID {ProjeId} not found or inactive", model.ProjeId);
                    return (false, 0);
                }

                // Check if the same user already assigned to the project with the same role
                var existingAssignment = await _projeYetkiliKisiReadRepository
                    .GetWhere(y => y.ProjeId == model.ProjeId && y.UserId == model.UserId &&
                             y.EnumProjeRolu == model.EnumProjeRolu && y.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingAssignment != null)
                {
                    _logger.LogWarning("CreateProjeYetkiliKisiAsync failed: User is already assigned to project with the same role");
                    return (false, 0);
                }

                (bool result, ProjeYetkiliKisi entity) = await _projeYetkiliKisiWriteRepository.InsertAsync(model, cancellationToken);

                if (result)
                {
                    await _projeYetkiliKisiWriteRepository.SaveAsync();
                    _logger.LogInformation("Project authorized person created successfully with ID: {Id}", entity.Id);
                    return (true, entity.Id);
                }

                _logger.LogWarning("Failed to create project authorized person");
                return (false, 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateProjeYetkiliKisiAsync");
                return (false, 0);
            }
        }

        public async Task<bool> UpdateProjeYetkiliKisiAsync(ProjeYetkiliKisi model, CancellationToken cancellationToken)
        {
            try
            {
                var existingYetkiliKisi = await _projeYetkiliKisiReadRepository
                    .GetWhere(y => y.Id == model.Id && y.Durum == CommonStatus.Active)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingYetkiliKisi == null)
                {
                    _logger.LogWarning("UpdateProjeYetkiliKisiAsync failed: Authorized person with ID {Id} not found or inactive", model.Id);
                    return false;
                }

                existingYetkiliKisi.EnumProjeRolu = model.EnumProjeRolu;
                existingYetkiliKisi.OzelNot = model.OzelNot;
                existingYetkiliKisi.GuncellemeTarih = DateTime.Now;

                bool result = await _projeYetkiliKisiWriteRepository.UpdateAsync(existingYetkiliKisi);

                if (result)
                {
                    await _projeYetkiliKisiWriteRepository.SaveAsync();
                    _logger.LogInformation("Project authorized person updated successfully with ID: {Id}", model.Id);
                }
                else
                {
                    _logger.LogWarning("Failed to update project authorized person with ID: {Id}", model.Id);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateProjeYetkiliKisiAsync for ID: {Id}", model.Id);
                return false;
            }
        }

        public async Task<bool> DeleteProjeYetkiliKisiAsync(long id, CancellationToken cancellationToken)
        {
            try
            {
                var yetkiliKisi = await _projeYetkiliKisiReadRepository
                    .GetWhere(y => y.Id == id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (yetkiliKisi == null)
                {
                    _logger.LogWarning("DeleteProjeYetkiliKisiAsync failed: Authorized person with ID {Id} not found", id);
                    return false;
                }

                yetkiliKisi.Durum = CommonStatus.Deactive;
                yetkiliKisi.GuncellemeTarih = DateTime.Now;

                bool result = await _projeYetkiliKisiWriteRepository.UpdateAsync(yetkiliKisi);

                if (result)
                {
                    await _projeYetkiliKisiWriteRepository.SaveAsync();
                    _logger.LogInformation("Project authorized person deleted successfully with ID: {Id}", id);
                }
                else
                {
                    _logger.LogWarning("Failed to delete project authorized person with ID: {Id}", id);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteProjeYetkiliKisiAsync for ID: {Id}", id);
                return false;
            }
        }

        public async Task<List<ProjeApprovalPendingVM>> GetProjeApprovalPendingAsync(
            long userId, EnumProjeOnayTuru onayTuru, CancellationToken cancellationToken)
        {
            try
            {
                // SIMPLIFIED WORKFLOW: Only look for projects waiting for technical office manager approval
                var projeStatus = EnumProjeDurum.BirimMuduruOnayBekliyor;

                var pendingProjects = await _projeReadRepository
                    .GetWhere(p => p.EnumProjeDurum == projeStatus && p.Durum == CommonStatus.Active)
                    .Include(p => p.Musteri)
                    .Include(p => p.Sirket)
                    .OrderByDescending(p => p.EklemeTarih)
                    .Select(p => new ProjeApprovalPendingVM
                    {
                        Id = p.Id,
                        ProjeKod = p.ProjeKod,
                        ProjeAdi = p.ProjeAdi,
                        KisaAd = p.KisaAd,
                        MusteriUnvan = p.Musteri != null ? p.Musteri.Unvan : string.Empty,
                        SirketAd = p.Sirket != null ? p.Sirket.Ad : string.Empty,
                        EklemeTarih = p.EklemeTarih,
                        TalepEden = p.EkleyenId.HasValue ? "Kullanıcı" : "Sistem" // Replace with actual user lookup if needed
                    })
                    .ToListAsync(cancellationToken);

                return pendingProjects;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetProjeApprovalPendingAsync for user ID: {UserId}", userId);
                return new List<ProjeApprovalPendingVM>();
            }
        }
    }
}