
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services;

public class MenuItemService
{
    private readonly IMenuItemRepository _repository;

    public MenuItemService(IMenuItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<MenuItemDTO>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(MapToDTO).ToList();
    }

    public async Task<MenuItemDTO?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? null : MapToDTO(item);
    }

    public async Task<List<MenuItemDTO>> GetByCategoryIdAsync(int categoryId)
    {
        var items = await _repository.GetByCategoryIdAsync(categoryId);
        return items.Select(MapToDTO).ToList();
    }

    public async Task<MenuItemDTO> AddAsync(MenuItemDTO dto)
    {
        if (dto.Price < 0)
            throw new ArgumentException("Price cannot be negative.");

        var item = new MenuItem
        {
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            ImageUrl = dto.ImageUrl,
            IsAvailable = dto.IsAvailable
        };

        var result = await _repository.AddAsync(item);
        return MapToDTO(result);
    }

    public async Task<MenuItemDTO?> UpdateAsync(int id, MenuItemDTO dto)
    {
        if (dto.Price < 0)
            throw new ArgumentException("Price cannot be negative.");

        var item = await _repository.GetByIdAsync(id);

        if (item == null)
            return null;

        item.CategoryId = dto.CategoryId;
        item.Name = dto.Name;
        item.Description = dto.Description;
        item.Price = dto.Price;
        item.ImageUrl = dto.ImageUrl;
        item.IsAvailable = dto.IsAvailable;

        var result = await _repository.UpdateAsync(item);
        return MapToDTO(result);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }

    private static MenuItemDTO MapToDTO(MenuItem item)
    {
        return new MenuItemDTO
        {
            Id = item.Id,
            CategoryId = item.CategoryId,
            Name = item.Name,
            Description = item.Description,
            Price = item.Price,
            ImageUrl = item.ImageUrl,
            IsAvailable = item.IsAvailable
        };
    }
}
