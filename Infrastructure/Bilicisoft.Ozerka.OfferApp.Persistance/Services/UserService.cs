using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Exceptions;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        public UserService(UserManager<User> userManager, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;

        }

        public async Task<UserTalepSingleVM> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            var user = await _userManager.Users.AsNoTracking().Where(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            if (user == null)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Kullanıcı bulunamadı.");

            UserTalepSingleVM data = new()
            {
                Id = user.Id,
                AdSoyad = user.AdSoyad,
                Durum = user.Durum,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Unvan = user.Unvan
            };

            var roles = await _userManager.GetRolesAsync(user);

            data.Role = roles != null || roles.Count != 0 ? roles.FirstOrDefault() : "";

            return data;
        }

        public async Task<(int totalCount, List<UserTalepListVM> datas)> GetUsersByTalepAsync(int page, int size, bool isSatis, CancellationToken cancellationToken)
        {
            var _filterQuery = _userManager.Users.AsNoTracking();
            //.Where(x => x.UserRoles.Any(x => x.RoleId == 3));
            int totalCount = 0;
            List<UserTalepListVM> users = new List<UserTalepListVM>();

            IList<User> _users = new List<User>();
            if (isSatis)
            {
                _users = await _userManager.GetUsersInRoleAsync("SatinAlmaUzman");
                totalCount = _users.Count;
                users = _users
                    .Select(s => new UserTalepListVM
                    {
                        Id = s.Id,
                        AdSoyad = s.AdSoyad,
                        Unvan = s.Unvan,
                        Email = s.Email,
                        LastLoginDate = s.LastLoginDate,
                        PhoneNumber = s.PhoneNumber,
                        Durum = s.Durum
                    })
                    .Skip(page * size)
                    .Take(size)
                    .ToList();
            }

            else
            {
                totalCount = await _filterQuery.CountAsync();

                users = await _filterQuery
                    .Select(s => new UserTalepListVM
                    {
                        Id = s.Id,
                        AdSoyad = s.AdSoyad,
                        Unvan = s.Unvan,
                        Email = s.Email,
                        LastLoginDate = s.LastLoginDate,
                        PhoneNumber = s.PhoneNumber,
                        Durum = s.Durum
                    })
                    .Skip(page * size)
                    .Take(size)
                    .ToListAsync(cancellationToken);
            }

            return (totalCount, users);
        }

        public async Task<List<UserListVM>> Gets(EnumRol enumRol, CancellationToken cancellationToken)
        {
            //var ss = await _userManager.Users
            //    .Include(i => i.UserRoles)
            //    .ToListAsync();

            List<UserListVM> users = new List<UserListVM>();
            //var kullanicis = await _userManager.GetUsersInRoleAsync("Kullanici");
            //var kullanicis2 = await _userManager.GetUsersInRoleAsync("Admin");
            //var _kullanicis = kullanicis.Concat(kullanicis2).ToList();

            var _kullanicis = await _userManager.GetUsersInRoleAsync(enumRol.ToString());

            foreach (var item in _kullanicis)
            {
                users.Add(new()
                {
                    Id = item.Id,
                    AdSoyad = item.AdSoyad
                });
            }
            //List<UserListVM> users = superAdmins
            //    // await _userManager.Users
            //    //.Include(i => i.UserRoles)
            //    //.Where(x => x.UserRoles.Any(a => a.RoleId == 1)) // Sadece Kullanıcılar !
            //    .Select(s => new UserListVM
            //    {
            //        Id = s.Id,
            //        AdSoyad = s.AdSoyad
            //    })
            //    .ToListAsync(cancellationToken);
            return users;
        }

        /// <summary>
        /// Kullanıcı oluşturma metodudur.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BaseException"></exception>
        public async Task<(bool result, long id)> CreateAsync(UserCreateModel model)
        {
            bool result = true;
            User? user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Bu kullanıcı daha önce sisteme kayıt edilmiştir.");
            user = new User()
            {
                Id = 0,
                Email = model.Email,
                UserName = model.UserName,
                Unvan = model.Unvan,
                PhoneNumber = model.PhoneNumber,
                AdSoyad = model.AdSoyad
            };
            try
            {
                IdentityResult createResult = await _userManager.CreateAsync(user, model.Password);
                await _userManager.AddToRolesAsync(user, model.Roles);
                if (!createResult.Succeeded)
                {
                    result = false;
                    throw new BaseException(500, string.Join(",", createResult.Errors.Select(s => s.Description).ToList()), false);
                }
            }
            catch (Exception)
            {
                result = false;
                await _userManager.DeleteAsync(user);
                throw new BaseException(500, "Rol bilgisini bulunamadı.");
            }

            return (result, (long)user.Id);
        }

        /// <summary>
        /// Kullanıcı bilgilerini güncelleyen metotdur.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BaseException"></exception>
        public async Task<bool> UpdateAsync(UserUpdateModel model)
        {
            bool result = true;
            User? user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Sistem de kayıtlı kullanıcı bulunamadı.");
            user.PhoneNumber = model.PhoneNumber;
            user.Unvan = model.Unvan;
            user.AdSoyad = model.AdSoyad;
            user.Durum = model.Durum;
            try
            {
                // Role Operation
                IEnumerable<string> currentRoles = await _userManager.GetRolesAsync(user);
                var roleResult = await AddOrRemoveRolesAsync(currentRoles.ToList(), model.Roles.ToList());

                if (roleResult.removeRoles.Count != 0)
                    await _userManager.RemoveFromRolesAsync(user, roleResult.removeRoles);
                if (roleResult.addRoles.Count != 0)
                    await _userManager.AddToRolesAsync(user, roleResult.addRoles);

                if (model.Password != null)
                {
                    var _code = await _userManager.GeneratePasswordResetTokenAsync(user);
                    await _userManager.ResetPasswordAsync(user, _code, model.Password);
                }

                IdentityResult updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                    throw new BaseException(500, string.Join(",", updateResult.Errors.Select(s => s.Description).ToList()), false);
            }
            catch (Exception e)
            {
                throw new BaseException(500, "Rol bilgileri güncellenirken bir hata meydana geldi.");
            }

            return (result);
        }

        /// <summary>
        /// Kullanıcı şifre değiştirme metodudur.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BaseException"></exception>
        public async Task<bool> ChangePasswordAsync(UserPasswordChangeModel model)
        {
            User? user = await _userManager.FindByIdAsync(model.Id.ToString());
            if (user == null)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Sistem de kayıtlı kullanıcı bulunamadı.");
            // ToDo - Şimdilik E-Mail atılmayacak, direk şifre değiştirilebilir. Daha sonrasında email atılabilir.
            // Email içerisinde ki kod user tablosuna yazılarak, user update işlemi yapılabilir.
            IdentityResult changePasswordResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (!changePasswordResult.Succeeded)
                throw new BaseException(500, string.Join(",", changePasswordResult.Errors.Select(s => s.Description).ToList()), false);
            return (changePasswordResult.Succeeded);
        }

        private async Task<(List<string> removeRoles, List<string> addRoles)> AddOrRemoveRolesAsync(List<string> currentRoles, List<string> updateRoles)
        {
            //var removeRoles = updateRoles.Where(x => currentRoles.Any(y => y != x)).ToList();
            //var addRoles = currentRoles.Where(x => updateRoles.Any(y => y != x)).ToList();
            List<string> removeRoles = new List<string>();
            List<string> addRoles = new List<string>();
            currentRoles.ForEach(c =>
            {
                string? control = updateRoles.Where(x => x == c).FirstOrDefault();
                if (control == null)
                    removeRoles.Add(c);
            });

            updateRoles.ForEach(c =>
            {
                string? control = currentRoles.Where(x => x == c).FirstOrDefault();
                if (control == null)
                    addRoles.Add(c);
            });

            return await Task.FromResult((removeRoles, addRoles));
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var user = await _userManager.Users.AsTracking().Where(x => x.Id == id).FirstOrDefaultAsync();
            if (user == null)
                throw new BaseException(StatusCodes.Status500InternalServerError, "Kullanıcı bulunamadı.");
            try
            {
                user.Durum = CommonStatus.Deactive;
                await _userManager.UpdateAsync(user);
            }
            catch (Exception)
            {
                throw;
            }
            return true;
        }
    }
}
