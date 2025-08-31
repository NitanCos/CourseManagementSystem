using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // 新增 for [Column]

namespace CourseManagementSystem.Models
{
    [Table("LogIn")] // 明確指定表名稱為 LogIn（單數）
    public class LogIn
    {
        [Key]
        [Column("user_name")] // 映射 UserName 屬性到資料庫欄位 user_name
        public string UserName { get; set; } = null!;

        [Column("pass_word")] // 映射 PassWord 屬性到資料庫欄位 pass_word
        public string? PassWord { get; set; }

        [Column("faculty_id")] // 映射 FacultyId 屬性到資料庫欄位 faculty_id
        public string? FacultyId { get; set; }

        [Column("student_id")] // 映射 StudentId 屬性到資料庫欄位 student_id
        public string? StudentId { get; set; }
    }
}