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
    internal class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Department", "Sales");
            builder.HasKey(d => d.DeptId);
            builder.Property(d => d.DeptId)
                .UseIdentityColumn(10, 10);
            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar");
            builder.Property(d => d.CreationDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Ignore(d => d.Serial);

            builder.HasOne(d => d.Manager).WithOne(e => e.ManagedDepartment).HasForeignKey<Department>(d => d.ManagerId);
        }
    }
}
