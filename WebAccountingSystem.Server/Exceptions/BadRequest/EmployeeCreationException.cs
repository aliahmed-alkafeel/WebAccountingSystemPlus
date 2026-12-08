using AccountingSystem.Exceptions.BadRequest;
using AccountingSystem.Exceptions.NotFound;
using Microsoft.AspNetCore.Identity;

namespace WebAccountingSystem.Server.Exceptions.BadRequest
{

    public sealed class EmployeeCreationException : BadRequestException
    {
        public IReadOnlyList<IdentityError> Errors { get; }

        public EmployeeCreationException(IReadOnlyList<IdentityError> errors)
            : base(string.Join(" ", errors.Select(error => error.Description)))
        {
            Errors = errors;
        }
    }
}
