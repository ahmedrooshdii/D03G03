using D03G03.Congig;
using D03G03.Entities;
using Microsoft.EntityFrameworkCore;

namespace D03G03.Context
{
    internal class CompanyDatabaseContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer("Data source=.; initial catalog=CompanyDatabase;Trusted_Connection=true; trustServerCertificate=true");

        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<TrainingCourse> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<TrainingCourse>()
            //    .HasKey(tc => tc.CourseNumber);

            //modelBuilder.Entity<TrainingCourse>()
            //    .Property(tc => tc.CourseTitle)
            //    .IsRequired()
            //    .HasMaxLength(50);

            //modelBuilder.Entity<TrainingCourse>(eb =>
            //{
            //    eb.HasKey(tc => tc.CourseNumber);

            //    eb.Property(tc => tc.CourseTitle)
            //    .IsRequired()
            //    .HasMaxLength(50);
            //});

            //modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            //modelBuilder.ApplyConfiguration(new TrainingCourseConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Employee).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }

    #region Mapping ways
    // only 4
    // 1. Follow EF convensions (Defualt action)
    // 2. Data Annotations      (in entity class)
    // 3. (Fluent API) Using OnModelCreating (DbContext class)
    // 4. Configuration Classes (separate per entity)
    #endregion
}
