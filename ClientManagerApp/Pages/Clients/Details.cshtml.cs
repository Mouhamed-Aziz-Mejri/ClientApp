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
    public class DetailsModel : PageModel
    {
        private readonly ClientService _clientService;

        public DetailsModel(ClientService clientService)
        {
            _clientService = clientService;
        }

        public Client Client { get; set; } = default!;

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
    }
}
