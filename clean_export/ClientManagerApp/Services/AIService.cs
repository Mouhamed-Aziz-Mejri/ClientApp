using ClientManagerApp.Models;
using OpenAI.Chat;
using OpenAI;
using System.ClientModel;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System;
using System.IO;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.Text;

namespace ClientManagerApp.Services
{
    public class AIService
    {
        private readonly ChatClient _chatClient;
        private readonly IConfiguration _configuration;
        private readonly string _model;

        public AIService(IConfiguration configuration)
        {
            _configuration = configuration;
            
            string apiKey = configuration["AI:ApiKey"] ?? Environment.GetEnvironmentVariable("AI_API_KEY") ?? "";
            string baseUrl = configuration["AI:BaseUrl"] ?? "https://api.groq.com/openai/v1";
            _model = configuration["AI:Model"] ?? "llama-3.3-70b-versatile";

            OpenAIClientOptions options = new OpenAIClientOptions
            {
                Endpoint = new Uri(baseUrl)
            };
            
            var client = new OpenAIClient(new ApiKeyCredential(apiKey), options);
            _chatClient = client.GetChatClient(_model);
        }

        public async Task<(string Priority, string Summary, string Keywords)> AnalyzeClientNotesAsync(string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
            {
                return ("Low", "No notes provided for analysis.", string.Empty);
            }

            var messages = new ChatMessage[]
            {
                new SystemChatMessage("You are an expert AI assistant for a CRM system. Analyze the client notes and provide a JSON response with: 'priority' (High, Medium, or Low), 'summary' (concise 1-2 sentences), and 'keywords' (comma-separated list of 5-8 skills/terms)."),
                new UserChatMessage($"Analyze this content and return ONLY a JSON object:\n\n{notes}")
            };

            try
            {
                var response = await _chatClient.CompleteChatAsync(messages);
                var content = response.Value.Content[0].Text;

                if (content.Contains("```json"))
                {
                    content = content.Split("```json")[1].Split("```")[0].Trim();
                }
                else if (content.Contains("```"))
                {
                    content = content.Split("```")[1].Split("```")[0].Trim();
                }

                using (JsonDocument document = JsonDocument.Parse(content))
                {
                    var root = document.RootElement;
                    var priority = root.TryGetProperty("priority", out var p) ? p.GetString() ?? "Low" : "Low";
                    var summary = root.TryGetProperty("summary", out var s) ? s.GetString() ?? "" : "";
                    var keywords = root.TryGetProperty("keywords", out var k) ? k.GetString() ?? "" : "";

                    if (priority != "High" && priority != "Medium" && priority != "Low")
                        priority = "Low";

                    return (priority, summary, keywords);
                }
            }
            catch (System.ClientModel.ClientResultException ex) when (ex.Status == 429)
            {
                throw new Exception("AI API quota exceeded or rate limited. If using Groq, please wait a moment or check your free tier limits.");
            }
            catch (Exception ex)
            {
                throw new Exception($"AI analysis failed: {ex.Message}. Ensure your API key is correct and the provider is accessible.");
            }
        }

        public string ExtractTextFromPdf(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("PDF file not found.", filePath);
            }

            StringBuilder text = new StringBuilder();
            using (PdfReader reader = new PdfReader(filePath))
            using (PdfDocument pdfDoc = new PdfDocument(reader))
            {
                for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                {
                    ITextExtractionStrategy strategy = new SimpleTextExtractionStrategy();
                    string pageText = PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i), strategy);
                    text.Append(pageText);
                }
            }
            return text.ToString();
        }
    }
}
