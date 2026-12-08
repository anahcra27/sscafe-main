
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.RepositoryInterfaces;

public interface IMenuCategoryRepository
{
    Task<List<MenuCategory>> GetAllAsync();

    Task<MenuCategory?> GetByIdAsync(int id);

    Task<MenuCategory> AddAsync(MenuCategory category);

    Task<MenuCategory> UpdateAsync(MenuCategory category);

    Task<bool> DeleteAsync(int id);
}
