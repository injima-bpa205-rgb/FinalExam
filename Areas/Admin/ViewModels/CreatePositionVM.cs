using System.ComponentModel.DataAnnotations;

namespace FinalExam.Areas.Admin.ViewModels
{
    public class CreatePositionVM
    {
        [Required]
        [MaxLength(50,ErrorMessage="Name must be less than 50 characters!")]
        public string Name { get; set; }
    }
}
