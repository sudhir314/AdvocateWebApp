using System.ComponentModel.DataAnnotations;

namespace AdvocateWebApp.Models
{
    public class VoiceInquiry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 120 characters.")]
        public string CallerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required.")]
        [StringLength(15, MinimumLength = 10, ErrorMessage = "Enter a valid mobile number.")]
        [RegularExpression(@"^[0-9+\-\s]{10,15}$", ErrorMessage = "Enter a valid mobile number.")]
        public string CallerPhone { get; set; } = string.Empty;

        [Required]
        public string FileName { get; set; } = string.Empty;

        [Required]
        public string ContentType { get; set; } = "audio/webm";

        [Required]
        public byte[] AudioData { get; set; } = Array.Empty<byte>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}