using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    [Table("User", Schema = "MessagingSchema")]
    public class User
    {
        [Key]
        public required string Email {get; set;}
        public required string Phone {get; set;}
        public required string Name {get; set;}
        public required int Age {get; set;}
        public required string Sex {get; set;}
    }
}