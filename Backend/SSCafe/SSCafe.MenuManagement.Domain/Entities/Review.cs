
namespace SSCafe.MenuManagement.Domain.Entities;

public class Review
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerImageUrl { get; set; } = string.Empty;

    public string ReviewText { get; set; } = string.Empty;

    public int Rating { get; set; }

    public bool IsApproved { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
