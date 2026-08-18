using D03G03.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace D03G03.Congig
{
    internal class TrainingCourseConfiguration : IEntityTypeConfiguration<TrainingCourse>
    {
        public void Configure(EntityTypeBuilder<TrainingCourse> builder)
        {
            builder.HasKey(tc => tc.CourseNumber);

            builder.Property(tc => tc.CourseTitle)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(tc => tc.CourseDuration)
               .IsRequired();

        }
    }
}
