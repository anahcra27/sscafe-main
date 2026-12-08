using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Application.DTOs
{

   
    public class HeroBannerDTO
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Subtitle { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string ButtonText { get; set; } = string.Empty;

        public string ButtonLink { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }
    }

}
