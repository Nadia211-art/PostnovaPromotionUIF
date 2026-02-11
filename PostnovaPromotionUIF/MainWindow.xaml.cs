using PostnovaPromotionUIF.Pages;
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

namespace PostnovaPromotionUIF
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new AuthPage());
        }

        private void AuthorizationBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AuthPage());
        }

        private void RegistrationBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new RegisterPage());
        }

        private void MyActionsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MyPromosPage());
        }

        private void AvailableActionsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new AvailablePromosPage());
        }

        private void PenaltiesBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PenaltiesPage());
        }
    }
}
