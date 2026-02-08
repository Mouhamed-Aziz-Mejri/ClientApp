using ClientManagerApp.Models;
using MongoDB.Driver;
using Microsoft.Extensions.Configuration;

namespace ClientManagerApp.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDbConnection");
            var mongoUrl = MongoUrl.Create(connectionString);
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(mongoUrl.DatabaseName);
        }

        public IMongoCollection<Client> Clients => _database.GetCollection<Client>("Clients");
        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
    }
}
