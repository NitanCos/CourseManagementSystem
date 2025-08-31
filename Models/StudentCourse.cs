using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseManagementSystem.Models
{
    [Table("StudentCourse")]
    public class StudentCourse
    {
        [Key]
        [Column("s_course_id")]
        public string SCourseId { get; set; } = null!; // 改為 string 類型，應用層生成

        [Column("student_id")]
        public string? StudentId { get; set; }

        [Column("course_id")]
        public string? CourseId { get; set; }

        [Column("credit")]
        public int? Credit { get; set; }

        [Column("major")]
        public string? Major { get; set; }
    }
}