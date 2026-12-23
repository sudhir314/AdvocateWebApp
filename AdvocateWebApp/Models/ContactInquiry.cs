using System.ComponentModel.DataAnnotations;

namespace AdvocateWebApp.Models
{
    public class ContactInquiry
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [Display(Name = "Full Name")]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone Number")]
        [StringLength(25)]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject is required.")]
        [Display(Name = "Matter / Subject")]
        [StringLength(180)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide brief details of your inquiry.")]
        [Display(Name = "Case Details / Message")]
        [StringLength(2500)]
        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}