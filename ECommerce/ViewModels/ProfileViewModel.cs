using System.ComponentModel.DataAnnotations;

namespace ECommerce.PL.ViewModels
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        public string FullName { get; set; }

        public string Email { get; set; }  

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public string? ExistingProfileImageUrl { get; set; }

        public IFormFile? ProfileImage { get; set; }


    }
}
