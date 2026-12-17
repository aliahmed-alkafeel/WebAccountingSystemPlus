using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Principal;

namespace AccountingSystem.Extensions
{
    public static class UserExtensions
    {
        public static Guid? GetUserId(this IPrincipal principal)
        {
            if (principal?.Identity is ClaimsIdentity claimsIdentity)
            {
                var userIdClaim = claimsIdentity.FindFirst(JwtRegisteredClaimNames.Sub);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out Guid userId))
                {
                    return userId;
                }
            }
            return null;
        }
    }
}
