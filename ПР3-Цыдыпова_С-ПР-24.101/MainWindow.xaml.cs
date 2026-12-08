using System;
using System.Windows;
using System.Windows.Controls;
using ПР3_Цыдыпова_С_ПР_24._101.Pages;

namespace ПР3_Цыдыпова_С_ПР_24._101
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            FrmMain.Navigate(new Autho());
        }

        // Выход из личного кабинета
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.Navigate(new Autho());
        }

        // Обновление верхней панели
        private void FrmMain_ContentRendered(object sender, EventArgs e)
        {
            if (FrmMain.Content is Autho)
            {
                btnBack.Visibility = Visibility.Hidden;
                txtPageTitle.Visibility = Visibility.Collapsed;
            }
            else if (FrmMain.Content is Client)
            {
                btnBack.Content = "Выйти";
                btnBack.Visibility = Visibility.Visible;
                txtPageTitle.Visibility = Visibility.Visible;
            }
            else
            {
                btnBack.Visibility = Visibility.Visible;
                txtPageTitle.Visibility = Visibility.Collapsed;
            }
        }
    }
}