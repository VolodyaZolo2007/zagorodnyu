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
using System.Windows.Shapes;

namespace ZagorodnyiClub_1._0.view
{
    /// <summary>
    /// Логика взаимодействия для authrothizationWindow.xaml
    /// </summary>
    public partial class authrothizationWindow : Window
    {
        public authrothizationWindow()
        {
            InitializeComponent();
        }

        private void enterBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(adminEntrTb.Text) && string.IsNullOrEmpty(passwordPb.Password))
            {
                MessageBox.Show("Заполните все поля!","информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                App.user = App.contex.user.FirstOrDefault(u => u.phone == adminEntrTb.Text && u.password == passwordPb.Password);
                if (App.user != null)
                {
                    adminWindow adminWindow = new adminWindow();
                    adminWindow.Show();
                    this.Close();
                }
                else
                { 
                 MessageBox.Show("Неверный логин или пароль!","ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void regBtn_Click(object sender, RoutedEventArgs e)
        {
            regestrationWindow regestrationWindow = new regestrationWindow();
            regestrationWindow.Show();
            this.Close();
        }
    }
}
