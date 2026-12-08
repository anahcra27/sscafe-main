
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories;

public class AboutUsRepository : IAboutUsRepository
{
    private readonly MenuManagementDbContext _context;

    public AboutUsRepository(MenuManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<AboutUs>> GetAllAsync()
    {
        return await _context.AboutUs
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<AboutUs?> GetByIdAsync(int id)
    {
        return await _context.AboutUs.FindAsync(id);
    }

    public async Task<AboutUs?> GetActiveAboutUsAsync()
    {
        return await _context.AboutUs
            .FirstOrDefaultAsync(x => x.IsActive);
    }

    public async Task<AboutUs> AddAsync(AboutUs aboutUs)
    {
        await _context.AboutUs.AddAsync(aboutUs);
        await _context.SaveChangesAsync();

        return aboutUs;
    }

    public async Task<AboutUs> UpdateAsync(AboutUs aboutUs)
    {
        aboutUs.UpdatedAt = DateTime.UtcNow;

        _context.AboutUs.Update(aboutUs);
        await _context.SaveChangesAsync();

        return aboutUs;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var aboutUs = await GetByIdAsync(id);

        if (aboutUs == null)
            return false;

        _context.AboutUs.Remove(aboutUs);
        await _context.SaveChangesAsync();

        return true;
    }
}
