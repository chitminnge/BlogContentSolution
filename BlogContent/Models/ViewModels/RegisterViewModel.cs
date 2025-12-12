using System.ComponentModel.DataAnnotations;

namespace BlogContent.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="Email is Required Failed")]
        [EmailAddress(ErrorMessage ="Email must be in proper format")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Password is Required Failed")]
        [DataType(DataType.Password)]
        [MinLength(6,ErrorMessage ="Password must be at least 6 characters")]
        public string Password { get; set; }
        [Compare("Password",ErrorMessage="Password must match the ConfirmPassword")]
        public string ConfirmPassword { get; set; }

    }
}
