using AdvocateWebApp.DataAccess.Data;
using AdvocateWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AdvocateWebApp.Areas.Client.Controllers
{
    [Area("Client")]
    [Route("Client/[controller]/[action]")]
    public class NavController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        private const string AllActiveServicesCacheKey = "practice_areas_all_active";

        public NavController(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpGet]
        [Route("/Client/Nav/PracticeArea/{slug?}")]
        public async Task<IActionResult> PracticeArea(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                slug = "anticipatory-bail";
            }

            var sidebarServices = await _cache.GetOrCreateAsync(AllActiveServicesCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

                return await _context.PracticeAreaServices
                    .AsNoTracking()
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.CategoryName)
                    .ThenBy(s => s.DisplayOrder)
                    .Select(s => new PracticeAreaService
                    {
                        Id = s.Id,
                        Slug = s.Slug,
                        Title = s.Title,
                        CategoryName = s.CategoryName,
                        DisplayOrder = s.DisplayOrder
                    })
                    .ToListAsync();
            });

            string serviceCacheKey = $"practice_area_slug_{slug.ToLowerInvariant()}";
            var service = await _cache.GetOrCreateAsync(serviceCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

                return await _context.PracticeAreaServices
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Slug == slug && s.IsActive);
            });

            if (service == null)
            {
                _cache.Remove(serviceCacheKey);
                return NotFound();
            }

            ViewBag.AllServices = sidebarServices;
            return View(service);
        }
    }
}