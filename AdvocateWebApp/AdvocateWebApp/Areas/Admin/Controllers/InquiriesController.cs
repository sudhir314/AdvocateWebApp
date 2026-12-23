using AdvocateWebApp.DataAccess.Data;
using AdvocateWebApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvocateWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class InquiriesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public InquiriesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new AdminInquiriesViewModel
            {
                ContactInquiries = await _db.ContactInquiries
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync(),

                VoiceInquiries = await _db.VoiceInquiries
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .Select(v => new VoiceInquirySummaryDto
                    {
                        Id = v.Id,
                        CallerName = v.CallerName,
                        CallerPhone = v.CallerPhone,
                        FileName = v.FileName,
                        ContentType = v.ContentType,
                        AudioSizeBytes = v.AudioData.LongLength,
                        CreatedAt = v.CreatedAt
                    })
                    .ToListAsync()
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> PlayVoice(int id)
        {
            var voice = await _db.VoiceInquiries
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);

            if (voice == null)
            {
                return NotFound();
            }

            return File(voice.AudioData, voice.ContentType, enableRangeProcessing: true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var inquiry = await _db.ContactInquiries.FindAsync(id);
            if (inquiry != null)
            {
                _db.ContactInquiries.Remove(inquiry);
                await _db.SaveChangesAsync();
                TempData["AdminSuccess"] = "Contact inquiry deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVoice(int id)
        {
            var voice = await _db.VoiceInquiries.FindAsync(id);
            if (voice != null)
            {
                _db.VoiceInquiries.Remove(voice);
                await _db.SaveChangesAsync();
                TempData["AdminSuccess"] = "Voice inquiry deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}