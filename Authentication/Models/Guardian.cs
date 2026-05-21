using System.ComponentModel.DataAnnotations;

namespace Authentication.Models
{
    public class Guardian

    {
        [Key]
        public int Id { get; set; }
        public required string  Name { get; set; }
        [Required(ErrorMessage = "Phone number is required")]

        [RegularExpression(@"^(\+977)?[9]\d{9}$",
      ErrorMessage = "Invalid phone number format")]
        public required string Pnone { get; set; }

        public string? Relation { get; set; }
    }
}
