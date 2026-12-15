using WebAccountingSystem.Server.DTOs;

namespace WebAccountingSystem.Server.Extensions
{
    public static class RefreshTokenCookieExtensions
    {
        private const string CookieName = "refreshToken";

        private static CookieOptions GetCookieOptions(
            DateTimeOffset? expiryTime = null)
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                Expires = expiryTime,
                SameSite = SameSiteMode.Strict,
                Path = "/api"
            };
        }

        public static void SetRefreshTokenCookie(
            this HttpResponse response, TokenDto token)
        {
            response.Cookies.Append(
                CookieName,
                token.RefreshToken,
                GetCookieOptions(token.RefreshTokenExpiryTime));
        }

        public static string? GetRefreshTokenCookie(
            this HttpRequest request)
        {
            return request.Cookies[CookieName];
        }

        public static void DeleteRefreshTokenCookie(
            this HttpResponse response)
        {
            response.Cookies.Delete(
                CookieName,
                GetCookieOptions());
        }
    }
}