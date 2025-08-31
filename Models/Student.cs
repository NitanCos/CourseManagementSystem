using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManagementSystem.Models
{
    [Table("Student")]
    public class Student
    {
        [Key]
        [Column("student_id")]
        public string StudentId { get; set; } = null!;

        [Column("student_name")]
        public string? StudentName { get; set; }

        [Column("gpa")]
        public double? Gpa { get; set; }

        [Column("credits")]
        public int? Credits { get; set; }

        [Column("major")]
        public string? Major { get; set; }

        [Column("schoolYear")]
        public string? SchoolYear { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("simage")]
        public byte[]? Simage { get; set; }
    }
}