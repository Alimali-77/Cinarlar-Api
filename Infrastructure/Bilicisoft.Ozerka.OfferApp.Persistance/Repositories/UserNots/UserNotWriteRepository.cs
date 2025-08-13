using Bilicisoft.Ozerka.OfferApp.Application.Repositories.UserNots;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.UserNots
{
    public class UserNotWriteRepository : WriteRepository<UserNot>, IUserNotWriteRepository
    {
        public UserNotWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
