using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace D03G03.Entities
{
    [Table("Courses")]
    internal class TrainingCourse
    {
        [Key]
        public int CourseNumber { get; set; }
        [Required]
        [MaxLength(50)]
        public string CourseTitle { get; set; }
        [Column("Duration", TypeName ="int")]
        public short CourseDuration { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }
}
