using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Domain.Entities
{

    
        public class MenuCategory
        {
            public int Id { get; set; }

            public string Name { get; set; } = string.Empty;

            public string? Description { get; set; }

            public int DisplayOrder { get; set; }

            public bool IsActive { get; set; } = true;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            // One category can have multiple menu items
            public ICollection<MenuItem> MenuItems { get; set; }
                = new List<MenuItem>();
        }
    }


