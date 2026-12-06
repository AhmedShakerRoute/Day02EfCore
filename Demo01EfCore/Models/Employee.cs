using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo01EfCore.Models
{
    //1. By Convention
    //2. By Data Annotations(Set of Attribuites Used For Data Validation)
    //3. By Fluent API (DbContext ===> Override OnModelCreating())
    //4. 
    //[Table("Employees" , Schema = "HR")]
    internal class Employee
    {
        //[Key] //Primary Key
        public int EmpId { get; set; }

        //EmployeeName
        //[Column(name:"EmployeeName" ,TypeName = "varchar")]
        //[MaxLength(50 , ErrorMessage = "Name Cannot Exceed 50 Chars")] //Message Application Validation Will not Mapped in Database
        //[MinLength(3 , ErrorMessage = "Name Must be At Least 3 Chars")] //Message Application Validation
        ////[StringLength(50 , MinimumLength = 3, ErrorMessage = "Name Cannot Exceed 50 Chars")] 
        ////[Length(3 , 50)]
        public string? EmpName { get; set; }

        ////decimal(18,2) => 18 Total Digits , 2 Digits After Decimal Point
        //[Column(TypeName = "decimal(10,2)")]
        ////[Precision(10,2)]
        public decimal? Salary { get; set; }

        //[Range(22 , 40)] //Application Validation
        public int? Age { get; set; }

        //[Required(ErrorMessage = "Email is Required")]
        //[EmailAddress]
        //[DataType(DataType.EmailAddress)]//Application Validation UI Hint To Display Email Address [Frontend]
        public string? Email { get; set; }

        //[DataType(DataType.Password)]
        public string? Password { get; set; }


        //[Phone]
        //[DataType(DataType.PhoneNumber)]
        public string? Phone { get; set; }



        //[NotMapped]
        public string? UserName => Email.Split('@')[0];

        public DateTime CreationDate { get; set; }

        //public string Address { get; set; }

        #region One To One [O - M]
        [InverseProperty(nameof(Department.Manager))]
        public Department? ManagedDepartment { get; set; }
        #endregion


        #region One To One [M - M]
        public Address EmpAddress { get; set; } = null!;

        #endregion

        #region One - Many [O - O]
        public EmployeeProject? ProjectEmployeeWorksOn { get; set; }

        #endregion

        #region Self-References
        public int? SupervisorId { get; set; }
        public Employee Supervisor { get; set; }
        #endregion

    }
}
