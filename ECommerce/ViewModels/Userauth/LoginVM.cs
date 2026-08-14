using System.ComponentModel.DataAnnotations;

namespace ECommerce.PL.ViewModels.Userauth
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Please enter email."), EmailAddress]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please enter password.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Display(Name ="RememberMe ? ")]
        public bool RememberMe { get; set; }

    }
}
