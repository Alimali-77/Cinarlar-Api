using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.UserNots;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Services
{
    public class UserNotService : IUserNotService
    {
        private readonly IUserNotReadRepository _userNotReadRepository;
        private readonly IUserNotWriteRepository _userNotWriteRepository;
        private readonly IUnitOfWork _unitOfWork;
        public (long id, string userName) _adminUser { get; set; }
        public UserNotService(
            IClientUtility clientUtility,
            IUserNotReadRepository userNotReadRepository,
            IUserNotWriteRepository userNotWriteRepository,
            IUnitOfWork unitOfWork)
        {
            _userNotReadRepository = userNotReadRepository;
            _userNotWriteRepository = userNotWriteRepository;
            _unitOfWork = unitOfWork;
            _adminUser = clientUtility.GetAdminUser();
        }

        public async Task<List<UserNot>> GetsAsync(int ay, CancellationToken cancellationToken)
        {
            var _dataQuery = _userNotReadRepository.Query.AsNoTracking();
            if (ay != 0)
                _dataQuery = _dataQuery.Where(x => x.Ay == ay);
            _dataQuery = _dataQuery.Where(x => x.UserId == _adminUser.id);
            var datas = await _dataQuery.ToListAsync(cancellationToken);
            return datas;
        }

        public async Task<(bool result, long id)> CreateAsync(UserNot model, CancellationToken cancellationToken)
        {
            model.UserId = _adminUser.id;
            var res = await _userNotWriteRepository.InsertAsync(model, cancellationToken);
            try
            {
                if (res.result)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {

                throw;
            }
            return (res.result, res.entity.Id);
        }

        public async Task<(bool result, long id)> UpdateAsync(UserNot model, CancellationToken cancellationToken)
        {
            model.UserId = _adminUser.id;
            var res = await _userNotWriteRepository.UpdateAsync(model);
            try
            {
                if (res)
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception e)
            {

                throw;
            }
            return (res, model.Id);
        }
    }
}
