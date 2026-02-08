using ClientManagerApp.Data;
using ClientManagerApp.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ClientManagerApp.Services
{
    public class ClientService
    {
        private readonly MongoDbContext _context;

        public ClientService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            return await _context.Clients.Find(FilterDefinition<Client>.Empty).ToListAsync();
        }

        public async Task<List<Client>> GetAllClientsAsync(string adminId)
        {
            return await _context.Clients.Find(c => c.AdminId == adminId).ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(string id)
        {
            return await _context.Clients.Find(c => c.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Client?> GetClientByIdAsync(string id, string adminId)
        {
            return await _context.Clients.Find(c => c.Id == id && c.AdminId == adminId).FirstOrDefaultAsync();
        }

        public async Task AddClientAsync(Client client)
        {
            await _context.Clients.InsertOneAsync(client);
        }

        public async Task UpdateClientAsync(Client client)
        {
            await _context.Clients.ReplaceOneAsync(c => c.Id == client.Id, client);
        }

        public async Task DeleteClientAsync(string id)
        {
            await _context.Clients.DeleteOneAsync(c => c.Id == id);
        }

        public async Task<List<Client>> SearchClientsAsync(string? searchTerm, string? priorityFilter)
        {
            var filterBuilder = Builders<Client>.Filter;
            var filters = new List<FilterDefinition<Client>>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var searchFilter = filterBuilder.Or(
                    filterBuilder.Regex(c => c.Name, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Company, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Notes, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Keywords, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                );
                filters.Add(searchFilter);
            }

            if (!string.IsNullOrWhiteSpace(priorityFilter) && priorityFilter != "All")
            {
                filters.Add(filterBuilder.Eq(c => c.Priority, priorityFilter));
            }

            var combinedFilter = filters.Count > 0 ? filterBuilder.And(filters) : FilterDefinition<Client>.Empty;
            return await _context.Clients.Find(combinedFilter).ToListAsync();
        }

        public async Task<List<Client>> SearchClientsAsync(string? searchTerm, string? priorityFilter, string? adminId)
        {
            var filterBuilder = Builders<Client>.Filter;
            var filters = new List<FilterDefinition<Client>>();

            if (!string.IsNullOrEmpty(adminId))
            {
                filters.Add(filterBuilder.Eq(c => c.AdminId, adminId));
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var searchFilter = filterBuilder.Or(
                    filterBuilder.Regex(c => c.Name, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Company, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Notes, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                    filterBuilder.Regex(c => c.Keywords, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
                );
                filters.Add(searchFilter);
            }

            if (!string.IsNullOrWhiteSpace(priorityFilter) && priorityFilter != "All")
            {
                filters.Add(filterBuilder.Eq(c => c.Priority, priorityFilter));
            }

            var combinedFilter = filters.Count > 0 ? filterBuilder.And(filters) : FilterDefinition<Client>.Empty;
            return await _context.Clients.Find(combinedFilter).ToListAsync();
        }
    }
}
