using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SantiyeIdares;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SantiyeSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class SantiyeService : ISantiyeService
    {
        private readonly UserManager<User> _userManager;
        private readonly ISantiyeWriteRepository _santiyeWriteRepository;
        private readonly ISantiyeReadRepository _santiyeReadRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISantiyeSirketWriteRepository _santiyeSirketWriteRepository;
        private readonly ISantiyeIdareWriteRepository _santiyeIdareWriteRepository;
        public (long id, string userName) _adminUser { get; set; }
        public SantiyeService(
            UserManager<User> userManager,
            IClientUtility clientUtility,
            ISantiyeIdareWriteRepository santiyeIdareWriteRepository,
            ISantiyeSirketWriteRepository santiyeSirketWriteRepository,
            ISantiyeWriteRepository santiyeWriteRepository, ISantiyeReadRepository santiyeReadRepository, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _santiyeIdareWriteRepository = santiyeIdareWriteRepository;
            _santiyeSirketWriteRepository = santiyeSirketWriteRepository;
            _santiyeReadRepository = santiyeReadRepository;
            _santiyeWriteRepository = santiyeWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
        }

        public async Task<List<SantiyeListDropdownVM>> GetSantiyesBySefAsync(bool all, CancellationToken cancellationToken)
        {
            var _filterQuery = _santiyeReadRepository.Query.AsNoTracking();
            _filterQuery = _filterQuery.Include(i => i.UserSantiyes);

            if (!all)
            {
                var _santiyeSefs = await _userManager.GetUsersInRoleAsync("SantiyeSef");
                all = _santiyeSefs.Any(x => x.Id == _adminUser.id);

                if (!all)
                   _filterQuery = _filterQuery.Where(x => x.UserSantiyes.Any(a => a.UserId == _adminUser.id));
            //   _filterQuery = _filterQuery.Where(x => x.UserId == _adminUser.id);
                else
                {
                    _filterQuery = _filterQuery.Where(x => x.UserId == _adminUser.id);
                }
            }

            var datas = await _filterQuery.Select(s => new SantiyeListDropdownVM
            {
                Id = s.Id,
                Ad = s.Ad
            }).ToListAsync(cancellationToken);
            return datas;
        }

        public async Task<(int totalCount, List<Santiye> datas)> GetFilterAsync(int page, int size, string? query, CancellationToken cancellationToken)
        {
            IQueryable<Santiye> filterQuery = _santiyeReadRepository.Query.AsNoTracking();
            var _adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
            var _isAdmin = _adminUsers.Any(x => x.Id == _adminUser.id);
            if (!_isAdmin)
                filterQuery = filterQuery.Where(x => x.UserId == _adminUser.id);
            int totalCount = await filterQuery.CountAsync();
            var datas = await filterQuery
                .Skip(page * size)
                .Take(size)
                .Include(i => i.User)
                .OrderByDescending(o => o.EklemeTarih)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<SantiyeSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            //var ss = await _santiyeReadRepository.Query.AsNoTracking()
            //    .Where(x => x.Id == id)
            //    .Include(i => i.SantiyeSirkets)
            //    .ThenInclude(i => i.Sirket)
            //    .Include(i => i.SantiyeIdares)
            //    .ThenInclude(i => i.Idare)
            //    .Include(i => i.UserSantiyes)
            //    .ThenInclude(i=>i.User)
            //    .FirstOrDefaultAsync();

            SantiyeSingleVM? santiye = await _santiyeReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == id)
                .Include(i => i.SantiyeSirkets)
                .ThenInclude(i => i.Sirket)
                .Include(i => i.SantiyeIdares)
                .ThenInclude(i => i.Idare)
                .Include(i => i.UserSantiyes)
                .ThenInclude(ti => ti.User)
                .Select(s => new SantiyeSingleVM
                {
                    Ad = s.Ad,
                    Ada = s.Ada,
                    Adres = s.Adres,
                    Email = s.Email,
                    EnumSantiyeCesit = s.EnumSantiyeCesit,
                    Id = s.Id,
                    Pafta = s.Pafta,
                    Parsel = s.Parsel,
                    RuhsatNo = s.RuhsatNo,
                    RuhsatTarih = s.RuhsatTarih,
                    Telefon = s.Telefon,
                    UserId = s.UserId,
                    SantiyeIdares = s.SantiyeIdares.Select(ss => new SantiyeListDropdownVM
                    {
                        Id = ss.Id,
                        Ad = ss.Idare.Ad
                    }).ToList(),
                    SantiyeSirkets = s.SantiyeSirkets.Select(ss => new SantiyeListDropdownVM
                    {
                        Id = ss.Id,
                        Ad = ss.Sirket.Ad
                    }).ToList(),
                    SantiyeUsers = s.UserSantiyes.Select(us => new SantiyeUserDropdownVM
                    {
                        Id = us.User.Id, // ToDo
                        AdSoyad = us.User.AdSoyad
                    }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            return santiye;
        }

        public async Task<(bool result, long id)> CreateAsync(Santiye model, List<long> sirkets, List<long> idares, List<long> users, CancellationToken cancellationToken)
        {
            // şantiye - sirketleri ve idareleri ekle !
            model.SantiyeSirkets = new List<SantiyeSirket>();
            model.SantiyeIdares = new List<SantiyeIdare>();
            model.UserSantiyes = new List<UserSantiye>();
            foreach (var sirket in sirkets)
                model.SantiyeSirkets.Add(new() { SirketId = sirket });
            foreach (var idare in idares)
                model.SantiyeIdares.Add(new() { IdareId = idare });
            foreach (var user in users)
                model.UserSantiyes.Add(new() { UserId = user });

            (bool result, Santiye entity) result = new();
            try
            {
                result = await _santiyeWriteRepository.InsertAsync(model, cancellationToken);
                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new Santiye() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        public async Task<bool> UpdateAsync(Santiye model, List<long> sirkets, List<long> idares, List<long> users, CancellationToken cancellationToken)
        {
            var santiye = await _santiyeReadRepository.Query.AsTracking()
                .Where(x => x.Id == model.Id)
                .Include(i => i.SantiyeIdares)
                .Include(i => i.SantiyeSirkets)
                .Include(i => i.UserSantiyes)
                .FirstOrDefaultAsync();

            // ToDo - Burada HATA var ! ? Hala var mı ? ( 09-11-2023 )
            var sirketControl = await AddOrUpdateControlAsync(santiye.SantiyeSirkets.Select(s => s.Id).ToList(), sirkets);
            var idareControl = await AddOrUpdateControlAsync(santiye.SantiyeIdares.Select(s => s.Id).ToList(), idares);
            var userControl = await AddOrUpdateControlAsync(santiye.UserSantiyes.Select(s => (long)s.UserId).ToList(), users); // Bu doğru çalışıyor, ID yerine UserID ile yapmak gerekiyor. Diğer ikisi düzeltilecek.

            foreach (var item in sirketControl.deleteds)
            {
                var control = santiye.SantiyeSirkets.Where(x => x.Id == item).FirstOrDefault();
                if (control != null)
                    _santiyeSirketWriteRepository.Remove(control);
                // santiye.SantiyeSirkets.Remove(control);
            }

            foreach (var item in idareControl.deleteds)
            {
                var control = santiye.SantiyeIdares.Where(x => x.Id == item).FirstOrDefault();
                if (control != null)
                    _santiyeIdareWriteRepository.Remove(control);
                // santiye.SantiyeIdares.Remove(control);
            }

            foreach (var item in userControl.deleteds)
            {
                var control = santiye.UserSantiyes.Where(x => x.UserId == item).FirstOrDefault();
                if (control != null)
                    santiye.UserSantiyes.Remove(control);
                // _santiyeIdareWriteRepository.Remove(control);
                // santiye.SantiyeIdares.Remove(control);
            }

            foreach (var idare in idareControl.adds)
                santiye.SantiyeIdares.Add(new() { Id = 0, IdareId = idare, SantiyeId = santiye.Id });

            foreach (var sirket in sirketControl.adds)
                santiye.SantiyeSirkets.Add(new() { Id = 0, SirketId = sirket, SantiyeId = santiye.Id });

            foreach (var user in userControl.adds)
                santiye.UserSantiyes.Add(new() { Id = 0, UserId = user, SantiyeId = santiye.Id });

            santiye.Ad = model.Ad;
            santiye.EnumSantiyeCesit = model.EnumSantiyeCesit;
            santiye.UserId = model.UserId;
            santiye.RuhsatTarih = model.RuhsatTarih;
            santiye.RuhsatNo = model.RuhsatNo;
            santiye.Telefon = model.Telefon;
            santiye.Email = model.Email;
            santiye.Pafta = model.Pafta;
            santiye.Ada = model.Ada;
            santiye.Parsel = model.Parsel;
            santiye.Adres = model.Adres;

            int count = 0;
            try
            {
                bool result = await _santiyeWriteRepository.UpdateAsync(santiye);
                count = await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {
                count = 0;
                throw;
            }
            return count == 0 ? false : true;
        }

        private async Task<(List<long> deleteds, List<long> adds)> AddOrUpdateControlAsync(List<long> currents, List<long> news)
        {
            // mevcut - yenileri bulma
            List<long> deleteds = new List<long>();
            List<long> adds = new List<long>();
            foreach (var item in currents)
            {
                var control = news.Where(x => x == item).FirstOrDefault();
                if (control == 0)
                    deleteds.Add(item);
            }
            foreach (var item in news)
            {
                var control = currents.Where(x => x == item).FirstOrDefault();
                if (control == 0)
                    adds.Add(item);
            }

            return await Task.FromResult((deleteds, adds));
        }

        public async Task<List<long>> GetSantiyeSirketsBySantiyeIdAsync(long santiyesId)
        {
            var datas = await _santiyeReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == santiyesId)
                .Include(i => i.SantiyeSirkets)
                .Select(s => s.SantiyeSirkets.Select(ss => ss.SirketId).ToList())
                .FirstOrDefaultAsync();
            if (datas == null)
                return new List<long>();
            return datas;
        }

        // New method to get Şantiyes by Şirket ID
        public async Task<List<SantiyeListDropdownVM>> GetSantiyesBySirketIdAsync(long sirketId, CancellationToken cancellationToken)
        {
            // Get all santiyes that are associated with the given sirket through SantiyeSirket table
            var santiyeIds = await _santiyeReadRepository.Query
                .AsNoTracking()
                .Include(i => i.SantiyeSirkets)
                .Where(s => s.SantiyeSirkets.Any(ss => ss.SirketId == sirketId))
                .Select(s => s.Id)
                .ToListAsync(cancellationToken);

            // Then get the full santiye details for those IDs
            var datas = await _santiyeReadRepository.Query
                .AsNoTracking()
                .Where(s => santiyeIds.Contains(s.Id))
                .Select(s => new SantiyeListDropdownVM
                {
                    Id = s.Id,
                    Ad = s.Ad
                })
                .ToListAsync(cancellationToken);

            return datas;
        }


    }
}
