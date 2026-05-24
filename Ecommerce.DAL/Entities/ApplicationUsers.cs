using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecommerce.DAL.Entities
{


    public class ApplicationUser : IdentityUser
    {
          public string? Address { get; set; }

        [MaxLength(130)]
        public override string? UserName { get => base.UserName; set => base.UserName = value; }
        public Cart Cart { get; set; }


        public ICollection<Order> Orders { get;  set; } = new List<Order>();
    }





    }
