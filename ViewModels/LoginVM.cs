using System.ComponentModel.DataAnnotations;

namespace FinalExam.ViewModels
{
    public class LoginVM
    {
        [Required]
        [DataType(DataType.EmailAddress, ErrorMessage = "Email must be a valid email address!")]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password, ErrorMessage = "Password must be a valid password!")]
        public string Password { get; set; }

    }
}
