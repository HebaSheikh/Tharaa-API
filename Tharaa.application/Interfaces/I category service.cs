using Tharaa.Application.DTOs;

namespace Tharaa.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllAsync();
        Task<CategoryDto> GetByIdAsync(Guid id);
        Task CreateAsync(CategoryDto category);
        Task UpdateAsync(CategoryDto category);
        Task DeleteAsync(Guid id);
    }
}
