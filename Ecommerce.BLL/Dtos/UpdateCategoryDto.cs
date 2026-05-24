using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ecommerce.BLL.Dtos
{
    public class UpdateCategoryDto
    {
        [Required]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public string ImageUrl { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
