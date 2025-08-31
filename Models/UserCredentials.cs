using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManagementSystem.Models
{
    [Table("UserCredentials")]
    public class UserCredentials
    {
        [Key]
        [Column("user_name")]
        public string UserName { get; set; } = null!;

        [Column("hashed_password")]
        public string? HashedPassword { get; set; }

        [Column("hash_algorithm")]
        public string? HashAlgorithm { get; set; }
    }
}