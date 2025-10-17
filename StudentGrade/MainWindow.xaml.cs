using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using StudentGrade.Data;

namespace StudentGrade
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrEmpty(txt_email.Text)||string.IsNullOrEmpty(txt_pass.Password))
            {
                MessageBox.Show("Please Enter User Eamil and Password");
                return;
            }
            using (var db = new MyDbcontext())
            {
                var result = db.M_User.FirstOrDefault(t => t.My_User_Password==txt_pass.Password &&t.My_User_Email==txt_email.Text);
                if (result == null)
                {
                    MessageBox.Show("User Not Found");
                    return;
                }
                if (result.My_User_Role=="Admin")
                {
                    AdminWindow adminWindow = new AdminWindow();
                    adminWindow.Show();
                }
                else
                {
                     
                    UserWindow userWindow = new UserWindow(result);   
                    userWindow.Show();  
                }
            }

        }
    }
}