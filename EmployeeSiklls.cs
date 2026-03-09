using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClassLibrary1
{
    [Keyless]
    public class EmployeeSiklls
    {
       
        public int skillid { get; set; }

        public int Empid { get; set; }

        [NotMapped]
        public Skills Skills { get; set; }

        [NotMapped]
        public Emp Emp { get; set; }
    }
}
