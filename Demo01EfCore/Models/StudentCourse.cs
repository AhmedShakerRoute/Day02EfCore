using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01EfCore.Models
{
    internal class StudentCourse
    {
        public int StdId { get; set; }
        public Student Student { get; set; } = default!;
        public int CrsId { get; set; }
        public Course Course { get; set; } = default!;
        public int Grade { get; set; }
    }
}
