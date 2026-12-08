
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.RepositoryInterfaces;

public interface IHeroBannerRepository
{
    Task<List<HeroBanner>> GetAllAsync();

    Task<HeroBanner?> GetByIdAsync(int id);

    Task<List<HeroBanner>> GetActiveBannersAsync();

    Task<HeroBanner> AddAsync(HeroBanner banner);

    Task<HeroBanner> UpdateAsync(HeroBanner banner);

    Task<bool> DeleteAsync(int id);
}
