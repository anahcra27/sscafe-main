
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.RepositoryInterfaces;

public interface IAboutFeatureRepository
{
    Task<List<AboutFeature>> GetAllAsync();

    Task<AboutFeature?> GetByIdAsync(int id);

    Task<List<AboutFeature>> GetActiveFeaturesAsync();

    Task<AboutFeature> AddAsync(AboutFeature feature);

    Task<AboutFeature> UpdateAsync(AboutFeature feature);

    Task<bool> DeleteAsync(int id);
}
