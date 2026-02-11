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
    /// Логика взаимодействия для PenaltiesPage.xaml
    /// </summary>
    public partial class PenaltiesPage : Page
    {
        public class Penalty
        {
            public int Id { get; set; }
            public string PromoName { get; set; }
            public DateTime PromoDate { get; set; }
            public string ViolationType { get; set; }
            public string Description { get; set; }
            public DateTime PenaltyDate { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; }
        }

        private List<Penalty> penalties = new List<Penalty>();
        public PenaltiesPage()
        {
            InitializeComponent();
            LoadData();
            UpdateSummary();
        }

        private void LoadData()
        {
            // Статичные данные
            penalties = new List<Penalty>
            {
                new Penalty
                {
                    Id = 1,
                    PromoName = "Акция Coca-Cola",
                    PromoDate = new DateTime(2024, 3, 10),
                    ViolationType = "Опоздание",
                    Description = "Опоздание на работу на 30 минут",
                    PenaltyDate = new DateTime(2024, 3, 11),
                    Amount = 500,
                    Status = "Не оплачен"
                },
                new Penalty
                {
                    Id = 2,
                    PromoName = "Раздача листовок Pepsi",
                    PromoDate = new DateTime(2024, 2, 20),
                    ViolationType = "Ненадлежащий внешний вид",
                    Description = "Несоответствие форменной одежды",
                    PenaltyDate = new DateTime(2024, 2, 21),
                    Amount = 300,
                    Status = "Оплачен"
                },
                new Penalty
                {
                    Id = 3,
                    PromoName = "Акция Coca-Cola",
                    PromoDate = new DateTime(2024, 3, 10),
                    ViolationType = "Ранний уход",
                    Description = "Уход с рабочего места за 15 минут до окончания смены",
                    PenaltyDate = new DateTime(2024, 3, 12),
                    Amount = 400,
                    Status = "Не оплачен"
                },
                new Penalty
                {
                    Id = 4,
                    PromoName = "Новогодняя акция",
                    PromoDate = new DateTime(2023, 12, 28),
                    ViolationType = "Отсутствие на рабочем месте",
                    Description = "Отсутствие в течение 1 часа без уважительной причины",
                    PenaltyDate = new DateTime(2023, 12, 29),
                    Amount = 1000,
                    Status = "Оплачен"
                },
                new Penalty
                {
                    Id = 5,
                    PromoName = "Дегустация кофе",
                    PromoDate = new DateTime(2024, 1, 15),
                    ViolationType = "Невыполнение обязанностей",
                    Description = "Неактивная работа с клиентами",
                    PenaltyDate = new DateTime(2024, 1, 16),
                    Amount = 600,
                    Status = "Не оплачен"
                }
            };

            // Сортировка по дате штрафа
            penalties = penalties
                .OrderByDescending(p => p.PenaltyDate)
                .ToList();

            PenaltiesGrid.ItemsSource = penalties;

            // Обновляем информацию о количестве штрафов
            TotalPenaltiesText.Text = $"{penalties.Count} штрафов";
        }

        private void UpdateSummary()
        {
            decimal totalAmount = penalties.Sum(p => p.Amount);
            decimal paidAmount = penalties.Where(p => p.Status == "Оплачен").Sum(p => p.Amount);
            decimal toPayAmount = totalAmount - paidAmount;

            TotalAmountText.Text = $"{totalAmount} руб.";
            PaidAmountText.Text = $"{paidAmount} руб.";
            ToPayAmountText.Text = $"{toPayAmount} руб.";
        }

        private void CalculateTotal_Click(object sender, RoutedEventArgs e)
        {
            // Пересчитываем суммы
            UpdateSummary();

            MessageBox.Show($"Общая сумма штрафов пересчитана.\n" +
                           $"Всего штрафов: {penalties.Count}\n" +
                           $"Общая сумма: {penalties.Sum(p => p.Amount)} руб.\n" +
                           $"К оплате: {penalties.Where(p => p.Status == "Не оплачен").Sum(p => p.Amount)} руб.",
                           "Расчет завершен",
                           MessageBoxButton.OK,
                           MessageBoxImage.Information);

        }
    }
}
