using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Depos;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Depos;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.DepoSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class DepoService : IDepoService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IDepoSirketWriteRepository _depoSirketWriteRepository;
        private readonly IDepoReadRepository _depoReadRepository;
        private readonly IDepoWriteRepository _depoWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public (long id, string userName) _adminUser { get; set; }
        public DepoService(
            RoleManager<Role> roleManager,
            UserManager<User> userManager,
            IClientUtility clientUtility,
            IDepoSirketWriteRepository depoSirketWriteRepository,
            IDepoReadRepository depoReadRepository, IDepoWriteRepository depoWriteRepository, IUnitOfWork unitOfWork)
        {
            _depoSirketWriteRepository = depoSirketWriteRepository;
            _depoReadRepository = depoReadRepository;
            _depoWriteRepository = depoWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<Depo> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var data = await _depoReadRepository.Query.AsNoTracking()
                .Where(x => x.Id == id)
                .Include(i => i.DepoSirkets)
                .ThenInclude(t => t.Sirket)
                .FirstOrDefaultAsync(cancellationToken);
            return data;
        }

        public async Task<(int totalCount, List<Depo> datas)> GetFilterAsync(int page, int size, string? query, CancellationToken cancellationToken)
        {
            IQueryable<Depo> filterQuery = _depoReadRepository.Query.AsNoTracking();
            var _adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
            var _isAdmin = _adminUsers.Any(x => x.Id == _adminUser.id);
            if (!_isAdmin)
                filterQuery = filterQuery.Where(x => x.UserId == _adminUser.id);
            int totalCount = await filterQuery.CountAsync();
            if (!query.IsNullOrEmpty())
                filterQuery = filterQuery.Where(x => x.Ad.ToLower().Contains(query.ToLower()) || x.Kod.ToLower().Contains(query.ToLower()));
            var datas = await filterQuery
                .OrderByDescending(o => o.EklemeTarih)
                .Skip(page * size)
                .Take(size)
                .Include(i => i.User)
                .ToListAsync(cancellationToken);
            return (totalCount, datas);
        }

        public async Task<(bool result, long id)> CreateAsync(Depo model, List<long> sirkets, CancellationToken cancellationToken)
        {
            // depo - sirketleri ekle !
            model.DepoSirkets = new List<DepoSirket>();
            foreach (var sirket in sirkets)
                model.DepoSirkets.Add(new() { SirketId = sirket });
            (bool result, Depo entity) result = new();
            try
            {
                result = await _depoWriteRepository.InsertAsync(model, cancellationToken);
                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new Depo() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        public async Task<bool> UpdateAsync(Depo model, List<long> sirkets, CancellationToken cancellationToken)
        {
            // depo - şirketleri güncelle !

            var depo = await _depoWriteRepository.Query.AsTracking()
                .Where(x => x.Id == model.Id)
                .Include(i => i.DepoSirkets)
                .FirstOrDefaultAsync(cancellationToken);

            var depoSirketControl = await AddOrUpdateControlAsync(depo.DepoSirkets.Select(s => s.SirketId).ToList(), sirkets);

            foreach (var item in depoSirketControl.deleteds)
            {
                var control = depo.DepoSirkets.Where(x => x.SirketId == item).FirstOrDefault();
                if (control != null)
                    _depoSirketWriteRepository.Remove(control);
            }

            foreach (var sirket in depoSirketControl.adds)
                // await _depoSirketWriteRepository.AddAsync(new() { DepoId = depo.Id, SirketId = sirket, Id = 0 });
                depo.DepoSirkets.Add(new() { Id = 0, SirketId = sirket, DepoId = depo.Id });

            bool result = false;

            depo.Ad = model.Ad;
            depo.Kod = model.Kod;
            depo.Telefon = model.Telefon;
            depo.Email = model.Email;
            depo.Adres = model.Adres;
            depo.UserId = model.UserId;
            depo.Aciklama = model.Aciklama;

            try
            {
                result = await _depoWriteRepository.UpdateAsync(depo);
                if (result)
                {
                    int count = await _unitOfWork.SaveChangesAsync(cancellationToken);
                    result = count == 0 ? false : true;
                }
            }
            catch (Exception)
            {
                result = false;
                throw;
            }

            return result;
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

        public async Task<List<DepoDropdownVM>> GetDeposBySirkets(List<long> sirkets, CancellationToken cancellationToken)
        {
            var query = _depoReadRepository.Query.AsNoTracking();
            query = query.Include(i => i.DepoSirkets);
            query = query.Where(x => x.DepoSirkets.Any(s => sirkets.Any(vv => vv == s.SirketId)));
            var datas = await query.Select(s => new DepoDropdownVM
            {
                Id = s.Id,
                Ad = s.Ad
            }).ToListAsync();
            return datas;
        }
    }
}
