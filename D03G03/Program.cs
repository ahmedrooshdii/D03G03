using D03G03.Context;
using D03G03.Entities;
using Microsoft.EntityFrameworkCore;

using (var context = new CompanyDatabaseContext())
{
    context.Database.Migrate(); // CLI: Update-Database
    #region Bad practice
    //context.Database.EnsureDeleted();
    //context.Database.EnsureCreated(); 
    #endregion
    var D01 = new Department() { Name = "Engineering" };
    var D02 = new Department() { Name = "SD" };

    #region Insert
    //context.Departments.Add(D01);
    //context.Add(D02);

    //Console.WriteLine(D02.DepartmentID); 
    #endregion

    #region Update
    //var result = context.Departments.Where(d => d.Name == "SD");
    //var dept = result.FirstOrDefault();

    //dept.Name = "HR";

    #endregion

    #region Delete
    //var result = context.Departments.Where(d => d.Name == "Engineering").FirstOrDefault();

    //context.Departments.Remove(result);
    #endregion

    //var C01 = new TrainingCourse() { CourseTitle = "EFCore", CourseDuration = 2 };
    //context.Database.Ens
    context.SaveChanges(); // start connection, commit changes
}

///var context = new CompanyDatabaseContext()
///try{
///.
///.
///.
///}
///finaly{
///context.Dispose()
///}