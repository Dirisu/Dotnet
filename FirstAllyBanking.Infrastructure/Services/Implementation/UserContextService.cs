using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FirstAllyBanking.Infrastructure.Services.Interface;
using Microsoft.AspNetCore.Http;

namespace FirstAllyBanking.Infrastructure.Services.Implementation
{
    public class UserContextService : IUserContextService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContextService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            if (user == null)
                return null;

            // You can use JwtRegisteredClaimNames.Sub or ClaimTypes.NameIdentifier
            return user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        }
    }
}
