using AccountingSystem.DTOs;
using AccountingSystem.Entities;
using AccountingSystem.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAccountingSystem.Server.DTOs.CategoryDTOs;
using WebAccountingSystem.Server.Validators;

namespace AccountingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [Authorize(Roles = UserRole.AccessCategories)]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _categoryService.GetAllCategoriesAsync(cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.AccessCategories)]
        [HttpGet("GetPaged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] CategoryFilterDto filter,
            [FromServices] IValidator<CategoryFilterDto> validator)
        {
            var result = await validator.ValidateAsync(filter, filter.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }

            return Ok(await _categoryService.GetPagedCategoriesAsync(filter));
        }

        [Authorize(Roles = UserRole.AccessCategories)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await _categoryService.GetCategoryByIdAsync(id, cancellationToken);
            return Ok(result);
        }

        [Authorize(Roles = UserRole.ManageCategories)]
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(
            [FromBody] CreateCategoryDto model,
            [FromServices] IValidator<CreateCategoryDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid)
            {
                return this.InvalidRequest(result);
            }


            var category = await _categoryService.CreateCategoryAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [Authorize(Roles = UserRole.ManageCategories)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateCategoryDto model,
            [FromServices] IValidator<UpdateCategoryDto> validator)
        {
            var result = await validator.ValidateAsync(model, model.CancellationToken);
            if (!result.IsValid || id == Guid.Empty)
            {
                return this.InvalidRequest(result, routeId: id);
            }

            await _categoryService.UpdateCategoryAsync(id, model);
            return NoContent();
        }

        [Authorize(Roles = UserRole.ManageCategories)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            await _categoryService.DeleteCategoryAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
