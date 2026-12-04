using Tharaa.Application.DTOs;

namespace Tharaa.Application.Interfaces
{
    public interface IProfileService
    {
        Task<CustomerProfileDto> GetProfileAsync(Guid userId);
        Task UpdateProfileAsync(CustomerProfileDto dto);
    }
}
