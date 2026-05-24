using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ecommerce.BLL.Dtos
{
    public class GetCategoryDto
    {
     
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;


        public string? Description { get; set; }

    

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

       

    }
}
