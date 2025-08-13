// src\Core\Bilicisoft.Ozerka.OfferApp.Application\DTOs\isgrubus\IsGrubuDTO.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari
{
    // Tree Node for Bulk Creation
    public class IsGrubuTreeCreateNode
    {
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int Sira { get; set; } = 0;
        public List<IsGrubuTreeCreateNode> Children { get; set; } = new List<IsGrubuTreeCreateNode>();

        // Temporary ID for frontend tracking
        public string TempId { get; set; } = Guid.NewGuid().ToString();
    }

    // Bulk Tree Creation Model
    public class IsGrubuBulkTreeCreateModel
    {
        public long ProjeId { get; set; }
        public List<IsGrubuTreeCreateNode> TreeNodes { get; set; } = new List<IsGrubuTreeCreateNode>();
        public bool ReplaceExisting { get; set; } = false;
        public bool ValidateKodUniqueness { get; set; } = true;
    }

    // Tree Clone Model
    public class IsGrubuTreeCloneModel
    {
        public long SourceProjeId { get; set; }
        public long TargetProjeId { get; set; }
        public bool IncludePozReferences { get; set; } = false;
        public bool ReplaceExisting { get; set; } = false;
        public List<long> SelectedIsGrubuIds { get; set; } = new List<long>(); // Empty = clone all
    }

    // Enhanced Tree View Model
    public class IsGrubuEnhancedTreeVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public long? ParentId { get; set; }
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int Seviye { get; set; }
        public int Sira { get; set; }
        public string FullPath { get; set; } = "";
        public bool HasChildren { get; set; }
        public int PozSayisi { get; set; }
        public int DirectPozSayisi { get; set; }
        public int TotalChildrenCount { get; set; }
        public DateTime EklemeTarih { get; set; }
        public bool IsExpanded { get; set; } = false;
        public bool IsSelected { get; set; } = false;
        public bool CanEdit { get; set; } = true;
        public bool CanDelete { get; set; } = true;
        public bool CanAddChild { get; set; } = true;
        public List<IsGrubuEnhancedTreeVM> Children { get; set; } = new List<IsGrubuEnhancedTreeVM>();
    }

    // Tree Operation Models
    public class IsGrubuTreeMoveModel
    {
        public long Id { get; set; }
        public long? NewParentId { get; set; }
        public int NewSira { get; set; }
        public long ProjeId { get; set; }
    }

    public class IsGrubuBulkMoveModel
    {
        public List<IsGrubuTreeMoveModel> MoveOperations { get; set; } = new List<IsGrubuTreeMoveModel>();
        public long ProjeId { get; set; }
    }

    public class IsGrubuBulkDeleteModel
    {
        public List<long> IsGrubuIds { get; set; } = new List<long>();
        public long ProjeId { get; set; }
        public bool DeleteRecursive { get; set; } = false;
    }

    // Enhanced Template Models
    public class IsGrubuEnhancedTemplateModel
    {
        public string TemplateName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public List<IsGrubuTreeCreateNode> TreeStructure { get; set; } = new List<IsGrubuTreeCreateNode>();
        public DateTime CreatedDate { get; set; }
        public int EstimatedItemCount { get; set; }
    }

    // Tree Search and Filter Models
    public class IsGrubuTreeSearchModel
    {
        public long ProjeId { get; set; }
        public string Query { get; set; } = "";
        public int? Seviye { get; set; }
        public long? ParentId { get; set; }
        public bool? HasChildren { get; set; }
        public bool? HasPoz { get; set; }
        public List<string> KodFilters { get; set; } = new List<string>();
        public bool SearchInChildren { get; set; } = true;
        public bool ExpandMatches { get; set; } = true;
    }

    // Tree Validation Models
    public class IsGrubuTreeValidationResult
    {
        public bool IsValid { get; set; }
        public List<IsGrubuTreeValidationError> Errors { get; set; } = new List<IsGrubuTreeValidationError>();
        public List<IsGrubuTreeValidationWarning> Warnings { get; set; } = new List<IsGrubuTreeValidationWarning>();
    }

    public class IsGrubuTreeValidationError
    {
        public string ErrorCode { get; set; } = "";
        public string Message { get; set; } = "";
        public string FieldName { get; set; } = "";
        public string TempId { get; set; } = "";
        public long? IsGrubuId { get; set; }
    }

    public class IsGrubuTreeValidationWarning
    {
        public string WarningCode { get; set; } = "";
        public string Message { get; set; } = "";
        public string TempId { get; set; } = "";
        public long? IsGrubuId { get; set; }
    }

    // Tree Export/Import Models
    public class IsGrubuTreeExportModel
    {
        public long ProjeId { get; set; }
        public string ProjeAdi { get; set; } = "";
        public DateTime ExportDate { get; set; }
        public List<IsGrubuTreeCreateNode> TreeStructure { get; set; } = new List<IsGrubuTreeCreateNode>();
        public IsGrubuStatisticsVM Statistics { get; set; }
    }

    public class IsGrubuTreeImportModel
    {
        public long TargetProjeId { get; set; }
        public List<IsGrubuTreeCreateNode> TreeStructure { get; set; } = new List<IsGrubuTreeCreateNode>();
        public bool ReplaceExisting { get; set; } = false;
        public bool ValidateBeforeImport { get; set; } = true;
    }

    // Keeping existing DTOs for backward compatibility
    public class IsGrubuCreateModel
    {
        public long ProjeId { get; set; }
        public long? ParentId { get; set; }
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int Sira { get; set; } = 0;
    }

    public class IsGrubuUpdateModel : IsGrubuCreateModel
    {
        public long Id { get; set; }
    }

    public class IsGrubuListVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public string ProjeAdi { get; set; } = "";
        public long? ParentId { get; set; }
        public string ParentAd { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int Seviye { get; set; }
        public int Sira { get; set; }
        public string FullPath { get; set; } = "";
        public bool HasChildren { get; set; }
        public int PozSayisi { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class IsGrubuTreeVM
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public long? ParentId { get; set; }
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string Aciklama { get; set; } = "";
        public int Seviye { get; set; }
        public int Sira { get; set; }
        public string FullPath { get; set; } = "";
        public bool HasChildren { get; set; }
        public int PozSayisi { get; set; }
        public List<IsGrubuTreeVM> Children { get; set; } = new List<IsGrubuTreeVM>();
    }

    public class IsGrubuDropdownVM
    {
        public long Id { get; set; }
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public string FullPath { get; set; } = "";
        public int Seviye { get; set; }
        public bool HasChildren { get; set; }
    }

    public class IsGrubuStatisticsVM
    {
        public int ToplamIsGrubuSayisi { get; set; }
        public int RootSeviyesiSayisi { get; set; }
        public int MaxSeviye { get; set; }
        public int ToplamPozSayisi { get; set; }
        public int PozAtanmamisIsGrubuSayisi { get; set; }
        public List<IsGrubuLevelStatVM> SeviyelereGoreStats { get; set; } = new List<IsGrubuLevelStatVM>();
    }

    public class IsGrubuLevelStatVM
    {
        public int Seviye { get; set; }
        public int IsGrubuSayisi { get; set; }
        public int PozSayisi { get; set; }
    }

    public class IsGrubuSearchModel
    {
        public long ProjeId { get; set; }
        public string Query { get; set; } = "";
        public int? Seviye { get; set; }
        public long? ParentId { get; set; }
        public bool? HasChildren { get; set; }
        public bool? HasPoz { get; set; }
    }

    public class IsGrubuFilterRequest
    {
        public int Page { get; set; }
        public int Size { get; set; }
        public IsGrubuSearchModel SearchModel { get; set; }
    }

    public class IsGrubuFilterResponse
    {
        public int TotalCount { get; set; }
        public List<IsGrubuListVM> Datas { get; set; } = new List<IsGrubuListVM>();
    }

    // Response Models
    public class IsGrubuBulkOperationResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = "";
        public int ProcessedCount { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();
        public Dictionary<string, long> TempIdToRealIdMap { get; set; } = new Dictionary<string, long>();
    }
}