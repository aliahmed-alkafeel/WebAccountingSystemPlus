using AccountingSystem.DTOs;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using WebAccountingSystem.Server.DTOs;
using WebAccountingSystem.Server.DTOs.CategoryDTOs;

namespace AccountingSystem.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
        Task<PagedResultDto<CategoryDto, CategoryFilterDto>> GetPagedCategoriesAsync(CategoryFilterDto filter);
        Task<CategoryDto> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto model);
        Task<CategoryDto> UpdateCategoryAsync(Guid id, UpdateCategoryDto model);
        Task<CategoryDto> DeleteCategoryAsync(Guid modelId, CancellationToken cancellationToken = default);
    }
}
