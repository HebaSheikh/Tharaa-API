using Microsoft.EntityFrameworkCore;
using Tharaa.Application.DTOs;
using Tharaa.Application.Interfaces;
using Tharaa.Domain.Entities;

public class CategoryService : ICategoryService
{
    private readonly TharaaDbContext _context;

    public CategoryService(TharaaDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        return await _context.Categories
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description })
            .ToListAsync();
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return null;

        return new CategoryDto { Id = category.Id, Name = category.Name, Description = category.Description };
    }

    public async Task CreateAsync(CategoryDto dto)
    {
        var category = new Category { Id = Guid.NewGuid(), Name = dto.Name, Description = dto.Description };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CategoryDto dto)
    {
        var category = await _context.Categories.FindAsync(dto.Id);
        if (category == null) return;

        category.Name = dto.Name;
        category.Description = dto.Description;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }
}
