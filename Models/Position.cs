using System.ComponentModel.DataAnnotations;

namespace FinalExam.Models
{
    public class Position:BaseEntity
    {
        [Required]
        [MaxLength(50, ErrorMessage = "Name must be less than 50 characters!"),
        MinLength(2, ErrorMessage = "Name must be at least 2 characters!")]
        public string Name { get; set; }
        public List<Member> Member { get; set; }
    }
}
