using WebAccountingSystem.Server.DTOs;

namespace WebAccountingSystem.Server.Extensions
{
    public static class RefreshTokenCookieExtensions
    {
        private const string CookieName = "refreshToken";

        private static CookieOptions GetCookieOptions()
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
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
                GetCookieOptions());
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
