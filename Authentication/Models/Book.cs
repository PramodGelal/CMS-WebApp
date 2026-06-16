using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Publication { get; set; }

        [Required]
        public decimal? Price { get; set; }
        public List<Subject>? Subjects { get; set; } = new List<Subject>();
    }
}