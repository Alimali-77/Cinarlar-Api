using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciKategoris;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TedarikciKategoriService : ITedarikciKategoriService
    {
        private readonly ITedarikciKategoriReadRepository _tedarikciKategoriReadRepository;
        private readonly ITedarikciKategoriWriteRepository _tedarikciKategoriWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IKategoriService _kategoriService;
        public TedarikciKategoriService(
            ITedarikciKategoriReadRepository tedarikciKategoriReadRepository,
            ITedarikciKategoriWriteRepository tedarikciKategoriWriteRepository,
            IUnitOfWork unitOfWork,
            IKategoriService kategoriService)
        {
            _tedarikciKategoriReadRepository = tedarikciKategoriReadRepository;
            _tedarikciKategoriWriteRepository = tedarikciKategoriWriteRepository;
            _unitOfWork = unitOfWork;
            _kategoriService = kategoriService;
        }

        public async Task<bool> CreateOrUpdateAsync(long id, List<long> selectedkategoris, List<long> deletedkategoris, CancellationToken cancellationToken)
        {
            var datas = await _tedarikciKategoriReadRepository.Query
                .AsNoTracking()
                .Where(x => x.TedarikciId == id)
                .ToListAsync(cancellationToken);

            // yenileri ekle, eskileri sil

            // Silinecekler
            foreach (var item in deletedkategoris)
            {
                var control = datas.Where(x => x.KategoriId == item).FirstOrDefault();
                if (control != null)
                    _tedarikciKategoriWriteRepository.Remove(control);
            }

            // Eklenecekler

            foreach (var item in selectedkategoris)
            {
                var control = datas.Where(x => x.KategoriId == item).FirstOrDefault();
                if (control == null)
                    await _tedarikciKategoriWriteRepository.InsertAsync(new() { IsUstKategori = false, KategoriId = item, TedarikciId = id });
            }

            int count = await _unitOfWork.SaveChangesAsync(cancellationToken);

            return count == 0 ? false : true;
        }

        public async Task<KategoriDropdownVM> ListCheckedAsync(long ustKategoriId, long tedarikciId, CancellationToken cancellationToken)
        {
            KategoriDropdownVM result = new KategoriDropdownVM();

            var kategoris = await _kategoriService.GetKategorisDropdownAsync(ustKategoriId);

            var selecteds = await _tedarikciKategoriReadRepository.Query.AsNoTracking()
                .Where(x => x.TedarikciId == tedarikciId)
                .ToListAsync();

            var isUstKategori = selecteds.Where(x => x.KategoriId == ustKategoriId).FirstOrDefault();

            foreach (var item in kategoris)
            {
                var control = selecteds.Where(x => x.KategoriId == item.Id).FirstOrDefault();
                if (control != null)
                    item.Checked = true;
                foreach (var item2 in item.Kategoris)
                {
                    var control2 = selecteds.Where(x => x.KategoriId == item2.Id).FirstOrDefault();
                    if (control2 != null)
                        item2.Checked = true;
                }
            }

            result.Kategoris = kategoris;
            result.IsUstKategori = isUstKategori == null ? false : true;
            //result.UstKategoriId = isUstKategori == null ? 0 : isUstKategori.Id;
            return result;
        }
    }
}
