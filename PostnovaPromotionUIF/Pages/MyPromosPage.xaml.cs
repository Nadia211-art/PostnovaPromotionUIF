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
    /// Логика взаимодействия для MyPromosPage.xaml
    /// </summary>
    public partial class MyPromosPage : Page
    {
        // Класс для данных промо-акции
        public class PromoAction
        {
            public string Name { get; set; }
            public string Type { get; set; }
            public string Location { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public string Duration { get; set; }
            public string Status { get; set; }
            public decimal Salary { get; set; }
            public Brush StatusColor { get; set; }
        }

        private List<PromoAction> allPromoActions;
        private List<PromoAction> filteredPromoActions;

        public MyPromosPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Инициализация после полной загрузки страницы
            ApplyFilters();
        }

        private void LoadData()
        {
            // Статичные данные промо-акций
            allPromoActions = new List<PromoAction>
            {
                new PromoAction
                {
                    Name = "Акция Coca-Cola",
                    Type = "Дегустация",
                    Location = "ТРЦ 'Мега'",
                    StartDate = new DateTime(2024, 3, 10),
                    EndDate = new DateTime(2024, 3, 12),
                    Duration = "3 дня",
                    Status = "Завершена",
                    StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7F8C8D")),
                    Salary = 4500
                },
                new PromoAction
                {
                    Name = "Раздача листовок Pepsi",
                    Type = "Раздача листовок",
                    Location = "Центральный парк",
                    StartDate = new DateTime(2024, 2, 20),
                    EndDate = new DateTime(2024, 2, 21),
                    Duration = "2 дня",
                    Status = "Завершена",
                    StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7F8C8D")),
                    Salary = 1800
                },
                new PromoAction
                {
                    Name = "Опрос Samsung",
                    Type = "Опрос",
                    Location = "ТЦ 'Афимолл'",
                    StartDate = new DateTime(2024, 4, 5),
                    EndDate = new DateTime(2024, 4, 7),
                    Duration = "3 дня",
                    Status = "В процессе",
                    StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F39C12")),
                    Salary = 5000
                },
                new PromoAction
                {
                    Name = "Презентация iPhone 15",
                    Type = "Презентация товара",
                    Location = "ТРК 'РИО'",
                    StartDate = new DateTime(2024, 5, 1),
                    EndDate = new DateTime(2024, 5, 3),
                    Duration = "3 дня",
                    Status = "Запланирована",
                    StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498DB")),
                    Salary = 6000
                },
                new PromoAction
                {
                    Name = "Новогодняя акция",
                    Type = "Проведение праздников",
                    Location = "Улица Арбат",
                    StartDate = new DateTime(2023, 12, 28),
                    EndDate = new DateTime(2023, 12, 31),
                    Duration = "4 дня",
                    Status = "Завершена",
                    StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7F8C8D")),
                    Salary = 8000
                },
                new PromoAction
                {
                    Name = "Дегустация кофе Jardin",
                    Type = "Дегустация",
                    Location = "ТРЦ 'Мега'",
                    StartDate = new DateTime(2024, 1, 15),
                    EndDate = new DateTime(2024, 1, 17),
                    Duration = "3 дня",
                    Status = "Завершена",
                    StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7F8C8D")),
                    Salary = 3500
                },
                new PromoAction
                {
                    Name = "Акция Lipton",
                    Type = "Дегустация",
                    Location = "ТРЦ 'Мега'",
                    StartDate = new DateTime(2024, 6, 10),
                    EndDate = new DateTime(2024, 6, 12),
                    Duration = "3 дня",
                    Status = "Запланирована",
                    StatusColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3498DB")),
                    Salary = 4800
                }
            };
        }

        private void ApplyFilters()
        {
            try
            {
                // Проверка на null для ComboBox и их SelectedItem
                if (TypeFilterComboBox == null || LocationFilterComboBox == null)
                {
                    return;
                }

                // Получаем выбранные значения с проверкой на null
                string selectedType = "Все типы";
                string selectedLocation = "Все места";

                if (TypeFilterComboBox.SelectedItem != null)
                {
                    var typeItem = TypeFilterComboBox.SelectedItem as ComboBoxItem;
                    if (typeItem != null && typeItem.Content != null)
                    {
                        selectedType = typeItem.Content.ToString();
                    }
                }

                if (LocationFilterComboBox.SelectedItem != null)
                {
                    var locationItem = LocationFilterComboBox.SelectedItem as ComboBoxItem;
                    if (locationItem != null && locationItem.Content != null)
                    {
                        selectedLocation = locationItem.Content.ToString();
                    }
                }

                // Применяем фильтры
                filteredPromoActions = new List<PromoAction>(allPromoActions);

                // Фильтр по типу
                if (selectedType != "Все типы")
                {
                    filteredPromoActions = filteredPromoActions
                        .Where(p => p.Type.Equals(selectedType, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                // Фильтр по месту
                if (selectedLocation != "Все места")
                {
                    filteredPromoActions = filteredPromoActions
                        .Where(p => p.Location.Contains(selectedLocation) ||
                                   p.Location.Equals(selectedLocation, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                // Сортировка по дате начала (от новых к старым)
                filteredPromoActions = filteredPromoActions
                    .OrderByDescending(p => p.StartDate)
                    .ToList();

                // Обновляем DataGrid
                PromoActionsGrid.ItemsSource = null;
                PromoActionsGrid.ItemsSource = filteredPromoActions;

                // Обновляем статистику
                UpdateStatistics();

                // Показываем сообщение, если нет данных
                if (NoDataMessage != null)
                {
                    NoDataMessage.Visibility = filteredPromoActions.Count == 0 ?
                        Visibility.Visible : Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
        }

        private void UpdateStatistics()
        {
            if (filteredPromoActions == null)
            {
                filteredPromoActions = new List<PromoAction>();
            }

            int totalCount = filteredPromoActions.Count;
            int completedCount = filteredPromoActions.Count(p => p.Status == "Завершена");
            decimal totalSalary = filteredPromoActions.Sum(p => p.Salary);

            // Обновляем текстовые блоки статистики
            if (TotalCountText != null)
                TotalCountText.Text = totalCount.ToString();

            if (CompletedCountText != null)
                CompletedCountText.Text = completedCount.ToString();

            if (TotalSalaryText != null)
                TotalSalaryText.Text = $"{totalSalary:N0} руб.";
        }

        // Обработчик изменения выбора в ComboBox
        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        // Обработчик кнопки сброса фильтров
        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TypeFilterComboBox != null)
                    TypeFilterComboBox.SelectedIndex = 0;

                if (LocationFilterComboBox != null)
                    LocationFilterComboBox.SelectedIndex = 0;

                // Принудительно применяем фильтры
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сбросе фильтров: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
            }
        }
    }
}