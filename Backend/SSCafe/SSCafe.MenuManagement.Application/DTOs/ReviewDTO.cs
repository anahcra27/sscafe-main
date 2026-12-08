using System;
using System.Collections.Generic;
using System.Text;

namespace SSCafe.MenuManagement.Application.DTOs
{

    public class ReviewDTO
    {
        public int Id { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerImageUrl { get; set; } = string.Empty;

        public string ReviewText { get; set; } = string.Empty;

        public int Rating { get; set; }

        public bool IsApproved { get; set; }

        public bool IsActive { get; set; } = true;
    }

}
