using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Linq;

namespace AdvocateWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChatController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public ChatController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetBotResponse(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new { reply = "Please enter a valid legal query." });
            }

            string userQuery = message.ToLower().Trim();

            // Explicitly handles pathing to find D:\AdvocateWebApp\AdvocateWebApp\Data\LegalKnowledge safely
            string parentPath = Directory.GetParent(_env.ContentRootPath)?.FullName ?? _env.ContentRootPath;
            string folderPath = Path.Combine(parentPath, "Data", "LegalKnowledge");

            string matchedReply = "I am not finding a direct legal record for that query in our database. Please check our Practice Areas or register for a direct advocate consultation.";

            if (Directory.Exists(folderPath))
            {
                string targetFileName = "";

                if (userQuery.Contains("bail") || userQuery.Contains("arrest") || userQuery.Contains("crpc"))
                {
                    targetFileName = "bail.txt";
                }
                else if (userQuery.Contains("writ") || userQuery.Contains("article") || userQuery.Contains("pil") || userQuery.Contains("constitution"))
                {
                    targetFileName = "writ.txt";
                }
                else if (userQuery.Contains("family") || userQuery.Contains("divorce") || userQuery.Contains("maintenance") || userQuery.Contains("custody") || userQuery.Contains("marriage"))
                {
                    targetFileName = "family.txt";
                }

                if (!string.IsNullOrEmpty(targetFileName))
                {
                    string filePath = Path.Combine(folderPath, targetFileName);
                    if (System.IO.File.Exists(filePath))
                    {
                        matchedReply = System.IO.File.ReadAllText(filePath);
                    }
                }
                else
                {
                    var textFiles = Directory.GetFiles(folderPath, "*.txt");
                    foreach (var file in textFiles)
                    {
                        string content = System.IO.File.ReadAllText(file);
                        if (userQuery.Split(' ').Any(word => word.Length > 2 && content.Contains(word, System.StringComparison.OrdinalIgnoreCase)))
                        {
                            matchedReply = content;
                            break;
                        }
                    }
                }
            }

            return Json(new { reply = matchedReply });
        }
    }
}