using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(1, 12)]
        public int Grade { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }
}
