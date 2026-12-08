using FluentValidation;
using WebAccountingSystem.Server.DTOs.ItemDTOs;
using WebAccountingSystem.Server.Validators.Shared;

namespace WebAccountingSystem.Server.Validators.Items
{
    public sealed class ItemFilterValidator : AbstractValidator<ItemFilterDto>
    {
        public ItemFilterValidator()
        {
            Include(new PagedFilterValidator());

            RuleFor(x => x.CategoryId).NotEqual(Guid.Empty).WithMessage("معرّف التصنيف غير صالح.");

            RuleFor(x => x.MinPrice).GreaterThanOrEqualTo(0m).WithMessage("لا يمكن أن يكون الحد الأدنى للسعر سالباً.");

            RuleFor(x => x.MaxPrice).GreaterThanOrEqualTo(0m).WithMessage("لا يمكن أن يكون الحد الأقصى للسعر سالباً.");

            RuleFor(x => x.MaxPrice)
                .Must((filter, maxPrice) => maxPrice >= filter.MinPrice)
                .WithMessage("يجب ألا يقل الحد الأقصى للسعر عن الحد الأدنى.")
                .When(filter => filter.MinPrice.HasValue && filter.MaxPrice.HasValue);
        }
    }
}
