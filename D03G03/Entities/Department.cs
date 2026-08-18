namespace D03G03.Entities
{
    internal class Department
    {
        public int DepartmentID { get; set; }
        public string Name { get; set; }

        // Navigational property
        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
    }
}
