using Microsoft.AspNetCore.Mvc;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        var profile = await _profileService.GetProfileAsync(userId);
        if (profile == null) return NotFound();
        return Ok(profile);
    }

    [HttpPut("{userId}")]
    public async Task<IActionResult> UpdateProfile(Guid userId, CustomerProfileDto dto)
    {
        dto.UserId = userId;
        await _profileService.UpdateProfileAsync(dto);
        return Ok(dto);
    }
}
