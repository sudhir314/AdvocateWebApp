using AdvocateWebApp.DataAccess.Data;
using AdvocateWebApp.Models;
using AdvocateWebApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AdvocateWebApp.Areas.Client.Controllers
{
    [Area("Client")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult OurKeyPracticeAreas()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadVoiceInquiry(IFormFile? audioFile, string? callerName, string? callerPhone)
        {
            string name = callerName?.Trim() ?? string.Empty;
            string phone = callerPhone?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            {
                return BadRequest(new { message = "Please enter your full name before sending the audio." });
            }

            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10)
            {
                return BadRequest(new { message = "Please enter a valid 10-digit mobile number." });
            }

            if (audioFile == null || audioFile.Length == 0)
            {
                return BadRequest(new { message = "Please record an audio message before submitting." });
            }

            if (audioFile.Length > 15 * 1024 * 1024)
            {
                return BadRequest(new { message = "Audio file must be 15 MB or smaller." });
            }

            using var memoryStream = new MemoryStream();
            await audioFile.CopyToAsync(memoryStream);

            string safeFileName = Path.GetFileName(audioFile.FileName);
            if (string.IsNullOrWhiteSpace(safeFileName))
            {
                safeFileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.webm";
            }

            var voiceInquiry = new VoiceInquiry
            {
                CallerName = name,
                CallerPhone = phone,
                FileName = safeFileName,
                ContentType = string.IsNullOrWhiteSpace(audioFile.ContentType) ? "audio/webm" : audioFile.ContentType,
                AudioData = memoryStream.ToArray(),
                CreatedAt = DateTime.UtcNow
            };

            _db.VoiceInquiries.Add(voiceInquiry);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Your voice inquiry has been submitted to the chambers. Our legal desk will contact you shortly."
            });
        }

        [HttpGet]
        public async Task<IActionResult> PlayVoiceInquiry(int id)
        {
            var voiceInquiry = await _db.VoiceInquiries.FindAsync(id);
            if (voiceInquiry == null)
            {
                return NotFound();
            }

            return File(voiceInquiry.AudioData, voiceInquiry.ContentType, voiceInquiry.FileName);
        }

        [HttpGet]
        public IActionResult ContactForm()
        {
            return View(new ContactInquiry());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactForm(ContactInquiry model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.CreatedAt = DateTime.UtcNow;
            _db.ContactInquiries.Add(model);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your message has been received. Our team will get back to you shortly.";

            return RedirectToAction(nameof(ContactForm));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}