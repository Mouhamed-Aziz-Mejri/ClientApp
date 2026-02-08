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
    public class EditModel : PageModel
    {
        private readonly ClientService _clientService;
        private readonly AIService _aiService;
        private readonly IWebHostEnvironment _environment;

        public EditModel(ClientService clientService, AIService aiService, IWebHostEnvironment environment)
        {
            _clientService = clientService;
            _aiService = aiService;
            _environment = environment;
        }

        [BindProperty]
        public Client Client { get; set; } = default!;

        [BindProperty]
        public IFormFile? CvUpload { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var client = await _clientService.GetClientByIdAsync(id, adminId);

            if (client == null)
            {
                return NotFound();
            }
            Client = client;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var existingClient = await _clientService.GetClientByIdAsync(Client.Id ?? "", adminId ?? "");
                if (existingClient == null)
                {
                    return NotFound();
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

                        existingClient.CvFileName = CvUpload.FileName;
                        existingClient.CvFilePath = "/uploads/" + uniqueFileName;

                        try
                        {
                            string extractedText = _aiService.ExtractTextFromPdf(filePath);
                            if (!string.IsNullOrWhiteSpace(extractedText))
                            {
                                existingClient.Notes = (Client.Notes ?? "") + "\n\n--- Extracted from CV ---\n" + extractedText;
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
                else
                {
                    existingClient.Notes = Client.Notes;
                }

                existingClient.Name = Client.Name;
                existingClient.Email = Client.Email;
                existingClient.Phone = Client.Phone;
                existingClient.Company = Client.Company;

                await _clientService.UpdateClientAsync(existingClient);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Update failed: {ex.Message}");
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
