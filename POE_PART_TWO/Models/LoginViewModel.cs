using System.ComponentModel.DataAnnotations;

namespace POE_PART_TWO.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string Role { get; set; } // we still need this for the dropdown (not used for auth anymore)
    }
}
