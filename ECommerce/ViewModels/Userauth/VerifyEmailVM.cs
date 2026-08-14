using System.ComponentModel.DataAnnotations;

namespace ECommerce.PL.ViewModels.Userauth
{
    public class VerifyEmailVM
    {
        [Required(ErrorMessage ="Email is required .")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
