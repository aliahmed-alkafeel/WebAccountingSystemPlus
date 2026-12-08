using FluentValidation;
using WebAccountingSystem.Server.DTOs.CategoryDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Categories
{
    public sealed class CategoryFilterValidator : AbstractValidator<CategoryFilterDto>
    {
        public CategoryFilterValidator()
        {
            Include(new PagedFilterValidator());
        }
    }
}
