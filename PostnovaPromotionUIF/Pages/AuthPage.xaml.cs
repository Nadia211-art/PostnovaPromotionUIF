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

namespace PostnovaPromotionUIF.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;
            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString();

            // Статичная проверка (для демо)
            if (login == "promo" && password == "123" && role == "Промоутер")
            {
                AuthStatus.Text = "Успешный вход как Промоутер!";
                // Здесь можно перейти на основную страницу промоутера
            }
            else if (role == "Супервайзер" || role == "Менеджер")
            {
                AuthStatus.Text = "Форма-заглушка для " + role;
            }
            else
            {
                AuthStatus.Text = "Неверный логин или пароль";
            }
        }
    }
}
