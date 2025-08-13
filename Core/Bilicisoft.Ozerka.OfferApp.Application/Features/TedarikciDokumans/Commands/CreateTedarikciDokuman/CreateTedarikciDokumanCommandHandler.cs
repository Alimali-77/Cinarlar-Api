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

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Commands.CreateTedarikciDokuman
{
    public class CreateTedarikciDokumanCommandHandler : IRequestHandler<CreateTedarikciDokumanCommandRequest, SingleResponse<CreateTedarikciDokumanCommandResponse>>
    {
        private readonly IStorageService _storageService;
        private readonly ITedarikciDokumanService _tedarikciDokumanService;
        private readonly IMapper _mapper;
        public (long id, string userName) _adminUser { get; set; }
        public CreateTedarikciDokumanCommandHandler(
            IClientUtility clientUtility,
            IStorageService storageService,
            ITedarikciDokumanService tedarikciDokumanService,
            IMapper mapper)
        {
            _storageService = storageService;
            _mapper = mapper;
            _tedarikciDokumanService = tedarikciDokumanService;
            _adminUser = clientUtility.GetAdminUser();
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

        public async Task<SingleResponse<CreateTedarikciDokumanCommandResponse>> Handle(CreateTedarikciDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            TedarikciDokuman tedarikciDokuman = new();
            (string fileName, string pathOrContainerName, string base64String) uploadedFiles = ("", "", "");
            if (request.Files.Files != null && request.Files.Files.Count != 0)
            {
                List<(string fileName, string pathOrContainerName, string base64String)> result = await _storageService.UploadAsync($"tedarikci/{request.TedarikciId}", request.Files.Files);
                uploadedFiles = result.FirstOrDefault();
                if (uploadedFiles.fileName == null)
                    throw new BaseException(statusCode: StatusCodes.Status500InternalServerError, message: "Dokuman yükleme sırasında bir hata meydana geldi.");

                string mimeType = GetMimeType(uploadedFiles.fileName);
                tedarikciDokuman = new()
                {
                    EkleyenId = _adminUser.id,
                    TedarikciId = request.TedarikciId,
                    Aciklama = request.Aciklama,
                    Ad = request.Ad,
                    Etikets = request.Etikets,
                    Path = uploadedFiles.pathOrContainerName,
                    Dokuman = new()
                    {
                        Base64String = uploadedFiles.base64String,
                        Ad = uploadedFiles.fileName,
                        Type = mimeType
                    }
                };
            }
            else
            {
                tedarikciDokuman = new()
                {
                    EkleyenId = _adminUser.id,
                    TedarikciId = request.TedarikciId,
                    Aciklama = request.Aciklama,
                    Ad = request.Ad,
                    Etikets = request.Etikets
                };
            }

            var data = await _tedarikciDokumanService.CreateAsync(tedarikciDokuman, cancellationToken);
            return new SingleSuccessResponse<CreateTedarikciDokumanCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
