using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Domain.Entities
{

    
        public class MenuItem
        {
            public int Id { get; set; }

            public int CategoryId { get; set; }

            public string Name { get; set; } = string.Empty;

            public string? Description { get; set; }

            public decimal Price { get; set; }

            public string? ImageUrl { get; set; }

            public bool IsAvailable { get; set; } = true;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? UpdatedAt { get; set; }

            // Navigation property
            public MenuCategory? MenuCategory { get; set; }
        }
    }


