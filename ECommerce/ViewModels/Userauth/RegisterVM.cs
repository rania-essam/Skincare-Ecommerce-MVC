using System.ComponentModel.DataAnnotations;

namespace ECommerce.PL.ViewModels.Userauth
{
    public class RegisterVM
    {

       
        public string? FullName { get; set; }
        [Required(ErrorMessage = "Please enter email."), EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter password.")]
        [StringLength(40,MinimumLength =8 , ErrorMessage ="The {0} must be at {2} and at max {1}  characters long .")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword" , ErrorMessage ="Password does not match ")]
        public string Password { get; set; }


        [Required(ErrorMessage ="Confirm Password is Required ")]
        [DataType(DataType.Password)]
        [Display(Name ="Password")]
        public string ConfirmPassword { get; set; }


    }
}
