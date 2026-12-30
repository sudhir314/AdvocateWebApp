using AdvocateWebApp.DataAccess.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvocateWebApp.Areas.Client.Controllers
{
    [Area("Client")]
    public class VisitStatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitStatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> TrackToday()
        {
            // IST (India Standard Time) ke hisab se aaj ki date
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var today = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone).Date;

            // Har page load / link open par directly +1 (no cookie check)
            await _context.Database.ExecuteSqlInterpolatedAsync($@"
                IF EXISTS (SELECT 1 FROM [dbo].[DailySiteVisits] WHERE [VisitDate] = {today})
                    UPDATE [dbo].[DailySiteVisits]
                    SET [TotalVisits] = [TotalVisits] + 1, [UpdatedAt] = SYSUTCDATETIME()
                    WHERE [VisitDate] = {today};
                ELSE
                    INSERT INTO [dbo].[DailySiteVisits] ([VisitDate], [TotalVisits])
                    VALUES ({today}, 1);");

            var count = await _context.Database
                .SqlQuery<int>($"SELECT [TotalVisits] AS [Value] FROM [dbo].[DailySiteVisits] WHERE [VisitDate] = {today}")
                .FirstOrDefaultAsync();

            return Json(new { todayCount = count });
        }
    }
}