using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01EfCore.Models
{
    internal class Department
    {
        public int DeptId { get; set; }

        public string? Name { get; set; }
        public DateTime CreationDate { get; set; }
        public int? Serial { get; set; }

        #region Manage RelationShip
        //         By Convention => Navigation Property + Id => ManagerId
        //Navigation Property + Id => ManagerId
        //Navigation Property + PK => ManagerEmpId
        //Emtity of PK + Id => EmployeeId
        //Emtoty Of PK + PK => EmployeeEmpId


        [ForeignKey(nameof(Manager))]
        public int? ManagerId { get; set; }
        [InverseProperty(nameof(Employee.ManagedDepartment))]
        public Employee Manager { get; set; }
        #endregion
    }
}
