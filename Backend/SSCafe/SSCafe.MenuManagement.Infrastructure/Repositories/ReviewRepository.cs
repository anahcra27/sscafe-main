
using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.RepositoryInterfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly MenuManagementDbContext _context;

    public ReviewRepository(MenuManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<Review>> GetAllAsync()
    {
        return await _context.Reviews
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _context.Reviews.FindAsync(id);
    }

    public async Task<List<Review>> GetApprovedReviewsAsync()
    {
        return await _context.Reviews
            .Where(x => x.IsApproved && x.IsActive)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<Review> AddAsync(Review review)
    {
        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();

        return review;
    }

    public async Task<Review> UpdateAsync(Review review)
    {
        review.UpdatedAt = DateTime.UtcNow;

        _context.Reviews.Update(review);
        await _context.SaveChangesAsync();

        return review;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var review = await GetByIdAsync(id);

        if (review == null)
            return false;

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return true;
    }
}
