using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using ZagorodnyiClub_1._0.Model;

namespace ZagorodnyiClub_1._0
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ZGEntities1 contex = new ZGEntities1();
        public static user user = new user();    
    }
}
