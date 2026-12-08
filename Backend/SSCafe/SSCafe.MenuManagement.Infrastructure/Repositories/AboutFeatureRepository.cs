
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories;

public class AboutFeatureRepository : IAboutFeatureRepository
{
    private readonly MenuManagementDbContext _context;

    public AboutFeatureRepository(MenuManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<AboutFeature>> GetAllAsync()
    {
        return await _context.AboutFeatures
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    public async Task<AboutFeature?> GetByIdAsync(int id)
    {
        return await _context.AboutFeatures.FindAsync(id);
    }

    public async Task<List<AboutFeature>> GetActiveFeaturesAsync()
    {
        return await _context.AboutFeatures
            .Where(x => x.IsActive)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    public async Task<AboutFeature> AddAsync(AboutFeature feature)
    {
        await _context.AboutFeatures.AddAsync(feature);
        await _context.SaveChangesAsync();

        return feature;
    }

    public async Task<AboutFeature> UpdateAsync(AboutFeature feature)
    {
        feature.UpdatedAt = DateTime.UtcNow;

        _context.AboutFeatures.Update(feature);
        await _context.SaveChangesAsync();

        return feature;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var feature = await GetByIdAsync(id);

        if (feature == null)
            return false;

        _context.AboutFeatures.Remove(feature);
        await _context.SaveChangesAsync();

        return true;
    }
}
