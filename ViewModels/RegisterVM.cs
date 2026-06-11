using System.ComponentModel.DataAnnotations;

namespace FinalExam.ViewModels
{
    public class RegisterVM
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Name must be less than 50 characters!"),
        MinLength(2, ErrorMessage = "Name must be at least 2 characters!")]
        public string Name { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Name must be less than 50 characters!"),
        MinLength(2, ErrorMessage = "Name must be at least 2 characters!")]
        public string Surname { get; set; }
        [Required]
        [ DataType(DataType.EmailAddress,ErrorMessage = "Email must be a valid email address!")]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password, ErrorMessage = "Password must be a valid password!")]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password, ErrorMessage = "Confirm Password must be a valid password!")]
        [Compare("Password", ErrorMessage = "Confirm Password must match Password!")]
        public string ConfirmPassword { get; set; }
    }
}
