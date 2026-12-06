using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01EfCore.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string? CName { get; set; }
        public ICollection<StudentCourse> CourseStudents { get; set; }
    }
}
