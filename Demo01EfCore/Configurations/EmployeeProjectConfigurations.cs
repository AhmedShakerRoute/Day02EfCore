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
    internal class EmployeeProjectConfigurations : IEntityTypeConfiguration<EmployeeProject>
    {
        public void Configure(EntityTypeBuilder<EmployeeProject> builder)
        {
            builder.HasKey(e => e.EmpId);
            builder.HasOne(ep=>ep.EmployeeWorksOnProject)
                .WithOne(e=>e.ProjectEmployeeWorksOn)
                .HasForeignKey<EmployeeProject>(ep => ep.EmpId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
