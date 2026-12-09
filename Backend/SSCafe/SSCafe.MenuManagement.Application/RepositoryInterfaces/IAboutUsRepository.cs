
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.RepositoryInterfaces;

public interface IAboutUsRepository
{
    Task<List<AboutUs>> GetAllAsync();

    Task<AboutUs?> GetByIdAsync(int id);

    Task<AboutUs?> GetActiveAboutUsAsync();

    Task<AboutUs> AddAsync(AboutUs aboutUs);

    Task<AboutUs> UpdateAsync(AboutUs aboutUs);

    Task<bool> DeleteAsync(int id);
}
