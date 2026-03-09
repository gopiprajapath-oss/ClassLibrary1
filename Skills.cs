using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClassLibrary1
{
    public class Skills
    {
        [Key]
        public int skillid {  get; set; }

        [Required]
        public string Skillname { get; set; }

        [Required]
        public string Proficency  { get; set; }
    }

     
}
