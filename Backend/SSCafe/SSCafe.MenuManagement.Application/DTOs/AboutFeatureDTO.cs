using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Application.DTOs
{

    public class AboutFeatureDTO
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }
    }

}
