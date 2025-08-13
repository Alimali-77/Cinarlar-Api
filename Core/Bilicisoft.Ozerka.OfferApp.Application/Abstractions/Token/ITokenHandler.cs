using Bilicisoft.Ozerka.OfferApp.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Token
{
    public interface ITokenHandler
    {
        // Token üretme, refresh token üretme, vs metotları burada tanımlayacağız.

        DTOs.Token CreateAccessToken(int second, string role, string userId, string userName, string nameSurname);
        string CreateRefreshToken();
    }
}
