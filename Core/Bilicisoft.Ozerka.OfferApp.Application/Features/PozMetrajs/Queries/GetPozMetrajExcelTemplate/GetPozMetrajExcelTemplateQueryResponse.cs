// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Queries\GetPozMetrajExcelTemplate\GetPozMetrajExcelTemplateQueryResponse.cs
namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajExcelTemplate
{
    public class GetPozMetrajExcelTemplateQueryResponse
    {
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}