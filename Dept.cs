using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClassLibrary1
{
    public class Dept
    {
        //    public record Dept([property: Key] int Deptno, string Dname, string Loc);

        [Key]
        public int Deptno { get; set; }
        [Required(ErrorMessage = "Deptname required")]
        public string Dname { get; set; }

        [Required(ErrorMessage = "Location compulsory")]
        public string Loc { get; set; }

        [NotMapped]
        public ICollection<Emp> EmpList { get; set; }




    }
}
