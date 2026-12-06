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
    internal class StudentCourseConfiguration : IEntityTypeConfiguration<StudentCourse>
    {
        public void Configure(EntityTypeBuilder<StudentCourse> builder)
        {
            builder.HasKey(sc => new { sc.StdId, sc.CrsId });
            builder.HasOne(Sc => Sc.Student)
                .WithMany(C => C.StudentCourses)
                .HasForeignKey(Sc => Sc.StdId);

            builder.HasOne(SC => SC.Course)
                .WithMany(C => C.CourseStudents)
                .HasForeignKey(SC => SC.CrsId);
        }
    }
}
