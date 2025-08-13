// src\Presentation\Bilicisoft.Ozerka.OfferApp.WebAPI\Controllers\IsGrubuController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CreateIsGrubu;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.UpdateIsGrubu;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.DeleteIsGrubu;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.MoveIsGrubu;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CreateFromTemplate;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.BulkCreateTree;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CloneTree;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuTree;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetEnhancedTree;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuStatistics;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuFilter;
using AutoMapper;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IsGrubuController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IIsGrubuService _isGrubuService;
        private readonly IMapper _mapper;
        private readonly ILogger<IsGrubuController> _logger;

        public IsGrubuController(IMediator mediator, IIsGrubuService isGrubuService, IMapper mapper, ILogger<IsGrubuController> logger)
        {
            _mediator = mediator;
            _isGrubuService = isGrubuService;
            _mapper = mapper;
            _logger = logger;
        }

        #region CRUD Operations

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Geçersiz ID", isSuccess = false });
                }

                var entity = await _isGrubuService.GetByIdAsync(id, default);
                if (entity == null)
                {
                    return NotFound(new { message = "İş grubu bulunamadı", isSuccess = false });
                }

                var mappedData = _mapper.Map<IsGrubuListVM>(entity);
                return Ok(new { isGrubu = mappedData, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting IsGrubu by ID {Id}", id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIsGrubuCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "İş grubu oluşturulamadı. Tüm referansları kontrol edin.", isSuccess = false });
                }

                return Ok(new
                {
                    isSuccess = true,
                    id = response.Id,
                    message = "İş grubu başarıyla oluşturuldu."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating IsGrubu");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateIsGrubuCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "İş grubu güncellenemedi.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "İş grubu başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating IsGrubu with ID {Id}", request.Id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Geçersiz ID", isSuccess = false });
                }

                var canDelete = await _isGrubuService.CanDeleteAsync(id, default);
                if (!canDelete)
                {
                    return BadRequest(new { message = "Bu iş grubu silinemez. Alt grupları veya atanmış pozları olabilir.", isSuccess = false });
                }

                var request = new DeleteIsGrubuCommandRequest { Id = id };
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "İş grubu silinemedi.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "İş grubu başarıyla silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting IsGrubu with ID {Id}", id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] IsGrubuFilterRequest request)
        {
            try
            {
                if (request?.SearchModel == null)
                {
                    return BadRequest(new { message = "Arama kriteri gereklidir", isSuccess = false });
                }

                if (request.SearchModel.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var queryRequest = new GetIsGrubuFilterQueryRequest
                {
                    Page = request.Page,
                    Size = request.Size,
                    SearchModel = request.SearchModel
                };

                var response = await _mediator.Send(queryRequest);

                return Ok(new IsGrubuFilterResponse
                {
                    TotalCount = response.TotalCount,
                    Datas = response.Datas
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering IsGrubu for project {ProjeId}", request?.SearchModel?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        #endregion

        #region Tree Operations

        [HttpGet("tree/{projeId}")]
        public async Task<IActionResult> GetTree(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var request = new GetIsGrubuTreeQueryRequest { ProjeId = projeId };
                var response = await _mediator.Send(request);
                return Ok(new { tree = response.Tree, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting IsGrubu tree for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("enhanced-tree/{projeId}")]
        public async Task<IActionResult> GetEnhancedTree(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var request = new GetEnhancedTreeQueryRequest { ProjeId = projeId };
                var response = await _mediator.Send(request);
                return Ok(new { tree = response.Tree, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting enhanced IsGrubu tree for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("search-tree")]
        public async Task<IActionResult> SearchTree([FromBody] IsGrubuTreeSearchModel searchModel)
        {
            try
            {
                if (searchModel?.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz arama kriteri", isSuccess = false });
                }

                var result = await _isGrubuService.SearchTreeAsync(searchModel, default);
                return Ok(new { tree = result, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching IsGrubu tree for project {ProjeId}", searchModel?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("dropdown/{projeId}")]
        public async Task<IActionResult> GetDropdown(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var request = new GetIsGrubuDropdownQueryRequest { ProjeId = projeId };
                var response = await _mediator.Send(request);
                return Ok(new { isGrublari = response.IsGrublari, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting IsGrubu dropdown for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("statistics/{projeId}")]
        public async Task<IActionResult> GetStatistics(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var request = new GetIsGrubuStatisticsQueryRequest { ProjeId = projeId };
                var response = await _mediator.Send(request);
                return Ok(new { statistics = response.Statistics, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting IsGrubu statistics for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("move")]
        public async Task<IActionResult> Move([FromBody] MoveIsGrubuCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "İş grubu taşınamadı. Hiyerarşi kurallarını kontrol edin.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "İş grubu başarıyla taşındı." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error moving IsGrubu with ID {Id}", request.Id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        #endregion

        #region Bulk Operations

        [HttpPost("bulk-create-tree")]
        public async Task<IActionResult> BulkCreateTree([FromBody] IsGrubuBulkTreeCreateModel model)
        {
            try
            {
                if (!ModelState.IsValid || model?.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz model", isSuccess = false });
                }

                var request = new BulkCreateTreeCommandRequest { Model = model };
                var response = await _mediator.Send(request);

                return Ok(new
                {
                    isSuccess = response.Result.IsSuccess,
                    message = response.Result.Message,
                    processedCount = response.Result.ProcessedCount,
                    successCount = response.Result.SuccessCount,
                    errorCount = response.Result.ErrorCount,
                    errors = response.Result.Errors,
                    warnings = response.Result.Warnings,
                    tempIdToRealIdMap = response.Result.TempIdToRealIdMap
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk creating IsGrubu tree for project {ProjeId}", model?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("bulk-move")]
        public async Task<IActionResult> BulkMove([FromBody] IsGrubuBulkMoveModel model)
        {
            try
            {
                if (!ModelState.IsValid || model?.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz model", isSuccess = false });
                }

                var result = await _isGrubuService.BulkMoveAsync(model, default);

                return Ok(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.Message,
                    processedCount = result.ProcessedCount,
                    successCount = result.SuccessCount,
                    errorCount = result.ErrorCount,
                    errors = result.Errors
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk moving IsGrubu for project {ProjeId}", model?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("bulk-delete")]
        public async Task<IActionResult> BulkDelete([FromBody] IsGrubuBulkDeleteModel model)
        {
            try
            {
                if (!ModelState.IsValid || model?.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz model", isSuccess = false });
                }

                var result = await _isGrubuService.BulkDeleteAsync(model, default);

                return Ok(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.Message,
                    processedCount = result.ProcessedCount,
                    successCount = result.SuccessCount,
                    errorCount = result.ErrorCount,
                    errors = result.Errors
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk deleting IsGrubu for project {ProjeId}", model?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("clone-tree")]
        public async Task<IActionResult> CloneTree([FromBody] IsGrubuTreeCloneModel model)
        {
            try
            {
                if (!ModelState.IsValid || model?.SourceProjeId <= 0 || model?.TargetProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz model", isSuccess = false });
                }

                var request = new CloneTreeCommandRequest { Model = model };
                var response = await _mediator.Send(request);

                return Ok(new
                {
                    isSuccess = response.Result.IsSuccess,
                    message = response.Result.Message,
                    processedCount = response.Result.ProcessedCount,
                    successCount = response.Result.SuccessCount,
                    errorCount = response.Result.ErrorCount,
                    errors = response.Result.Errors,
                    warnings = response.Result.Warnings
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cloning IsGrubu tree from {SourceProjeId} to {TargetProjeId}",
                    model?.SourceProjeId, model?.TargetProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        #endregion

        #region Validation

        [HttpPost("validate-tree")]
        public async Task<IActionResult> ValidateTree([FromBody] IsGrubuBulkTreeCreateModel model)
        {
            try
            {
                if (model?.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz model", isSuccess = false });
                }

                var result = await _isGrubuService.ValidateTreeStructureAsync(model, default);

                return Ok(new
                {
                    isValid = result.IsValid,
                    errors = result.Errors,
                    warnings = result.Warnings,
                    isSuccess = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating IsGrubu tree structure for project {ProjeId}", model?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("validate-hierarchy/{projeId}")]
        public async Task<IActionResult> ValidateHierarchy(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var isValid = await _isGrubuService.ValidateHierarchyAsync(projeId, default);
                return Ok(new { isValid, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating hierarchy for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("update-hierarchy/{projeId}")]
        public async Task<IActionResult> UpdateHierarchy(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var isSuccess = await _isGrubuService.UpdateHierarchyAsync(projeId, default);

                if (!isSuccess)
                {
                    return BadRequest(new { message = "Hiyerarşi güncellenemedi.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Hiyerarşi başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating hierarchy for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        #endregion

        #region Template Operations

        [HttpGet("templates")]
        public async Task<IActionResult> GetAvailableTemplates()
        {
            try
            {
                var templates = await _isGrubuService.GetAvailableTemplatesAsync(default);
                return Ok(new { templates, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available templates");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("create-from-template")]
        public async Task<IActionResult> CreateFromTemplate([FromBody] CreateFromTemplateCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "Şablon yüklenemedi.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "İş grubu şablonu başarıyla yüklendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating IsGrubu from template for project {ProjeId}", request.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("save-as-template")]
        public async Task<IActionResult> SaveAsTemplate([FromBody] SaveAsTemplateRequest request)
        {
            try
            {
                if (request?.ProjeId <= 0 || string.IsNullOrWhiteSpace(request.TemplateName))
                {
                    return BadRequest(new { message = "Geçersiz template bilgileri", isSuccess = false });
                }

                var success = await _isGrubuService.SaveAsTemplateAsync(
                    request.ProjeId,
                    request.TemplateName,
                    request.Description ?? "",
                    request.Category ?? "",
                    default);

                if (!success)
                {
                    return BadRequest(new { message = "Template kaydedilemedi.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Template başarıyla kaydedildi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving template for project {ProjeId}", request?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        #endregion

        #region Import/Export

        [HttpGet("export/{projeId}")]
        public async Task<IActionResult> ExportTree(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz proje ID", isSuccess = false });
                }

                var exportData = await _isGrubuService.ExportTreeAsync(projeId, default);

                if (exportData == null)
                {
                    return NotFound(new { message = "Export verisi bulunamadı.", isSuccess = false });
                }

                return Ok(new { exportData, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting IsGrubu tree for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportTree([FromBody] IsGrubuTreeImportModel model)
        {
            try
            {
                if (model?.TargetProjeId <= 0 || !model.TreeStructure?.Any() == true)
                {
                    return BadRequest(new { message = "Geçersiz import verisi", isSuccess = false });
                }

                var result = await _isGrubuService.ImportTreeAsync(model, default);

                return Ok(new
                {
                    isSuccess = result.IsSuccess,
                    message = result.Message,
                    processedCount = result.ProcessedCount,
                    successCount = result.SuccessCount,
                    errorCount = result.ErrorCount,
                    errors = result.Errors,
                    warnings = result.Warnings
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing IsGrubu tree for project {ProjeId}", model?.TargetProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        #endregion

        #region Utility Operations

        [HttpGet("can-delete/{id}")]
        public async Task<IActionResult> CanDelete(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Geçersiz ID", isSuccess = false });
                }

                var canDelete = await _isGrubuService.CanDeleteAsync(id, default);
                return Ok(new { canDelete, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if IsGrubu can be deleted with ID {Id}", id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("poz-count/{id}")]
        public async Task<IActionResult> GetPozCount(long id, [FromQuery] bool includeChildren = false)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { message = "Geçersiz ID", isSuccess = false });
                }

                var pozCount = await _isGrubuService.GetPozCountAsync(id, includeChildren, default);
                return Ok(new { pozCount, includeChildren, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting poz count for IsGrubu ID {Id}", id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("children/{parentId}")]
        public async Task<IActionResult> GetChildren(long parentId)
        {
            try
            {
                if (parentId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz parent ID", isSuccess = false });
                }

                var children = await _isGrubuService.GetChildrenAsync(parentId, default);
                var mappedChildren = _mapper.Map<List<IsGrubuListVM>>(children);

                return Ok(new { children = mappedChildren, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting children for IsGrubu ID {ParentId}", parentId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("search")]
        public async Task<IActionResult> Search([FromBody] IsGrubuSearchModel searchModel)
        {
            try
            {
                if (searchModel?.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçersiz arama kriteri", isSuccess = false });
                }

                var results = await _isGrubuService.SearchAsync(searchModel, default);
                var mappedResults = _mapper.Map<List<IsGrubuListVM>>(results);

                return Ok(new { results = mappedResults, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching IsGrubu for project {ProjeId}", searchModel?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        #endregion
    }

    // Helper models for the controller
    public class SaveAsTemplateRequest
    {
        public long ProjeId { get; set; }
        public string TemplateName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
    }
}