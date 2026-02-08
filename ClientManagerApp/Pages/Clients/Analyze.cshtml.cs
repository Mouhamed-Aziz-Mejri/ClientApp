using ClientManagerApp.Models;
using ClientManagerApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClientManagerApp.Pages.Clients
{
    [Authorize]
    public class AnalyzeModel : PageModel
    {
        private readonly ClientService _clientService;
        private readonly AIService _aiService;

        public AnalyzeModel(ClientService clientService, AIService aiService)
        {
            _clientService = clientService;
            _aiService = aiService;
        }

        [BindProperty]
        public Client Client { get; set; } = default!;

        [TempData]
        public string? StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Client = await _clientService.GetClientByIdAsync(id, adminId);

            if (Client == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAnalyzeAsync()
        {
            Console.WriteLine($"=== AI Analysis Started ===");
            Console.WriteLine($"Client ID from form: {Client.Id}");
            
            if (string.IsNullOrEmpty(Client.Id))
            {
                Console.WriteLine("ERROR: Client ID is null or empty");
                return NotFound();
            }

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existingClient = await _clientService.GetClientByIdAsync(Client.Id, adminId ?? "");

            if (existingClient == null)
            {
                Console.WriteLine($"ERROR: Client not found with ID: {Client.Id}");
                return NotFound();
            }

            Console.WriteLine($"Client found: {existingClient.Name}");
            Console.WriteLine($"Notes length: {existingClient.Notes?.Length ?? 0}");

            if (string.IsNullOrWhiteSpace(existingClient.Notes))
            {
                Console.WriteLine("ERROR: Client notes are empty");
                StatusMessage = "Error: Client notes/CV content is empty. Cannot perform AI analysis.";
                return RedirectToPage(new { id = existingClient.Id });
            }

            try
            {
                Console.WriteLine("Calling AI service...");
                var (priority, summary, keywords) = await _aiService.AnalyzeClientNotesAsync(existingClient.Notes);

                Console.WriteLine($"AI Response - Priority: {priority}, Summary length: {summary?.Length ?? 0}, Keywords: {keywords}");

                existingClient.Priority = priority;
                existingClient.Summary = summary;
                existingClient.Keywords = keywords;

                await _clientService.UpdateClientAsync(existingClient);

                Console.WriteLine("Client updated successfully");
                StatusMessage = "Success: AI analysis complete and client record updated.";
            }
            catch (System.Exception ex)
            {
                Console.WriteLine($"ERROR during AI analysis: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                StatusMessage = $"Error: AI analysis failed. Details: {ex.Message}";
            }

            return RedirectToPage(new { id = existingClient.Id });
        }
    }
}
