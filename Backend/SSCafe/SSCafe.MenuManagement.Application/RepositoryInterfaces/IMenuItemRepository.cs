
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.RepositoryInterfaces;

public interface IMenuItemRepository
{
    Task<List<MenuItem>> GetAllAsync();

    Task<MenuItem?> GetByIdAsync(int id);

    Task<List<MenuItem>> GetByCategoryIdAsync(int categoryId);

    Task<MenuItem> AddAsync(MenuItem item);

    Task<MenuItem> UpdateAsync(MenuItem item);

    Task<bool> DeleteAsync(int id);
}
