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
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using sommer_al.Models;
using sommer_al.Services;
using System.Windows.Threading;

namespace sommer_al.Pages
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        int click;
        int failedAttempts;
        DispatcherTimer blockTimer;
        int blockTimeRemaining;

        public Page1()
        {
            InitializeComponent();
            click = 0;
            failedAttempts = 0;
            tbCaptcha.Visibility = Visibility.Collapsed;
            tblCaptcha.Visibility = Visibility.Collapsed;

            
            blockTimer = new DispatcherTimer();
            blockTimer.Interval = TimeSpan.FromSeconds(1);
            blockTimer.Tick += BlockTimer_Tick;
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            blockTimeRemaining--;
            tbTimer.Text = $"Система заблокирована. Осталось: {blockTimeRemaining} сек.";

            if (blockTimeRemaining <= 0)
            {
                blockTimer.Stop();
                UnlockInterface();
                failedAttempts = 0; 
            }
        }

        private void LockInterface()
        {
            tbLogin.IsEnabled = false;
            tbPassword.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
            chkIsEmployee.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnRegister.IsEnabled = false;

            tbTimer.Visibility = Visibility.Visible;
            blockTimeRemaining = 10;
            tbTimer.Text = $"Система заблокирована. Осталось: {blockTimeRemaining} сек.";
        }

        private void UnlockInterface()
        {
            tbLogin.IsEnabled = true;
            tbPassword.IsEnabled = true;
            tbCaptcha.IsEnabled = true;
            chkIsEmployee.IsEnabled = true;
            btnEnter.IsEnabled = true;
            btnRegister.IsEnabled = true;

            tbTimer.Visibility = Visibility.Collapsed;
            ClearFields();
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Registration());
        }

        private void GenerateCapctcha()
        {
            tbCaptcha.Visibility = Visibility.Visible;
            tblCaptcha.Visibility = Visibility.Visible;
            string capctchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = capctchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            
            if (!btnEnter.IsEnabled)
                return;

            click += 1;
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Password.Trim();
            bool isEmployee = chkIsEmployee.IsChecked ?? false;
            int RoleType = isEmployee == true ? 1 : 2;
            string HashedPassword = Hash.HashPassword(password);

            ProgramModPR5Entities1 db = ProgramModPR5Entities1.GetContext();

            var user = db.Users.Where(x => x.Email == login && x.Password == HashedPassword && RoleType == x.RoleID).FirstOrDefault();

            if (isEmployee && !TimeServices.isWorkHours())
            {
                MessageBox.Show("Доступ запрещен! Рабочее время с 10:00 до 19:00");
                failedAttempts++;
                CheckFailedAttempts();
                return;
            }

            if (click == 1)
            {
                if (user != null)
                {
                    MessageBox.Show("Вы вошли под: " + user.Roles.Role);
                    failedAttempts = 0; 
                    LoadPage(user.Roles.Role.ToString(), user);
                }
                else
                {
                    MessageBox.Show("Вы ввели логин или пароль неверно!");
                    failedAttempts++;
                    GenerateCapctcha();
                    ClearFields();

                    
                    CheckFailedAttempts();
                }
            }
            else if (click > 1)
            {
                if (user != null && tbCaptcha.Text == tblCaptcha.Text)
                {
                    MessageBox.Show("Вы вошли под: " + user.Roles.Role.ToString());
                    failedAttempts = 0; 
                    LoadPage(user.Roles.Role.ToString(), user);
                }
                else
                {
                    MessageBox.Show("Введите данные заново!");
                    failedAttempts++;
                    ClearFields();

                    
                    CheckFailedAttempts();
                }
            }
        }

        private void CheckFailedAttempts()
        {
            if (failedAttempts >= 3)
            {
                LockInterface();
                blockTimer.Start();
            }
        }

        private void LoadPage(string _role, Users user)
        {
            click = 0;
            switch (_role)
            {
                case "Клиент":
                    NavigationService.Navigate(new Client(user, _role));
                    break;
                case "Сотрудник":
                    NavigationService.Navigate(new Employee(user, _role));
                    break;
            }
        }

        private void ClearFields()
        {
            tbPassword.Clear();
            tbCaptcha.Clear();
            GenerateCapctcha();
            
        }
    }
}