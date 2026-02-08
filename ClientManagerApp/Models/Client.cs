using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ClientManagerApp.Models
{
    public class Client
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Company { get; set; }

        public string? Notes { get; set; } // Can store CV content or long notes

        // AI-Generated Fields
        [StringLength(10)]
        public string? Priority { get; set; } // High / Medium / Low

        public string? Summary { get; set; }

        public string? Keywords { get; set; } // Comma-separated list of keywords

        // PDF CV Support
        public string? CvFileName { get; set; }
        public string? CvFilePath { get; set; }

        // Multi-tenant: Link client to admin
        [BsonElement("adminId")]
        public string? AdminId { get; set; }
    }
}
