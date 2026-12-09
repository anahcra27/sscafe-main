
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services;

public class ReviewService
{
    private readonly IReviewRepository _repository;

    public ReviewService(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ReviewDTO>> GetAllAsync()
    {
        var reviews = await _repository.GetAllAsync();
        return reviews.Select(MapToDTO).ToList();
    }

    public async Task<List<ReviewDTO>> GetApprovedReviewsAsync()
    {
        var reviews = await _repository.GetApprovedReviewsAsync();
        return reviews.Select(MapToDTO).ToList();
    }

    public async Task<ReviewDTO?> GetByIdAsync(int id)
    {
        var review = await _repository.GetByIdAsync(id);
        return review == null ? null : MapToDTO(review);
    }

    public async Task<ReviewDTO> AddAsync(ReviewDTO dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5.");

        var review = new Review
        {
            CustomerName = dto.CustomerName,
            CustomerImageUrl = dto.CustomerImageUrl,
            ReviewText = dto.ReviewText,
            Rating = dto.Rating,
            IsApproved = false,
            IsActive = true
        };

        var result = await _repository.AddAsync(review);
        return MapToDTO(result);
    }

    public async Task<ReviewDTO?> UpdateAsync(int id, ReviewDTO dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5.");

        var review = await _repository.GetByIdAsync(id);

        if (review == null)
            return null;

        review.CustomerName = dto.CustomerName;
        review.CustomerImageUrl = dto.CustomerImageUrl;
        review.ReviewText = dto.ReviewText;
        review.Rating = dto.Rating;
        review.IsApproved = dto.IsApproved;
        review.IsActive = dto.IsActive;

        var result = await _repository.UpdateAsync(review);
        return MapToDTO(result);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return _repository.DeleteAsync(id);
    }

    private static ReviewDTO MapToDTO(Review review)
    {
        return new ReviewDTO
        {
            Id = review.Id,
            CustomerName = review.CustomerName,
            CustomerImageUrl = review.CustomerImageUrl,
            ReviewText = review.ReviewText,
            Rating = review.Rating,
            IsApproved = review.IsApproved,
            IsActive = review.IsActive
        };
    }
}
