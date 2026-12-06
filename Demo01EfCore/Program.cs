using Demo01EfCore.Contexts;
using Demo01EfCore.Contexts.Demo01EfCore.Contexts;
using Demo01EfCore.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo01EfCore
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            #region Session02
            using CompanyDbContext dbContext = new CompanyDbContext();  //open connection with DB



            //CompanyDbContext dbContext = new CompanyDbContext();

            //dbContext.Set<Employee>().Where(e => e.EmpId == 1);
            //dbContext.Employees.Where(e => e.EmpId == 1);



            //await dbContext.Database.MigrateAsync(); // Auto Apply any pending migrations
            //Database Connection:Unmanaged resource
            //CLR Will not deal with dbcontext object in heap

            //try
            //{

            //}
            //catch(Exception ex)
            //{

            //}
            //finally
            //{
            //    dbContext.Dispose();
            //    //Deaalocation object from heap
            //    //connection is closed
            //}


            //using CompanyDbContext dbContext = new CompanyDbContext()
            //{



            //}; 
            #endregion

            #region Session03
            #region Change Tracker
            //Change Tracker
            //Entity State In EF Core
            //1)Detached
            //Entity is not Tracked Yet By Change Tracker
            //Entity is not added yet in Memory , you disable Tracking behavior
            //Ef Core Will Not do anything to this Entity Untill[Added]

            //2)Added
            //Entity is New & Added Locally [in RAM] but Not in Database Yet
            //Call SaveChanges() => Insert Statment Into DB After Inserted in DB Called [UnChanged]

            //Unchanged
            //Entity Exist in Database & Tracked by Change Tracker
            //Entity is not Changed in Memory[RAM]
            //Entity Exist in DB [Attached in DB] but Not Changed in Memory [RAM]
            //Call SaveChanges() => No Statment Will be Executed in DB

            //Modified
            //Entity Exist in DB & Tracked by Change Tracker
            //You Change Some Values in Properties in Memory [Ram]
            //Call SaveChanges() => Update Statment into DB

            //Delete
            //Entity Exist in DB & Tracked by Change Tracker
            //Entity Marked that it is removed From RAM [Memory]
            //Call SaveChanges()=>Delete Statment Will be Executed in DB


            //Insert From App
            //Object From App
            //Detached => Added => Unchanged After Call SaveChanges

            //Update From App
            //Retreive Entity From DB 
            //Unchanged => Modified => Unchanged after SaveChanges()

            //Delete From App
            //Retreive Entity From DB 
            //Unchanged => Deleted => Detached After SaveChanges 
            #endregion

            #region Create
            //Department department = new Department()
            //{
            //    Name = "IT"
            //};
            //Console.WriteLine($"Department 01 State: {dbContext.Entry(department).State}"); //Detached
            ////Console.WriteLine(department.DeptId); //0
            ////4 Ways To ADD
            ////dbContext.Set<Department>().Add(department); //Added
            ////dbContext.Add<Department>(department);
            ////dbContext.Add(department);
            ////dbContext.Entry(department).State = EntityState.Added;
            //dbContext.Departments.Add(department);
            //Console.WriteLine($"Department 02 State: {dbContext.Entry(department).State}"); //Added


            //await dbContext.SaveChangesAsync(); 
            //Console.WriteLine($"Department 03 State: {dbContext.Entry(department).State}"); //Unchanged


            #endregion

            #region Update
            //// Object Retreived From DB [Unchanged] => Modified => Unchanged
            //var department = await dbContext.Departments.FirstOrDefaultAsync(D=>D.DeptId == 20);
            //if(department is not null)
            //{
            //    Console.WriteLine("After Retreiving");
            //    Console.WriteLine($"Department State : {dbContext.Entry(department).State}"); //Entity State => Unchanged
            //    department.Name = "Sales";
            //    Console.WriteLine("After Modfying");
            //    Console.WriteLine($"Department State : {dbContext.Entry(department).State}"); //Entity State => Modified
            //    Console.WriteLine($"Original Value : {dbContext.Entry(department).OriginalValues["Name"]}");//IT
            //    Console.WriteLine($"Current Value : {dbContext.Entry(department).CurrentValues["Name"]}");//Sales
            //     await dbContext.SaveChangesAsync(); //Not Blocked Thread
            //    Console.WriteLine("After Saving");
            //    Console.WriteLine($"Department State : {dbContext.Entry(department).State}"); //Unchanged
            //    Console.WriteLine($"Original Value : {dbContext.Entry(department).OriginalValues["Name"]}");//Sales
            //    Console.WriteLine($"Current Value : {dbContext.Entry(department).CurrentValues["Name"]}");//Sales
            //}

            #endregion

            #region Delete
            var department = await dbContext.Departments.FirstOrDefaultAsync(D => D.DeptId == 20);
            if (department is not null)
            {
                Console.WriteLine($"Department State : {dbContext.Entry(department).State}"); // Unchanged
                //dbContext.Departments.Remove(department);// Entity State => Deleted
                //dbContext.Set<Department>().Remove(department);
                //dbContext.Remove(department);
                //dbContext.Entry(department).State = EntityState.Deleted;
                Console.WriteLine("After Removing");
                Console.WriteLine($"Department State : {dbContext.Entry(department).State}"); // Deleted
                await dbContext.SaveChangesAsync();
                Console.WriteLine("After Save Changes");

                Console.WriteLine($"Department State : {dbContext.Entry(department).State}"); // Detached


            }
            #endregion

            #endregion

        }
    }
}
