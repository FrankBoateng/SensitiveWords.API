using System.ComponentModel.DataAnnotations;

namespace SensitiveWords.API.Models
{
    public class SensitiveWord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string Word { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public DateTime DateModified { get; set; } = DateTime.UtcNow;
    }
}
