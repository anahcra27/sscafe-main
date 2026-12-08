
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.RepositoryInterfaces;

public interface IReviewRepository
{
    Task<List<Review>> GetAllAsync();

    Task<Review?> GetByIdAsync(int id);

    Task<List<Review>> GetApprovedReviewsAsync();

    Task<Review> AddAsync(Review review);

    Task<Review> UpdateAsync(Review review);

    Task<bool> DeleteAsync(int id);
}
