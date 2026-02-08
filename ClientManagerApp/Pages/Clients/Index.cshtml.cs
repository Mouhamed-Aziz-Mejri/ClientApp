using ClientManagerApp.Models;
using ClientManagerApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ClientManagerApp.Pages.Clients
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ClientService _clientService;

        public IndexModel(ClientService clientService)
        {
            _clientService = clientService;
        }

        public IList<Client> Clients { get; set; } = new List<Client>();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string PriorityFilter { get; set; } = "All";

        public async Task OnGetAsync()
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Clients = await _clientService.SearchClientsAsync(SearchTerm, PriorityFilter, adminId);
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            await _clientService.DeleteClientAsync(id);
            return RedirectToPage();
        }
    }
}
