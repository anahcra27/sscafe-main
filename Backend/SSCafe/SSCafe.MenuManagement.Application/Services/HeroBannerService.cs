
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services;

public class HeroBannerService
{
    private readonly IHeroBannerRepository _repository;

    public HeroBannerService(IHeroBannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<HeroBannerDTO>> GetAllAsync()
    {
        var banners = await _repository.GetAllAsync();
        return banners.Select(MapToDTO).ToList();
    }

    public async Task<List<HeroBannerDTO>> GetActiveBannersAsync()
    {
        var banners = await _repository.GetActiveBannersAsync();
        return banners.Select(MapToDTO).ToList();
    }

    public async Task<HeroBannerDTO?> GetByIdAsync(int id)
    {
        var banner = await _repository.GetByIdAsync(id);
        return banner == null ? null : MapToDTO(banner);
    }

    public async Task<HeroBannerDTO> AddAsync(HeroBannerDTO dto)
    {
        var banner = new HeroBanner
        {
            Title = dto.Title,
            Subtitle = dto.Subtitle,
            ImageUrl = dto.ImageUrl,
            ButtonText = dto.ButtonText,
            ButtonLink = dto.ButtonLink,
            IsActive = dto.IsActive,
            DisplayOrder = dto.DisplayOrder
        };

        var result = await _repository.AddAsync(banner);
        return MapToDTO(result);
    }

    public async Task<HeroBannerDTO?> UpdateAsync(int id, HeroBannerDTO dto)
    {
        var banner = await _repository.GetByIdAsync(id);

        if (banner == null)
            return null;

        banner.Title = dto.Title;
        banner.Subtitle = dto.Subtitle;
        banner.ImageUrl = dto.ImageUrl;
        banner.ButtonText = dto.ButtonText;
        banner.ButtonLink = dto.ButtonLink;
        banner.IsActive = dto.IsActive;
        banner.DisplayOrder = dto.DisplayOrder;

        var result = await _repository.UpdateAsync(banner);
        return MapToDTO(result);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }

    private static HeroBannerDTO MapToDTO(HeroBanner banner)
    {
        return new HeroBannerDTO
        {
            Id = banner.Id,
            Title = banner.Title,
            Subtitle = banner.Subtitle,
            ImageUrl = banner.ImageUrl,
            ButtonText = banner.ButtonText,
            ButtonLink = banner.ButtonLink,
            IsActive = banner.IsActive,
            DisplayOrder = banner.DisplayOrder
        };
    }
}
