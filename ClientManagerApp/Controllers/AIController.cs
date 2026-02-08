using ClientManagerApp.Models;
using ClientManagerApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientManagerApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AIController : ControllerBase
    {
        private readonly AIService _aiService;
        private readonly ClientService _clientService;

        public AIController(AIService aiService, ClientService clientService)
        {
            _aiService = aiService;
            _clientService = clientService;
        }

        [HttpPost("analyze/{clientId}")]
        public async Task<IActionResult> AnalyzeClient(string clientId)
        {
            var client = await _clientService.GetClientByIdAsync(clientId);
            
            if (client == null)
            {
                return NotFound(new { message = "Client not found" });
            }

            if (string.IsNullOrWhiteSpace(client.Notes))
            {
                return BadRequest(new { message = "Client notes are empty. Cannot perform analysis." });
            }

            try
            {
                var (priority, summary, keywords) = await _aiService.AnalyzeClientNotesAsync(client.Notes);

                client.Priority = priority;
                client.Summary = summary;
                client.Keywords = keywords;

                await _clientService.UpdateClientAsync(client);

                return Ok(new
                {
                    message = "Analysis completed successfully",
                    data = new
                    {
                        priority,
                        summary,
                        keywords
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"AI analysis failed: {ex.Message}" });
            }
        }

        [HttpPost("extract-pdf")]
        public async Task<IActionResult> ExtractPdfText([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded" });
            }

            if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Only PDF files are supported" });
            }

            try
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, Guid.NewGuid().ToString() + ".pdf");

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var extractedText = _aiService.ExtractTextFromPdf(filePath);

                System.IO.File.Delete(filePath);

                return Ok(new { text = extractedText });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"PDF extraction failed: {ex.Message}" });
            }
        }
    }
}
