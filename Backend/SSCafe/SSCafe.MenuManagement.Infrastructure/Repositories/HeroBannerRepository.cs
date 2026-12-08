
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories;

public class HeroBannerRepository : IHeroBannerRepository
{
    private readonly MenuManagementDbContext _context;

    public HeroBannerRepository(MenuManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<HeroBanner>> GetAllAsync()
    {
        return await _context.HeroBanners
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    public async Task<HeroBanner?> GetByIdAsync(int id)
    {
        return await _context.HeroBanners.FindAsync(id);
    }

    public async Task<List<HeroBanner>> GetActiveBannersAsync()
    {
        return await _context.HeroBanners
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    public async Task<HeroBanner> AddAsync(HeroBanner banner)
    {
        await _context.HeroBanners.AddAsync(banner);
        await _context.SaveChangesAsync();
        return banner;
    }

    public async Task<HeroBanner> UpdateAsync(HeroBanner banner)
    {
        banner.UpdatedAt = DateTime.UtcNow;

        _context.HeroBanners.Update(banner);
        await _context.SaveChangesAsync();

        return banner;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var banner = await GetByIdAsync(id);

        if (banner == null)
            return false;

        _context.HeroBanners.Remove(banner);
        await _context.SaveChangesAsync();

        return true;
    }
}
