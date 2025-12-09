using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace sommer_al.Pages
{
    /// <summary>
    /// Логика взаимодействия для EmployeesList.xaml
    /// </summary>
    public partial class EmployeesList : Page
    {
        private Users currentUser;
        private ProgramModPR5Entities1 db;
        private List<Employees> allEmployees;
        public EmployeesList(Users user)
        {
            InitializeComponent();
            currentUser = user;
            db = ProgramModPR5Entities1.GetContext();
        }
    }
}
