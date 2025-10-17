using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrade.Models;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore;

namespace StudentGrade.Data
{
    public class MyDbcontext:DbContext
    {
        public DbSet<UserData> M_User {  get; set; }    
        public DbSet<Course> Course { get; set; }
        public DbSet<Student_course> Student_Course { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=StudentGrade;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
