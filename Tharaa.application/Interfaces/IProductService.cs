using Tharaa.Application.DTOs;

namespace Tharaa.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto> GetByIdAsync(Guid id);
        Task CreateAsync(ProductDto product);
        Task UpdateAsync(ProductDto product);
        Task DeleteAsync(Guid id);
    }
}
