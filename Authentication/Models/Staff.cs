using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Staff
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public string? Role { get; set; }
    }
}
