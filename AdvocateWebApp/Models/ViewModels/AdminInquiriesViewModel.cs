namespace AdvocateWebApp.Models.ViewModels
{
    public class AdminInquiriesViewModel
    {
        public List<ContactInquiry> ContactInquiries { get; set; } = new();
        public List<VoiceInquirySummaryDto> VoiceInquiries { get; set; } = new();
    }

    public class VoiceInquirySummaryDto
    {
        public int Id { get; set; }
        public string? CallerName { get; set; }
        public string? CallerPhone { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "audio/webm";
        public long AudioSizeBytes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}