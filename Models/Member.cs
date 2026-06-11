using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalExam.Models
{
    public class Member : BaseEntity
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Name must be less than 50 characters!"),
        MinLength(2, ErrorMessage = "Name must be at least 2 characters!")]
        public string Name { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Surname must be less than 50 characters!"),
         MinLength(2, ErrorMessage = "Surname must be at least 2 characters!")]
        public string Surname { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "Description must be less than 50 characters!"),
        MinLength(2, ErrorMessage = "Description must be at least 2 characters!")]
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile Image { get; set; }
        public Position? Position { get; set; }
        public int PositionId { get;  set; }
    }
}
