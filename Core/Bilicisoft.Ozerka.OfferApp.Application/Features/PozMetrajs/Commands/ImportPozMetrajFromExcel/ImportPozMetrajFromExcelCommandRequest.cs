// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\ImportPozMetrajFromExcel\ImportPozMetrajFromExcelCommandRequest.cs
using MediatR;
using Microsoft.AspNetCore.Http;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.ImportPozMetrajFromExcel
{
    public class ImportPozMetrajFromExcelCommandRequest : IRequest<ImportPozMetrajFromExcelCommandResponse>
    {
        // NEW: PozMetraj type support
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; } = EnumPozMetrajTuru.YaklasikMaliyet;

        // UPDATED: Made nullable
        public long? YaklasikMaliyetId { get; set; }

        // NEW: AltYukleniciSozlesme support
        public long? AltYukleniciSozlesmeId { get; set; }

        public long IsGrubuId { get; set; }
        public IFormFile ExcelFile { get; set; }
    }
}