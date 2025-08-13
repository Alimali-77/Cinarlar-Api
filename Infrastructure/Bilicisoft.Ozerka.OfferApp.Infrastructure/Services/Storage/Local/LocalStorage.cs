using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Storage.Local;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Storage.Local
{
    public class LocalStorage : Storage, ILocalStorage
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        public LocalStorage(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task DeleteAsync(string path, string fileName)
        {
            File.Delete($"{path}\\{fileName}");
        }

        public List<string> GetFiles(string path)
        {
            DirectoryInfo directory = new(path);
            return directory.GetFiles().Select(x => x.Name).ToList();
        }

        public bool HasFile(string path, string fileName)
        {
            return File.Exists($"{path}\\{fileName}");
        }

        public async Task<List<(string fileName, string pathOrContainerName, string base64String)>> UploadAsync(string path, IFormFileCollection files)
        {
            string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, path);
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            List<(string fileName, string path, string base64String)> datas = new();
            //List<bool> results = new();
            foreach (IFormFile file in files)
            {
                // string fileNewName = file.FileName; // await FileRenameAsync(uploadPath, file.FileName);
                string fileNewName = await FileRenameAsync(path, file.FileName, HasFile);
                await CopyFileAsync($"{uploadPath}\\{fileNewName}", file);

                Byte[] bytes = File.ReadAllBytes($"{uploadPath}\\{fileNewName}");
                String stringfile = Convert.ToBase64String(bytes);

                datas.Add((fileNewName, $"{path}\\{fileNewName}", stringfile));
                //results.Add(result);
            }

            //if (results.TrueForAll(r => r.Equals(true)))
            //    return datas;

            return datas;
        }

        private async Task<bool> CopyFileAsync(string path, IFormFile file)
        {
            try
            {
                await using FileStream fileStream =
                    new(path, FileMode.Create, FileAccess.Write, FileShare.None, 1024 * 1024, useAsync: false);

                await file.CopyToAsync(fileStream);
                await fileStream.FlushAsync();
                return true;
            }
            catch (Exception ex)
            {
                //todo log!
                throw ex;
            }
        }
    }
}
