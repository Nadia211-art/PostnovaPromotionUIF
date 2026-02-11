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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        // Статичный список уже зарегистрированных промоутеров (для проверки дубликатов)
        private static System.Collections.Generic.List<string> registeredPromoters =
            new System.Collections.Generic.List<string>
            {
                "ivanov@mail.ru",
                "petrov@gmail.com",
                "promo1@example.com"
            };

        public RegisterPage()
        {

            InitializeComponent();
            BirthDatePicker.SelectedDate = DateTime.Now.AddYears(-20);
        }

        private void CleanBtn_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            RegisterStatus.Text = "";
        }

        private void ClearForm()
        {
            FullNameBox.Text = "";
            PhoneBox.Text = "";
            EmailBox.Text = "";
            LoginBox.Text = "";
            PasswordBox.Password = "";
            ConfirmPasswordBox.Password = "";
            BirthDatePicker.SelectedDate = DateTime.Now.AddYears(-20);
        }
        private void RegBtn_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text.Trim();
            string login = LoginBox.Text.Trim();

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(FullNameBox.Text) ||
                string.IsNullOrEmpty(PhoneBox.Text) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(login))
            {
                RegisterStatus.Text = "Заполните все обязательные поля!";
                RegisterStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // Проверка email
            if (!email.Contains("@"))
            {
                RegisterStatus.Text = "Введите корректный email адрес!";
                RegisterStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // Проверка на дубликат
            if (registeredPromoters.Contains(email.ToLower()))
            {
                RegisterStatus.Text = "Промоутер с таким email уже зарегистрирован!";
                RegisterStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // Проверка пароля
            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                RegisterStatus.Text = "Пароли не совпадают!";
                RegisterStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (PasswordBox.Password.Length < 6)
            {
                RegisterStatus.Text = "Пароль должен содержать минимум 6 символов!";
                RegisterStatus.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            // Регистрация успешна
            registeredPromoters.Add(email.ToLower());

            RegisterStatus.Text = $"Регистрация успешна!\nПромоутер {FullNameBox.Text} зарегистрирован.\nЛогин: {login}\nEmail: {email}";
            RegisterStatus.Foreground = System.Windows.Media.Brushes.Green;

            // Очистка полей после успешной регистрации
            ClearForm();
        }
       
    }
}
