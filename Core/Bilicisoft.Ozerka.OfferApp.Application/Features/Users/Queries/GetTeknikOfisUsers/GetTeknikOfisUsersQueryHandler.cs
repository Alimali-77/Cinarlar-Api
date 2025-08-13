using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetTeknikOfisUsers
{
    public class GetTeknikOfisUsersQueryHandler : IRequestHandler<GetTeknikOfisUsersQueryRequest, ListResponse<GetTeknikOfisUsersQueryResponse>>
    {
        private readonly UserManager<User> _userManager;

        public GetTeknikOfisUsersQueryHandler(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<ListResponse<GetTeknikOfisUsersQueryResponse>> Handle(GetTeknikOfisUsersQueryRequest request, CancellationToken cancellationToken)
        {
            // Get users in TeknikOfisUzmani role
            var teknikOfisUzmaniUsers = await _userManager.GetUsersInRoleAsync("TeknikOfisUzmani");

            // Get users in TeknikOfisMuduru role
            var teknikOfisMuduruUsers = await _userManager.GetUsersInRoleAsync("TeknikOfisMuduru");

            // Combine the lists and map to response
            var combinedUsers = new List<GetTeknikOfisUsersQueryResponse>();

            foreach (var user in teknikOfisUzmaniUsers)
            {
                combinedUsers.Add(new GetTeknikOfisUsersQueryResponse
                {
                    Id = user.Id,
                    AdSoyad = user.AdSoyad,
                    Role = "TeknikOfisUzmani",
                    Unvan = user.Unvan,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber ?? ""
                });
            }

            foreach (var user in teknikOfisMuduruUsers)
            {
                combinedUsers.Add(new GetTeknikOfisUsersQueryResponse
                {
                    Id = user.Id,
                    AdSoyad = user.AdSoyad,
                    Role = "TeknikOfisMuduru",
                    Unvan = user.Unvan,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber ?? ""
                });
            }

            // Sort by role and then by name for organized display
            var sortedUsers = combinedUsers
                .OrderBy(u => u.Role)
                .ThenBy(u => u.AdSoyad)
                .ToList();

            return new ListSuccessResponse<GetTeknikOfisUsersQueryResponse>().Success(sortedUsers);
        }
    }
}