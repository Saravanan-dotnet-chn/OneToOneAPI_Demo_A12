using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace OneToOneAPI_Demo.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")] // Foreign key to Person
        public int PersonId { get; set; }

        public string? PassportNumber { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        // Navigation propert
        [JsonIgnore]
        public Person? Person { get; set; }
    }
}
