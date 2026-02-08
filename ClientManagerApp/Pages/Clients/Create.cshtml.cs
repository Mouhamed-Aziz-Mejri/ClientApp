using ClientManagerApp.Models;
using ClientManagerApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClientManagerApp.Pages.Clients
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ClientService _clientService;
        private readonly AIService _aiService;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(ClientService clientService, AIService aiService, IWebHostEnvironment environment)
        {
            _clientService = clientService;
            _aiService = aiService;
            _environment = environment;
        }

        [BindProperty]
        public Client Client { get; set; } = new Client();

        [BindProperty]
        public IFormFile? CvUpload { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (CvUpload != null && CvUpload.Length > 0)
            {
                if (Path.GetExtension(CvUpload.FileName).ToLower() == ".pdf")
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + CvUpload.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await CvUpload.CopyToAsync(fileStream);
                    }

                    Client.CvFileName = CvUpload.FileName;
                    Client.CvFilePath = "/uploads/" + uniqueFileName;

                    try
                    {
                        string extractedText = _aiService.ExtractTextFromPdf(filePath);
                        if (!string.IsNullOrWhiteSpace(extractedText))
                        {
                            Client.Notes = (Client.Notes ?? "") + "\n\n--- Extracted from CV ---\n" + extractedText;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            Client.Priority = "Low";
            Client.Summary = string.Empty;
            Client.Keywords = string.Empty;
            Client.AdminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            await _clientService.AddClientAsync(Client);

            return RedirectToPage("./Index");
        }
    }
}
