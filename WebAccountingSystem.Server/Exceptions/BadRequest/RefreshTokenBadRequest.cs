using AccountingSystem.Exceptions.BadRequest;

namespace WebAccountingSystem.Server.Exceptions.BadRequest
{
    public sealed class RefreshTokenBadRequest : BadRequestException
    {
        public RefreshTokenBadRequest()
        : base("Invalid client request. The tokenDto has some invalid values.")
        {
        }
    }
}
