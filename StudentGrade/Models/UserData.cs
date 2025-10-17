using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrade.Models
{
    public  class UserData
    {
        [Key]
        public int  My_User_ID { get; set; }
        public string My_User_Name {  get; set; }   
        public string My_User_Password { get; set; }    
        public string My_User_Email { get; set; }   
        public string My_User_Role { get; set; }    

    }
}
