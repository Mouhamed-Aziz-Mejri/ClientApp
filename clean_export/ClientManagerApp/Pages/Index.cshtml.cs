using ClientManagerApp.Models;
using ClientManagerApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClientManagerApp.Pages
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ClientService _clientService;

        public IndexModel(ClientService clientService)
        {
            _clientService = clientService;
        }

        public int TotalClients { get; set; }
        public int HighPriorityClients { get; set; }
        public int MediumPriorityClients { get; set; }
        public int LowPriorityClients { get; set; }
        public Dictionary<string, int> CompanyClientCounts { get; set; } = new();

        public async Task OnGetAsync()
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var allClients = await _clientService.GetAllClientsAsync(adminId ?? "");
            TotalClients = allClients.Count;

            HighPriorityClients = allClients.Count(c => c.Priority == "High");
            MediumPriorityClients = allClients.Count(c => c.Priority == "Medium");
            LowPriorityClients = allClients.Count(c => c.Priority == "Low");

            CompanyClientCounts = allClients
                .Where(c => !string.IsNullOrWhiteSpace(c.Company))
                .GroupBy(c => c.Company)
                .ToDictionary(g => g.Key ?? "", g => g.Count());
        }
    }
}
