using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ecommerce.BLL.Dtos
{
    public class AddUserDto
    {

        [Required]
        public string UserName { get; set; }
       


        [Required]
        [EmailAddress]
        public string email { get; set; }


        public string Gender { get; set; }

        public string? Address { get; set; }
        public string? phonenumber { get; set; }
    }
}
