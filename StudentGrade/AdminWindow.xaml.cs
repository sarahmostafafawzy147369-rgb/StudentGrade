using Microsoft.EntityFrameworkCore;
using StudentGrade.Data;
using StudentGrade.Models;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StudentGrade
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            using (var db = new MyDbcontext())
            {
                var AllStudents = db.M_User.Where(t => t.My_User_Role=="Student");
                cmb_Students.ItemsSource=AllStudents.ToList();
                cmb_Students.DisplayMemberPath="My_User_Name";
                cmb_Students.SelectedValuePath="My_User_ID";

           }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cmb_Students.SelectedValue==null)
            {
                MessageBox.Show("Please Select Student!");
                return;
            }
            int SelectedStudent=(int)cmb_Students.SelectedValue;
            using (var db = new MyDbcontext())
            {
                var ShowAllStudents = db.Student_Course.Where(t => t.Student_Id==SelectedStudent)
                    .Include(t => t.Course)
                    .Include(t => t.UserData).ToList();       
                Student_data.ItemsSource=ShowAllStudents;
            }
                
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            using (var db =new MyDbcontext())
            {
                foreach (var item in Student_data.Items)
                {
                    if (item is Student_course StudentCourses)
                    {
                        var data = db.Student_Course.FirstOrDefault(t => t.ID==StudentCourses.ID);
                        if(data!=null)
                        {
                            data.Grade=StudentCourses.Grade;
                        }

                    }
                }
                db.SaveChanges();
                MessageBox.Show("Grade Added Successfully");
            }
                
        }
    }
}
