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

namespace sommer_al.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditEmployeePage.xaml
    /// </summary>
    public partial class EditEmployeePage : Page
    {
        private Employees _currentEmployee;
        private ProgramModPR5Entities2 db = ProgramModPR5Entities2.GetContext();
        private bool isNewEmployee;
        public EditEmployeePage(Employees employee)
        {
            InitializeComponent();
            _currentEmployee = employee;
            isNewEmployee = employee == null;

            LoadPositions();

            if (isNewEmployee)
            {
                tblMode.Text = "Добавление нового сотрудника";
                _currentEmployee = new Employees();
            }
            else
            {
                tblMode.Text = $"Редактирование: {_currentEmployee.LastName} {_currentEmployee.FirstName}";
                LoadEmployeeData();
                tbEmail.IsEnabled = false;
                pnlNewUserFields.Visibility = Visibility.Collapsed;
            }
        }
        private void LoadPositions()
        {
            try
            {
                cmbPosition.ItemsSource = db.Positions.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки должностей: {ex.Message}");
            }
        }
        private void LoadEmployeeData()
        {
            tbFirstName.Text = _currentEmployee.FirstName;
            tbLastName.Text = _currentEmployee.LastName;
            tbSurName.Text = _currentEmployee.SurName;
            tbEmail.Text = _currentEmployee.Email;
            tbPhone.Text = _currentEmployee.Phone;
            cmbPosition.SelectedValue = _currentEmployee.PositionID;
        }
        private bool ValidateFields()
        {
            string error = "";

            if (string.IsNullOrWhiteSpace(tbFirstName.Text) || string.IsNullOrWhiteSpace(tbLastName.Text))
                error += "Заполните обязательные поля: Имя и Фамилия.\n";

            if (cmbPosition.SelectedValue == null)
                error += "Выберите должность.\n";

            if (string.IsNullOrWhiteSpace(tbEmail.Text) || !tbEmail.Text.Contains("@"))
                error += "Введите корректный Email.\n";

            if (isNewEmployee)
            {
                if (pbPassword.Password.Length < 6)
                    error += "Пароль должен содержать минимум 6 символов.\n";
                else if (pbPassword.Password != pbConfirmPassword.Password)
                    error += "Пароли не совпадают.\n";
            }

            if (!string.IsNullOrWhiteSpace(error))
            {
                tblError.Text = error;
                return false;
            }

            tblError.Text = "";
            return true;
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                if (isNewEmployee)
                {
                    if (db.Users.Any(u => u.Email == tbEmail.Text.Trim()))
                    {
                        tblError.Text = "Пользователь с таким Email уже существует.";
                        return;
                    }

                    var newUser = new Users
                    {
                        Email = tbEmail.Text.Trim(),
                        Password = Hash.HashPassword(pbPassword.Password),
                        RoleID = 1
                    };
                    db.Users.Add(newUser);
                    db.SaveChanges();

                    _currentEmployee.UserID = newUser.UserID;
                    _currentEmployee.Email = tbEmail.Text.Trim();
                    _currentEmployee.FirstName = tbFirstName.Text.Trim();
                    _currentEmployee.LastName = tbLastName.Text.Trim();
                    _currentEmployee.SurName = string.IsNullOrWhiteSpace(tbSurName.Text) ? null : tbSurName.Text.Trim();
                    _currentEmployee.Phone = string.IsNullOrWhiteSpace(tbPhone.Text) ? null : tbPhone.Text.Trim();
                    _currentEmployee.PositionID = (int)cmbPosition.SelectedValue;

                    db.Employees.Add(_currentEmployee);
                    db.SaveChanges();

                    MessageBox.Show("Сотрудник успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _currentEmployee.FirstName = tbFirstName.Text.Trim();
                    _currentEmployee.LastName = tbLastName.Text.Trim();
                    _currentEmployee.SurName = string.IsNullOrWhiteSpace(tbSurName.Text) ? null : tbSurName.Text.Trim();
                    _currentEmployee.Phone = string.IsNullOrWhiteSpace(tbPhone.Text) ? null : tbPhone.Text.Trim();
                    _currentEmployee.PositionID = (int)cmbPosition.SelectedValue;

                    db.SaveChanges();
                    MessageBox.Show("Данные сотрудника успешно обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
