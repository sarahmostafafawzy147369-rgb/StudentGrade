using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrade.Models
{
    public  class Course
    {
        [Key]
       public int Course_ID {  get; set; } 
        public string ?Course_Name { get; set; }   
        public string Display
        {
            get { return $"{Course_ID}_{Course_Name}"; }
        }

    }

}
