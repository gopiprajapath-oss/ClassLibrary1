using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices;
using System.Text;

namespace ClassLibrary1
{
    public class Emp
    {
        [Key]

        public int Empid { get; set; }

        [Required(ErrorMessage = "Name is compulsory")]
        public string Name { get; set; }


        [Range(25000, 200000, ErrorMessage = "Salary not in correct range")]
        public decimal Salary { get; set; }


        [EmailAddress(ErrorMessage = "Enter  valid Email  address")]
        public string Emailid { get; set; }

        public string city { get; set; }


        [ForeignKey("Dept")]
        public int Deptno { get; set; }

        
        public Dept Dept { get; set; }

    }
}

