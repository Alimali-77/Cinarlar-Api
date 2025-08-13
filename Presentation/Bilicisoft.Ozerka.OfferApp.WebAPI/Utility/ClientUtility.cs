using Bilicisoft.External.SPK.Application.Utility;

namespace Bilicisoft.External.SPK.WebAPI.Utility
{
    public class ClientUtility : IClientUtility
    {
        readonly HttpContext _httpContext;
        private long? _adminUserId;
        private string? _adminUserName;
        public ClientUtility(IHttpContextAccessor httpContextAccessor)
        {
            _httpContext = httpContextAccessor.HttpContext;
        }

        public (long id, string userName) GetAdminUser()
        {
            var name = _httpContext.User.Identity?.Name;
            _adminUserId = 0;
            var user = _httpContext.User;
            //var userId = user.Claims?.FindFirst("userId");
            // && name == LoginType.Admin.ToString()
            if (user.Identity.IsAuthenticated)
            {
                var claimValue = user.Claims.FirstOrDefault(o => o.Type == "userId").Value;
                if (claimValue != null)
                    _adminUserId = Convert.ToInt32(claimValue);

                var claimUserValue = user.Claims.FirstOrDefault(o => o.Type == "userName").Value;
                if (claimUserValue != null)
                    _adminUserName = claimUserValue;
            }

            return ((long)_adminUserId, _adminUserName);
        }

    }
}
