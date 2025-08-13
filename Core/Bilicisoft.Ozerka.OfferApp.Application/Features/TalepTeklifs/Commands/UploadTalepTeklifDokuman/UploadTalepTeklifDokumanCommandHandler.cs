using AutoMapper;
using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Storage;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Commands.UploadTalepTeklifDokuman
{
    public class UploadTalepTeklifDokumanCommandHandler : IRequestHandler<UploadTalepTeklifDokumanCommandRequest, SingleResponse<UploadTalepTeklifDokumanCommandResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;
        public (long id, string userName) _adminUser { get; set; }
        public UploadTalepTeklifDokumanCommandHandler(
            IClientUtility clientUtility,
            IStorageService storageService,
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _adminUser = clientUtility.GetAdminUser();
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
            _storageService = storageService;
        }

        private string GetMimeType(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        public async Task<SingleResponse<UploadTalepTeklifDokumanCommandResponse>> Handle(UploadTalepTeklifDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            (string fileName, string pathOrContainerName, string base64String) uploadedFiles = ("", "", "");
            if (request.Files.Files != null && request.Files.Files.Count != 0)
            {
                List<(string fileName, string pathOrContainerName, string base64String)> result = await _storageService.UploadAsync($"teklif/{request.TalepTeklifNo}", request.Files.Files);
                uploadedFiles = result.FirstOrDefault();
                if (uploadedFiles.fileName == null)
                    throw new BaseException(statusCode: StatusCodes.Status500InternalServerError, message: "Dokuman yükleme sırasında bir hata meydana geldi.");
            }
            string mimeType = GetMimeType(uploadedFiles.fileName);
            TalepTeklifDokuman talepTeklifDokuman = new()
            {
                EkleyenId = _adminUser.id,
                SiparisId = request.SiparisId,
                IsFatura = request.IsFatura,
                IsIrsaliye = request.IsIrsaliye,
                Ad = request.Ad,
                TalepTeklifId = (long)request.TalepTeklifId,
                Path = uploadedFiles.pathOrContainerName,
                Dokuman = new()
                {
                    Base64String = uploadedFiles.base64String,
                    Ad = uploadedFiles.fileName,
                    Type = mimeType
                }
            };
            bool resultTalepTeklif = await _talepTeklifService.UploadTalepTeklifDokumanByTalepTeklifAsync(request.TalepTeklifId, talepTeklifDokuman);
            return new SingleSuccessResponse<UploadTalepTeklifDokumanCommandResponse>().Success(new() { Result = resultTalepTeklif });
        }
    }
}
