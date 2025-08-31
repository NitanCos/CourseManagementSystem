using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManagementSystem.Models
{
    [Table("Course")]
    public class Course
    {
        [Key]
        [Column("course_id")]
        public string CourseId { get; set; } = null!;

        [Column("course")]
        public string? CourseName { get; set; }

        [Column("credit")]
        public int? Credit { get; set; }

        [Column("classroom")]
        public string? Classroom { get; set; }

        [Column("schedule")]
        public string? Schedule { get; set; }

        [Column("enrollment")]
        public int? Enrollment { get; set; }

        [Column("faculty_id")]
        public string? FacultyId { get; set; }
    }
}