using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01EfCore.Models
{
    internal class EmployeeProject
    {
        //PK 
        public int EmpId { get; set; }
        public Employee EmployeeWorksOnProject { get; set; } = default!;
        public Project ProjectWorksOnEmployee { get; set; } = default!;
        public int ProjectId { get; set; }

    }
}
