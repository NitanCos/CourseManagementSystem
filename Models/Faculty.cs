using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManagementSystem.Models
{
    [Table("Faculty")]
    public class Faculty
    {
        [Key]
        [Column("faculty_id")]
        public string FacultyId { get; set; } = null!;

        [Column("faculty_name")]
        public string? FacultyName { get; set; }

        [Column("title")]
        public string? Title { get; set; }

        [Column("office")]
        public string? Office { get; set; }

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("college")]
        public string? College { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("fimage")]
        public byte[]? FImage { get; set; }
    }
}