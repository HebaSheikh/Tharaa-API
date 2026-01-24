using Microsoft.EntityFrameworkCore;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;
using Tharaa.Domain.Entities;

public class ProfileService : IProfileService
{
    private readonly TharaaDbContext _context;

    public ProfileService(TharaaDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerProfileDto> GetProfileAsync(Guid userId)
    {
        var profile = await _context.CustomerProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null) return null;

        return new CustomerProfileDto
        {
            UserId = profile.UserId,
            FullName = profile.FullName,
            PhoneNumber = Decrypt(profile.PhoneNumberEncrypted),
            Address = Decrypt(profile.AddressEncrypted)
        };
    }

    public async Task UpdateProfileAsync(CustomerProfileDto dto)
    {
        var profile = await _context.CustomerProfiles.FirstOrDefaultAsync(p => p.UserId == dto.UserId);
        if (profile == null)
        {
            profile = new CustomerProfile
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                FullName = dto.FullName,
                PhoneNumberEncrypted = Encrypt(dto.PhoneNumber),
                AddressEncrypted = Encrypt(dto.Address)
            };
            _context.CustomerProfiles.Add(profile);
        }
        else
        {
            profile.FullName = dto.FullName;
            profile.PhoneNumberEncrypted = Encrypt(dto.PhoneNumber);
            profile.AddressEncrypted = Encrypt(dto.Address);
        }

        await _context.SaveChangesAsync();
    }

    private string Encrypt(string plainText)
    {
        // هنا ممكن تضيفي تشفير AES أو أي طريقة مناسبة
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(plainText));
    }

    private string Decrypt(string cipherText)
    {
        return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(cipherText));
    }
}
