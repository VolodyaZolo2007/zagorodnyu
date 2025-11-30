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
using ZagorodnyiClub_1._0.Model;

namespace ZagorodnyiClub_1._0.view
{
    /// <summary>
    /// Логика взаимодействия для adminWindow.xaml
    /// </summary>
    public partial class adminWindow : Window
    {
        private List<user> _user = App.contex.user.ToList();    

        public adminWindow()
        {
            InitializeComponent();
            userLv.ItemsSource = _user;
        }

        private void searchBtn_Click(object sender, RoutedEventArgs e)
        {
            userLv.ItemsSource = _user.Where(u => u.name.ToLower().Contains(filterNameTb.Text.ToLower()) && u.phone.ToLower().Contains(filterPhoneTb.Text.ToLower()));
        }
    }
}
