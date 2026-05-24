using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Ecommerce.BLL.Dtos.UserDTOs
{
    public class GetUserDTO
    {
        public string id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public string Address { get; set; }

        public string? Gender { get; set; }
        
    }

    
}
