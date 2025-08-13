using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IUserNotService
    {
        Task<List<UserNot>> GetsAsync(int ay, CancellationToken cancellationToken);
        Task<(bool result, long id)> CreateAsync(UserNot model, CancellationToken cancellationToken);
        Task<(bool result, long id)> UpdateAsync(UserNot model, CancellationToken cancellationToken);
    }
}
