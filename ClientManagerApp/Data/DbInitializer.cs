using ClientManagerApp.Models;
using MongoDB.Driver;
using System;
using System.Linq;

namespace ClientManagerApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(MongoDbContext context)
        {
            Console.WriteLine("=== Initializing Database ===");
            
            var count = context.Clients.CountDocuments(FilterDefinition<Client>.Empty);
            Console.WriteLine($"Current client count: {count}");

            UpdateUsersToAdmin(context);
            AssignClientsToAdmin(context);
            
            if (count > 0)
            {
                Console.WriteLine("Database already contains data. Skipping initialization.");
                return;  
            }
            
            Console.WriteLine("Seeding database with sample data...");

            var clients = new Client[]
            {
                new Client
                {
                    Name = "John Doe",
                    Email = "john.doe@techcorp.com",
                    Phone = "+1 (555) 123-4567",
                    Company = "TechCorp Solutions",
                    Notes = "Senior Software Engineer with 10 years of experience in .NET and Azure. Interested in cloud architecture roles. Highly skilled in C#, SQL, and Microservices.",
                    Priority = "High",
                    Summary = "Experienced .NET developer with strong cloud background.",
                    Keywords = "C#, .NET, Azure, Cloud Architecture, Microservices"
                },
                new Client
                {
                    Name = "Jane Smith",
                    Email = "jane.smith@designhub.io",
                    Phone = "+1 (555) 987-6543",
                    Company = "DesignHub",
                    Notes = "Creative Director with a focus on UX/UI. Has worked with Fortune 500 companies. Looking for a leadership position in a fast-paced startup.",
                    Priority = "Medium",
                    Summary = "High-level creative professional seeking leadership roles.",
                    Keywords = "UX, UI, Creative Direction, Leadership, Design"
                },
                new Client
                {
                    Name = "Michael Brown",
                    Email = "m.brown@fintech.com",
                    Phone = "+1 (555) 456-7890",
                    Company = "FinTech Global",
                    Notes = "Financial Analyst with expertise in market trends and risk management. CFA Level III candidate. Strong background in Python for data analysis.",
                    Priority = "High",
                    Summary = "Data-driven financial analyst with Python skills.",
                    Keywords = "Finance, Analysis, Python, Risk Management, CFA"
                },
                new Client
                {
                    Name = "Sarah Wilson",
                    Email = "sarah.w@marketingpro.net",
                    Phone = "+1 (555) 222-3333",
                    Company = "MarketingPro",
                    Notes = "Digital Marketing Specialist. Expert in SEO, SEM, and social media strategy. Proven track record of increasing ROI by 40% for clients.",
                    Priority = "Low",
                    Summary = "Results-oriented digital marketing expert.",
                    Keywords = "SEO, SEM, Marketing, ROI, Social Media"
                },
                new Client
                {
                    Name = "David Lee",
                    Email = "d.lee@cybersec.org",
                    Phone = "+1 (555) 888-9999",
                    Company = "CyberSec Inc.",
                    Notes = "Cybersecurity Consultant. Specialized in penetration testing and network security. CISSP certified. Available for contract work.",
                    Priority = "Medium",
                    Summary = "Certified cybersecurity expert for network protection.",
                    Keywords = "Cybersecurity, CISSP, Pentesting, Network Security"
                }
            };

            context.Clients.InsertMany(clients);
            Console.WriteLine($"Successfully seeded {clients.Length} clients to the database.");
        }

        private static void UpdateUsersToAdmin(MongoDbContext context)
        {
            try
            {
                var filter = Builders<User>.Filter.Or(
                    Builders<User>.Filter.Eq(u => u.Role, "User"),
                    Builders<User>.Filter.Eq(u => u.Role, null),
                    Builders<User>.Filter.Eq(u => u.Role, "")
                );

                var update = Builders<User>.Update.Set(u => u.Role, "Admin");
                var result = context.Users.UpdateMany(filter, update);

                Console.WriteLine($"Updated {result.ModifiedCount} user(s) to Admin role");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating users to Admin: {ex.Message}");
            }
        }

        private static void AssignClientsToAdmin(MongoDbContext context)
        {
            try
            {
                // Try to find existing admin user
                var adminUser = context.Users.Find(u => u.Email == "admina@gmail.com").FirstOrDefault();
                
                // If not found, create a default admin user
                if (adminUser == null)
                {
                    Console.WriteLine("Admin user (admina@gmail.com) not found. Creating default admin user...");
                    adminUser = new User
                    {
                        Email = "admina@gmail.com",
                        FullName = "Admin User",
                        PasswordHash = "$2a$11$N9qo8uLOickgx2ZMRZoMyeIjZAgcg7b3XeKeUxWdeS86E36jkMtC6", // Default hash
                        Role = "Admin",
                        CreatedAt = DateTime.UtcNow
                    };
                    context.Users.InsertOne(adminUser);
                    Console.WriteLine($"Created default admin user with ID: {adminUser.Id}");
                }

                var filter = Builders<Client>.Filter.Or(
                    Builders<Client>.Filter.Eq(c => c.AdminId, ""),
                    Builders<Client>.Filter.Eq(c => c.AdminId, null)
                );

                var update = Builders<Client>.Update.Set(c => c.AdminId, adminUser?.Id ?? string.Empty);
                var result = context.Clients.UpdateMany(filter, update);

                Console.WriteLine($"Assigned {result.ModifiedCount} existing clients to admin user (ID: {adminUser?.Id})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning clients to admin: {ex.Message}");
            }
        }
    }
}
