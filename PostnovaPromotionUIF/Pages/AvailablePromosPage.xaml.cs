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
    /// Логика взаимодействия для AvailablePromosPage.xaml
    /// </summary>
    public partial class AvailablePromosPage : Page
    {
        public class AvailablePromoAction
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Type { get; set; }
            public string Location { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string Duration { get; set; }
            public decimal HourlyRate { get; set; }
            public int RequiredCount { get; set; }
            public int RegisteredCount { get; set; }
            public string Status { get; set; }
            public bool CanRegister { get; set; }
        }

        private List<AvailablePromoAction> availablePromoActions = new List<AvailablePromoAction>();
        private List<int> myRegisteredPromos = new List<int> { 2, 4 }; // ID акций, на которые уже зарегистрирован
        public AvailablePromosPage()
        {
            InitializeComponent();
            LoadData();
            UpdateInfo();
        }

        private void LoadData()
        {
            // Статичные данные
            availablePromoActions = new List<AvailablePromoAction>
            {
                new AvailablePromoAction
                {
                    Id = 1,
                    Name = "Акция Red Bull",
                    Type = "Дегустация",
                    Location = "ТРЦ 'Мега'",
                    StartDate = DateTime.Now.AddDays(5),
                    EndDate = DateTime.Now.AddDays(7),
                    Duration = "3 дня",
                    HourlyRate = 250,
                    RequiredCount = 10,
                    RegisteredCount = 8,
                    Status = "Доступна",
                    CanRegister = true
                },
                new AvailablePromoAction
                {
                    Id = 2,
                    Name = "Раздача листовок Adidas",
                    Type = "Раздача листовок",
                    Location = "Центральный парк",
                    StartDate = DateTime.Now.AddDays(3),
                    EndDate = DateTime.Now.AddDays(4),
                    Duration = "2 дня",
                    HourlyRate = 200,
                    RequiredCount = 15,
                    RegisteredCount = 15,
                    Status = "Набрана",
                    CanRegister = false
                },
                new AvailablePromoAction
                {
                    Id = 3,
                    Name = "Опрос Яндекс",
                    Type = "Опрос",
                    Location = "ТЦ 'Афимолл'",
                    StartDate = DateTime.Now.AddDays(10),
                    EndDate = DateTime.Now.AddDays(12),
                    Duration = "3 дня",
                    HourlyRate = 300,
                    RequiredCount = 8,
                    RegisteredCount = 5,
                    Status = "Доступна",
                    CanRegister = true
                },
                new AvailablePromoAction
                {
                    Id = 4,
                    Name = "Презентация Xiaomi",
                    Type = "Презентация товара",
                    Location = "ТРК 'РИО'",
                    StartDate = DateTime.Now.AddDays(2),
                    EndDate = DateTime.Now.AddDays(4),
                    Duration = "3 дня",
                    HourlyRate = 280,
                    RequiredCount = 12,
                    RegisteredCount = 12,
                    Status = "Набрана",
                    CanRegister = false
                },
                new AvailablePromoAction
                {
                    Id = 5,
                    Name = "Летний фестиваль",
                    Type = "Проведение праздников",
                    Location = "Улица Арбат",
                    StartDate = DateTime.Now.AddDays(20),
                    EndDate = DateTime.Now.AddDays(22),
                    Duration = "3 дня",
                    HourlyRate = 350,
                    RequiredCount = 20,
                    RegisteredCount = 15,
                    Status = "Доступна",
                    CanRegister = true
                },
                new AvailablePromoAction
                {
                    Id = 6,
                    Name = "Дегустация шоколада",
                    Type = "Дегустация",
                    Location = "ТРЦ 'Мега'",
                    StartDate = DateTime.Now.AddDays(1),
                    EndDate = DateTime.Now.AddDays(2),
                    Duration = "2 дня",
                    HourlyRate = 230,
                    RequiredCount = 6,
                    RegisteredCount = 4,
                    Status = "Доступна",
                    CanRegister = true
                }
            };

            // Обновляем статусы
            foreach (var promo in availablePromoActions)
            {
                // Проверяем, можно ли регистрироваться
                bool isAvailable = promo.StartDate > DateTime.Now &&
                                  promo.RegisteredCount < promo.RequiredCount &&
                                  !myRegisteredPromos.Contains(promo.Id);

                promo.CanRegister = isAvailable;

                if (!isAvailable && promo.RegisteredCount >= promo.RequiredCount)
                {
                    promo.Status = "Набрана";
                }
            }

            // Сортировка по дате начала
            availablePromoActions = availablePromoActions
                .OrderBy(p => p.StartDate)
                .ToList();

            AvailablePromosGrid.ItemsSource = availablePromoActions;
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            int promoId = (int)button.Tag;

            // Находим акцию
            var promo = availablePromoActions.FirstOrDefault(p => p.Id == promoId);

            if (promo != null && promo.CanRegister)
            {
                // Регистрируемся
                myRegisteredPromos.Add(promoId);
                promo.RegisteredCount++;

                // Обновляем статус
                if (promo.RegisteredCount >= promo.RequiredCount)
                {
                    promo.Status = "Набрана";
                    promo.CanRegister = false;
                }

                // Обновляем DataGrid
                AvailablePromosGrid.Items.Refresh();

                MessageBox.Show($"Вы успешно зарегистрировались на акцию: {promo.Name}\n" +
                               $"Дата начала: {promo.StartDate:dd.MM.yyyy}\n" +
                               $"Место: {promo.Location}",
                               "Регистрация успешна",
                               MessageBoxButton.OK,
                               MessageBoxImage.Information);

                UpdateInfo();
            }
        }

        private void UpdateInfo()
        {
            int availableCount = availablePromoActions.Count(p => p.CanRegister);
            int myRegistrations = myRegisteredPromos.Count;

            InfoTextBlock.Text = $"Доступно для регистрации: {availableCount} акций | " +
                                $"Ваших регистраций: {myRegistrations}";

            if (availableCount == 0)
            {
                InfoTextBlock.Text += "\n\nВ настоящее время нет доступных акций для регистрации.";
            }
        }
    }
}
