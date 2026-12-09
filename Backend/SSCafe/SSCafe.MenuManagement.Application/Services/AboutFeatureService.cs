
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services;

public class AboutFeatureService
{
    private readonly IAboutFeatureRepository _repository;

    public AboutFeatureService(IAboutFeatureRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AboutFeatureDTO>> GetAllAsync()
    {
        var features = await _repository.GetAllAsync();
        return features.Select(MapToDTO).ToList();
    }

    public async Task<List<AboutFeatureDTO>> GetActiveFeaturesAsync()
    {
        var features = await _repository.GetActiveFeaturesAsync();
        return features.Select(MapToDTO).ToList();
    }

    public async Task<AboutFeatureDTO?> GetByIdAsync(int id)
    {
        var feature = await _repository.GetByIdAsync(id);
        return feature == null ? null : MapToDTO(feature);
    }

    public async Task<AboutFeatureDTO> AddAsync(AboutFeatureDTO dto)
    {
        var feature = new AboutFeature
        {
            Title = dto.Title,
            Description = dto.Description,
            Icon = dto.Icon,
            IsActive = dto.IsActive,
            DisplayOrder = dto.DisplayOrder
        };

        var result = await _repository.AddAsync(feature);
        return MapToDTO(result);
    }

    public async Task<AboutFeatureDTO?> UpdateAsync(int id, AboutFeatureDTO dto)
    {
        var feature = await _repository.GetByIdAsync(id);

        if (feature == null)
            return null;

        feature.Title = dto.Title;
        feature.Description = dto.Description;
        feature.Icon = dto.Icon;
        feature.IsActive = dto.IsActive;
        feature.DisplayOrder = dto.DisplayOrder;

        var result = await _repository.UpdateAsync(feature);
        return MapToDTO(result);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }

    private static AboutFeatureDTO MapToDTO(AboutFeature feature)
    {
        return new AboutFeatureDTO
        {
            Id = feature.Id,
            Title = feature.Title,
            Description = feature.Description,
            Icon = feature.Icon,
            IsActive = feature.IsActive,
            DisplayOrder = feature.DisplayOrder
        };
    }
}
