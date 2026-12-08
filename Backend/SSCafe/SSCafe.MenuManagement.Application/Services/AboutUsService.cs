
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services;

public class AboutUsService
{
    private readonly IAboutUsRepository _repository;

    public AboutUsService(IAboutUsRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AboutUsDTO>> GetAllAsync()
    {
        var records = await _repository.GetAllAsync();
        return records.Select(MapToDTO).ToList();
    }

    public async Task<AboutUsDTO?> GetActiveAboutUsAsync()
    {
        var record = await _repository.GetActiveAboutUsAsync();
        return record == null ? null : MapToDTO(record);
    }

    public async Task<AboutUsDTO?> GetByIdAsync(int id)
    {
        var record = await _repository.GetByIdAsync(id);
        return record == null ? null : MapToDTO(record);
    }

    public async Task<AboutUsDTO> AddAsync(AboutUsDTO dto)
    {
        var record = new AboutUs
        {
            Title = dto.Title,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            IsActive = dto.IsActive
        };

        var result = await _repository.AddAsync(record);
        return MapToDTO(result);
    }

    public async Task<AboutUsDTO?> UpdateAsync(int id, AboutUsDTO dto)
    {
        var record = await _repository.GetByIdAsync(id);

        if (record == null)
            return null;

        record.Title = dto.Title;
        record.Description = dto.Description;
        record.ImageUrl = dto.ImageUrl;
        record.IsActive = dto.IsActive;

        var result = await _repository.UpdateAsync(record);
        return MapToDTO(result);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }

    private static AboutUsDTO MapToDTO(AboutUs record)
    {
        return new AboutUsDTO
        {
            Id = record.Id,
            Title = record.Title,
            Description = record.Description,
            ImageUrl = record.ImageUrl,
            IsActive = record.IsActive
        };
    }
}
