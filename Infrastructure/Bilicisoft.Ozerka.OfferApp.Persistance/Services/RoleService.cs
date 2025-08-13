using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Claims;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<Role> _roleManager;
        public RoleService(RoleManager<Role> roleManager)
        {
            _roleManager = roleManager;
        }

        /// <summary>
        /// Rol ekleme metodudur.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BaseException"></exception>
        public async Task<(bool result, long id)> CreateAsync(RoleCreateModel model, List<CLaimCreateOrUpdateModel> claims, CancellationToken cancellationToken)
        {
            Role role = new() { Id = 0, Name = model.Name };
            IdentityResult createResult = await _roleManager.CreateAsync(role);

            foreach (var c in claims)
            {
                System.Security.Claims.Claim claimTypeAndValue = new(c.ClaimType, c.ClaimValue);
                IdentityResult addClaimResult = await _roleManager.AddClaimAsync(role, claimTypeAndValue); // ToDo - Kontrol edilebilir.
            }

            if (!createResult.Succeeded)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Rol ekleme sırasında bir hata meydana geldi.");
            return (createResult.Succeeded, role.Id);
        }

        public async Task<RoleSingleVM> GetByIdAsync(long id)
        {
            Role? role = await _roleManager.Roles.Where(x => x.Id == id).FirstOrDefaultAsync();
            if (role == null)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Rol bulunamadı.");
            var claims = await _roleManager.GetClaimsAsync(role);
            RoleSingleVM roleSingleVM = new()
            {
                Id = role.Id,
                Ad = role.Ad,
                Name = role.Name,
                Claims = claims.Select(s=>s.Value).ToList()
            };
            return roleSingleVM;
        }

        public async Task<(int totalCount, List<Role> datas)> GetFilterAsync(int page, int size)
        {
            List<Role> datas = await _roleManager.Roles.ToListAsync();
            return (datas.Count, datas);
        }

        /// <summary>
        /// Rol güncelleme metodudur.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BaseException"></exception>
        public async Task<bool> UpdateAsync(RoleUpdateModel model, List<CLaimCreateOrUpdateModel> claims, CancellationToken cancellationToken)
        {
            Role? role = await _roleManager.FindByIdAsync(model.Id.ToString());
            if (role == null)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Rol bulunamadı.");
            role.Name = model.Name;
            IdentityResult updateResult = await _roleManager.UpdateAsync(role);

            IList<System.Security.Claims.Claim> currentClaimsByClaim = await _roleManager.GetClaimsAsync(role);
            // Dictionary kullan !
            var currentClaims = currentClaimsByClaim.ToDictionary(m => m.Type, m => m.Value);


            var claimControlResult = await ClaimControl(currentClaims, claims);

            // delete
            foreach (var item in claimControlResult.a2)
            {
                var ss = await _roleManager.RemoveClaimAsync(role, new System.Security.Claims.Claim(item.ClaimType, item.ClaimValue));
            }

            // add
            foreach (var item in claimControlResult.a1)
            {
                var aa = await _roleManager.AddClaimAsync(role, new System.Security.Claims.Claim(item.ClaimType, item.ClaimValue));
            }

            if (!updateResult.Succeeded)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Rol güncelleme sırasında bir hata meydana geldi.");
            return updateResult.Succeeded;
        }

        private async Task<(List<CLaimCreateOrUpdateModel> a1, List<CLaimCreateOrUpdateModel> a2)> ClaimControl(Dictionary<string, string> currents, List<CLaimCreateOrUpdateModel> claims)
        {
            List<CLaimCreateOrUpdateModel> addsRes = new List<CLaimCreateOrUpdateModel>();
            List<CLaimCreateOrUpdateModel> deletedRes = new List<CLaimCreateOrUpdateModel>();
            // Yeni eklenecekler
            foreach (var item in claims)
            {
                var control = currents.Where(x => x.Value == item.ClaimValue).FirstOrDefault();
                if (control.Key == null)
                    addsRes.Add(item);
            }
            // Silinecekler
            foreach (var item in currents)
            {
                var control = claims.Where(x => x.ClaimValue == item.Value).FirstOrDefault();
                if (control == null)
                    deletedRes.Add(new() { ClaimType = item.Key, ClaimValue = item.Value });
            }

            return await Task.FromResult((addsRes, deletedRes));
        }
    }
}
