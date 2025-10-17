using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrade.Models
{
    public class Student_course
    {
        [Key]
        public int ID { get; set; } 
        public int Student_Id { get; set; }
        [ForeignKey(nameof(Student_Id))]
        public UserData UserData { get; set; }
        public int Course_Id { get; set; }
        [ForeignKey(nameof(Course_Id))]     
        public Course Course { get; set; }
        [Column(TypeName = "real")]
        public float Grade { get; set; }    
    }
}
