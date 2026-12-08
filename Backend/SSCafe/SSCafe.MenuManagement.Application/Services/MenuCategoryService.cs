
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services;

public class MenuCategoryService
{
    private readonly IMenuCategoryRepository _repository;

    public MenuCategoryService(IMenuCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MenuCategoryDTO>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        return categories.Select(MapToDTO).ToList();
    }

    public async Task<MenuCategoryDTO?> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        return category == null ? null : MapToDTO(category);
    }

    public async Task<MenuCategoryDTO> AddAsync(MenuCategoryDTO dto)
    {
        var category = new MenuCategory
        {
            Name = dto.Name,
            Description = dto.Description,
            IsActive = dto.IsActive,
            DisplayOrder = dto.DisplayOrder
        };

        var result = await _repository.AddAsync(category);
        return MapToDTO(result);
    }

    public async Task<MenuCategoryDTO?> UpdateAsync(int id, MenuCategoryDTO dto)
    {
        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            return null;

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.IsActive = dto.IsActive;
        category.DisplayOrder = dto.DisplayOrder;

        var result = await _repository.UpdateAsync(category);
        return MapToDTO(result);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }

    private static MenuCategoryDTO MapToDTO(MenuCategory category)
    {
        return new MenuCategoryDTO
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive,
            DisplayOrder = category.DisplayOrder
        };
    }
}
