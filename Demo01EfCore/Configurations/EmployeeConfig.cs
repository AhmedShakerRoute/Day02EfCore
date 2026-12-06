using Demo01EfCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01EfCore.Configurations
{
    internal class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {


            builder.HasKey(e => e.EmpId);
            builder.Property(e => e.EmpId).UseIdentityColumn(10, 10);
            builder.Property(e => e.EmpName)
                                     .IsRequired()
                                     .HasColumnName("EmployeeName")
                                     .HasColumnType("varchar")
                                     .HasMaxLength(50);
                                           builder.HasKey(e => e.EmpId);
                                           builder.Property(e => e.EmpId).UseIdentityColumn(10, 10);
                                           builder.Property(e => e.Email)
                                      .IsRequired();
                                              builder.ToTable(tb =>
                                              {
                                                  tb.HasCheckConstraint("CheckAgeConstraint", "Email like '_%@_%.%'");//ahmedshaker@gmail.com
                                                  tb.HasCheckConstraint("Check_Employee_Age_Range", "[Age] Between 22 And 40");
                                              });
            builder.Ignore(e => e.UserName);

            //modelBuilder.Entity<Employee>().Property(e => e.CreationDate).HasDefaultValue(); //Default Value the Time Once The Migration is Added 2/12


            builder.Property(e => e.CreationDate).HasDefaultValueSql("GETDATE()"); //Default Value For Each and Every Time u Add


            builder.ToTable("Employees", "Sales");

            //hasOne + WithOne
            //hasOne + WithMany
            //HasMany + WithMany

            #region One To One [O - M]
        //    builder.HasOne<Department>()
        //.WithOne()
        //.HasForeignKey<Department>(d => d.ManagerId).OnDelete(DeleteBehavior.Cascade);
            //Cascade : If Parent is deleted all associated children will be deleted
            //SetNull:  If Parent is deleted all associated children will be updated in FK Column to be Null
            //No Action : If Parent referenced by children sql server will prevent delete it

            //ClientCascade : i will Delete Parent From RAM and All Associated Children also
            //Bulk : Delete
            //EF Core Will Map it to NO ACTION in SQL Server

            //ClientSetNull : If Parent is deleted all associated children will be updated in FK Column to be Null in RAM
            //EF Core Will Map it to NO ACTION in SQL Server

            #endregion

            #region One To One [M - M]

            builder.ComplexProperty(e => e.EmpAddress, address =>
            {
                address.Property(a => a.City)
                .HasColumnName("EmployeeCity");

                address.Property(a => a.Country)
                .HasColumnName("EmployeeCountry");
                address.Property(address => address.Street)
                .HasColumnName("EmployeeStreet");
            });

            #endregion


            //builder.HasOne(e => e.ManagedDepartment)
            //    .WithOne(e => e.Manager)
            //    .HasForeignKey<Department>(e => e.hamadaID).OnDelete(DeleteBehavior.Restrict);
        


            //builder.HasOne(e=>e.Supervisor)
            //    .WithMany()
            //    .HasForeignKey(e=>e.SupervisorId)
            //    .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
