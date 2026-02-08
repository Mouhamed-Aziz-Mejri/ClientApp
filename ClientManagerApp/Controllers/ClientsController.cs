using ClientManagerApp.Models;
using ClientManagerApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClientManagerApp.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly ClientService _clientService;

        public ClientsController(ClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Client>>> GetAll()
        {
            var clients = await _clientService.GetAllClientsAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Client>> GetById(string id)
        {
            var client = await _clientService.GetClientByIdAsync(id);
            
            if (client == null)
            {
                return NotFound(new { message = "Client not found" });
            }
            
            return Ok(client);
        }

        [HttpPost]
        public async Task<ActionResult<Client>> Create([FromBody] Client client)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _clientService.AddClientAsync(client);
            return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] Client client)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingClient = await _clientService.GetClientByIdAsync(id);
            
            if (existingClient == null)
            {
                return NotFound(new { message = "Client not found" });
            }

            client.Id = id;
            await _clientService.UpdateClientAsync(client);
            
            return Ok(new { message = "Client updated successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var client = await _clientService.GetClientByIdAsync(id);
            
            if (client == null)
            {
                return NotFound(new { message = "Client not found" });
            }

            await _clientService.DeleteClientAsync(id);
            
            return Ok(new { message = "Client deleted successfully" });
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<Client>>> Search(
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? priority = "All")
        {
            var clients = await _clientService.SearchClientsAsync(
                searchTerm ?? "",
                priority ?? "All");
            
            return Ok(clients);
        }
    }
}
