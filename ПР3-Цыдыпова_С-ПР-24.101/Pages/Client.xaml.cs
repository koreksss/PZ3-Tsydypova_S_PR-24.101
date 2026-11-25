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

namespace ПР3_Цыдыпова_С_ПР_24._101.Pages
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    public partial class Client : Page
    {
        public Users CurrentUser { get; private set; }
        public string CurrentRole { get; private set; }

        // Гость
        public Client()
        {
            InitializeComponent();
            CurrentRole = "Guest";
        }

        // Пользователь
        public Client(Users user, string role)
        {
            InitializeComponent();

            CurrentUser = user;
            CurrentRole = role;
        }
    }
}