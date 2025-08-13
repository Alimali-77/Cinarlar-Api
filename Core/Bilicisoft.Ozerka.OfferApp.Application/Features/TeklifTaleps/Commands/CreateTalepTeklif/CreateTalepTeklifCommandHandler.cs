using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Storage;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Globalization;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Commands.CreateTalepTeklif
{
    public class CreateTalepTeklifCommandHandler : IRequestHandler<CreateTalepTeklifCommandRequest, SingleResponse<CreateTalepTeklifCommandResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        private readonly IStorageService _storageService;
        public CreateTalepTeklifCommandHandler(
            IStorageService storageService,
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _storageService = storageService;
            _talepTeklifService = talepTeklifService;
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

        public async Task<SingleResponse<CreateTalepTeklifCommandResponse>> Handle(CreateTalepTeklifCommandRequest request, CancellationToken cancellationToken)
        {
            // Upload !
            string _no = $"{request.TalepId}-{Guid.NewGuid().ToString().Substring(0, 6)}-{request.TedarikciId}";

            (string fileName, string pathOrContainerName, string base64String) uploadedFiles = ("", "", "");
            if (request.Files.Files != null && request.Files.Files.Count != 0)
            {
                List<(string fileName, string pathOrContainerName, string base64String)> result = await _storageService.UploadAsync($"teklif/{_no}", request.Files.Files);
                uploadedFiles = result.FirstOrDefault();
                if (uploadedFiles.fileName == null)
                    throw new BaseException(statusCode: StatusCodes.Status500InternalServerError, message: "Dokuman yükleme sırasında bir hata meydana geldi.");
            }
            string mimeType = GetMimeType(uploadedFiles.fileName);

            TalepTeklifDokuman talepTeklifDokumanModel = new()
            {
                Ad = request.Ad,
                TalepTeklifId = 0,
                Path = uploadedFiles.pathOrContainerName,
                Dokuman = new()
                {
                    Base64String = uploadedFiles.base64String,
                    Ad = uploadedFiles.fileName,
                    Type = mimeType
                }
            };
            
            TalepTeklifCreateModel mapModel = _mapper.Map<TalepTeklifCreateModel>(request);
            var data = await _talepTeklifService.CreateTalepTeklifByTedarikciAsync(_no, mapModel, talepTeklifDokumanModel, cancellationToken);
            return new SingleSuccessResponse<CreateTalepTeklifCommandResponse>().Success(new() { Result = data.result, TeklifTalepNo = data.talepTeklifNo });
        }
    }
}
