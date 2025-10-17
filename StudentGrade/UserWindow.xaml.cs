using StudentGrade.Data;
using StudentGrade.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
namespace StudentGrade
{
    /// <summary>
    /// Interaction logic for UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window
    {

        public UserData CurrentUser;
        public UserWindow(UserData User)
        {
            InitializeComponent();
            txt_name.Text="Welcome "+User.My_User_Name+"💕";
            CurrentUser=User;
            LoadAllCourses();
            ShowData();
        }
        public void LoadAllCourses()
        {
            using (var db = new MyDbcontext())
            {
                var Subjects = db.Course.ToList();
                cmb_sub.ItemsSource=Subjects;
                cmb_sub.DisplayMemberPath="Display";
                 cmb_sub.SelectedValuePath="Course_ID";
            }
        }
        public void ShowData()
        {
             using (var db = new MyDbcontext())
            {
                var ShowData = db.Student_Course.Where(t => t.Student_Id==CurrentUser.My_User_ID)
                    .Select(t => new 
                    { 
                        t.ID,
                        t.Course.Course_Name,
                        t.UserData.My_User_Name,
                        t.Grade
                    }).ToList();
                Data_studentdata.ItemsSource=ShowData;  
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(cmb_sub.SelectedValue==null)
            {
                MessageBox.Show("Please Select Subject You Wanna Enroll In");
                return;
            }
            int SelectedCourse = (int)cmb_sub.SelectedValue;
            using (var db=new MyDbcontext())
            {
                bool IsSubjectEnrolled = db.Student_Course.Any(t => t.Student_Id==CurrentUser.My_User_ID&&t.Course_Id==SelectedCourse);
                if (IsSubjectEnrolled)
                {
                    MessageBox.Show("This Course Already Enrolled!");
                    return;
                }
                var NewCourseEnrolled = new Student_course
                {
                   Course_Id=SelectedCourse,
                   Student_Id=CurrentUser.My_User_ID,   
                   Grade=0F
                };
                db.Student_Course.Add(NewCourseEnrolled);   
                db.SaveChanges();
                ShowData();
            }
        }
    }
}
