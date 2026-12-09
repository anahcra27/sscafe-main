
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories;

public class MenuCategoryRepository : IMenuCategoryRepository
{
    private readonly MenuManagementDbContext _context;

    public MenuCategoryRepository(MenuManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<MenuCategory>> GetAllAsync()
    {
        return await _context.MenuCategories
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    public async Task<MenuCategory?> GetByIdAsync(int id)
    {
        return await _context.MenuCategories.FindAsync(id);
    }

    public async Task<MenuCategory> AddAsync(MenuCategory category)
    {
        await _context.MenuCategories.AddAsync(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<MenuCategory> UpdateAsync(MenuCategory category)
    {
        _context.MenuCategories.Update(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await GetByIdAsync(id);

        if (category == null)
            return false;

        _context.MenuCategories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}
