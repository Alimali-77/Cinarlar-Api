using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Storage;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using System.Web;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Commands.UploadTalepDokuman
{
    public class UploadTalepDokumanCommandHandler : IRequestHandler<UploadTalepDokumanCommandRequest, SingleResponse<UploadTalepDokumanCommandResponse>>
    {
        private readonly ITalepDokumanService _talepDokumanService;
        private readonly IStorageService _storageService;
        private readonly IMapper _mapper;
        public UploadTalepDokumanCommandHandler(
            ITalepDokumanService talepDokumanService,
            IStorageService storageService,
            IMapper mapper)
        {
            _mapper = mapper;
            _storageService = storageService;
            _talepDokumanService = talepDokumanService;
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

        public async Task<SingleResponse<UploadTalepDokumanCommandResponse>> Handle(UploadTalepDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            (string fileName, string pathOrContainerName, string base64String) uploadedFiles = ("", "", "");
            if (request.Files.Files != null && request.Files.Files.Count != 0)
            {
                List<(string fileName, string pathOrContainerName, string base64String)> result = await _storageService.UploadAsync($"talep/{request.TalepNo}", request.Files.Files);
                uploadedFiles = result.FirstOrDefault();
                if (uploadedFiles.fileName == null)
                    throw new BaseException(statusCode: StatusCodes.Status500InternalServerError, message: "Dokuman yükleme sırasında bir hata meydana geldi.");
            }
            string mimeType = GetMimeType(uploadedFiles.fileName);
            TalepDokuman model = new()
            {
                Ad = request.Ad,
                TalepId = (long)request.TalepId,
                Path = uploadedFiles.pathOrContainerName,
                IsFirmaGorsun = request.IsFirmaGorsun,
                Dokuman = new()
                {
                    Base64String = uploadedFiles.base64String,
                    Ad = uploadedFiles.fileName,
                    Type = mimeType
                }
            };
            var data = await _talepDokumanService.CreateAsync(model, cancellationToken);
            return new SingleSuccessResponse<UploadTalepDokumanCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
