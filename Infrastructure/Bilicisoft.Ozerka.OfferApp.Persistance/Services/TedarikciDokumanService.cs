using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class TedarikciDokumanService : ITedarikciDokumanService
    {
        private readonly UserManager<User> _userManager;
        private readonly ITedarikciDokumanReadRepository _tedarikciDokumanReadRepository;
        private readonly ITedarikciDokumanWriteRepository _tedarikciDokumanWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public (long id, string userName) _adminUser { get; set; }
        public TedarikciDokumanService(
            IClientUtility clientUtility,
            UserManager<User> userManager,
            ITedarikciDokumanReadRepository tedarikciDokumanReadRepository,
            ITedarikciDokumanWriteRepository tedarikciDokumanWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _tedarikciDokumanReadRepository = tedarikciDokumanReadRepository;
            _tedarikciDokumanWriteRepository = tedarikciDokumanWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
        }

        public async Task<(bool result, long id)> CreateAsync(TedarikciDokuman model, CancellationToken cancellationToken)
        {
            (bool result, TedarikciDokuman entity) result = new();
            try
            {
                result = await _tedarikciDokumanWriteRepository.InsertAsync(model, cancellationToken);
                if (result.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                result.result = false;
                result.entity = new TedarikciDokuman() { Id = 0 };
                throw;
            }
            return (result.result, result.entity.Id);
        }

        // tedarikçiId => 0 geliyorsa user a göre listeleme yap
        public async Task<(int totalCount, List<TedarikciDokumanListDTO> datas)> GetFilterAsync(int page, int size, long tedarikciId, string? query, CancellationToken cancellationToken)
        {
            var _dataQuery = _tedarikciDokumanReadRepository.Query.AsNoTracking();
            if (tedarikciId != 0)
                _dataQuery = _dataQuery.Where(x => x.TedarikciId == tedarikciId);
            else
                _dataQuery = _dataQuery.Where(x => x.Yetkilis != null ? x.Yetkilis.Contains(_adminUser.id.ToString()) : false);

            if (!query.IsNullOrEmpty())
                _dataQuery = _dataQuery.Where(x => x.Ad.Contains(query) || x.Aciklama.Contains(query) || x.Etikets.Contains(query) || x.Tedarikci.Ad.Contains(query));

            int totalCount = await _dataQuery.CountAsync();

            var _userQuery = _userManager.Users.AsNoTracking();

            var datas = await _dataQuery.Join(
                _userQuery,
                td => td.EkleyenId,
                u => u.Id,
                (td, u) => new TedarikciDokumanListDTO
                {
                    TedarikciAd = td.Tedarikci.Ad,
                    Id = td.Id,
                    Tarih = td.EklemeTarih,
                    Aciklama = td.Aciklama,
                    Ad = td.Ad,
                    Etikets = td.Etikets,
                    IsTum = td.IsTum,
                    Path = td.Path,
                    Yukleyen = u.AdSoyad
                }).ToListAsync(cancellationToken);

            return (totalCount, datas);
        }

        public async Task<bool> UpdateAsync(long id, string yetkiliIds)
        {
            var data = await _tedarikciDokumanWriteRepository.Query.AsTracking().Where(x => x.Id == id).FirstOrDefaultAsync();
            data.Yetkilis = yetkiliIds;
            int count = await _unitOfWork.SaveChangesAsync();
            return count != 0 ? true : false;
        }

        public async Task<List<UserListVM>> GetTedarikciDokumanByYetkilis(long id)
        {
            List<UserListVM> userListVMs = new();
            var data = await _tedarikciDokumanReadRepository.Query.AsNoTracking().Where(x => x.Id == id).FirstOrDefaultAsync();
            var _yetkilis = data.Yetkilis == null || data.Yetkilis == "" ? new List<long>() : data.Yetkilis.Split(",").Select(s => Convert.ToInt64(s)).ToList();

            userListVMs = await _userManager.Users.AsNoTracking()
                .Where(x => _yetkilis.Any(a => a == x.Id))
                .Select(s => new UserListVM
                {
                    Id = s.Id,
                    AdSoyad = s.AdSoyad
                })
                .ToListAsync();

            return userListVMs;
        }
    }
}
