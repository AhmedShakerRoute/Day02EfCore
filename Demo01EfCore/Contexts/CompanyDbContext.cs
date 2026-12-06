using Demo01EfCore.Configurations;
using Demo01EfCore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Demo01EfCore.Contexts
{
    namespace Demo01EfCore.Contexts
    {
        internal class CompanyDbContext : DbContext
        {

            public CompanyDbContext() : base()
            {

            }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=CompanyDb02;Trusted_Connection=true;TrustServerCertificate=true");
                //optionsBuilder.UseSqlServer("DataSource=.;IntialCatlog=CompanyDb;Integrated_Security=true");
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                //modelBuilder.ApplyConfigurationsFromAssembly(typeof(CompanyDbContext).Assembly);
                //modelBuilder
                //    .ApplyConfiguration(new EmployeeConfig())
                //    .ApplyConfiguration(new DepartmentConfig());

                modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            }






            public DbSet<Employee> Employees { get; set; }
            public DbSet<Department> Departments { get; set; }
            public DbSet<Project> Projects { get; set; }
            public DbSet<Course> Courses { get; set; }
            public DbSet<Student> Students { get; set; }
        }
    }
}
