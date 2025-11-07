using System.ComponentModel.DataAnnotations;

namespace Demo_Web_API.Models.DTOs
{
    public class UpdateEmailDto
    {
        [Required]
        public int Id { get; set; }

        [Required, EmailAddress]
        public string NewEmail { get; set; } = string.Empty;
    }
}
