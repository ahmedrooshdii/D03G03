namespace D03G03.Entities
{
    internal class Employee
    {
        public int ID { get; set; } // EmployeeId
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string? Address { get; set; }
        public int DepartmentID { get; set; }

        // Navigational Property
        public virtual Department Department { get; set; }
        public virtual ICollection<TrainingCourse> Courses { get; set; }
    }
}
