using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ПР3_Цыдыпова_С_ПР_24._101.Services;

namespace ПР3_Цыдыпова_С_ПР_24._101.Pages
{
    public partial class Client : Page
    {
        public Users CurrentUser { get; private set; }
        public string CurrentRole { get; private set; }

        private DispatcherTimer _timer;

        // Конструктор для гостя
        public Client() : this(null, "Guest")
        {
        }

        // Конструктор для пользователя
        public Client(Users user, string role)
        {
            InitializeComponent();

            CurrentUser = user;
            CurrentRole = role;

            if (CurrentUser == null)
            {
                txtFullName.Text = "Не авторизован";
                txtRole.Text = "Гость";
            }
            else
            {
                LoadUserInfo();
                txtRole.Text = CurrentRole;
            }

            UpdateGreeting();
            InitializeTimer();
        }

        // Сборка ФИО
        private string FormatFullName(string lastName, string firstName, string middleName)
        {
            return string.Join(" ", new[] { lastName, firstName, middleName }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        // Загрузка информации о пользователе
        private void LoadUserInfo()
        {
            try
            {
                using (var db = new HousingManagementDBEntities())
                {
                    var resident = db.Residents.FirstOrDefault(
                        x => x.UserID == CurrentUser.UserID);

                    var employee = resident == null
                        ? db.Employees.FirstOrDefault(x => x.UserID == CurrentUser.UserID)
                        : null;

                    string fullName = resident != null
                        ? FormatFullName(resident.LastName, resident.FirstName, resident.MiddleName)
                        : employee != null
                            ? FormatFullName(employee.LastName, employee.FirstName, employee.MiddleName)
                            : "";

                    txtFullName.Text = string.IsNullOrWhiteSpace(fullName)
                        ? "Данные не найдены"
                        : fullName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки информации о пользователе:\n" + ex.Message);
            }
        }

        // Определение приветствия
        private string GetGreeting()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;

            if (now < new TimeSpan(10, 0, 0) || now > new TimeSpan(19, 0, 0))
                return "Здравствуйте";

            if (now <= new TimeSpan(12, 0, 59))
                return "Доброе утро";

            if (now <= new TimeSpan(17, 0, 59))
                return "Добрый день";

            return "Добрый вечер";
        }

        // Обновление приветствия
        private void UpdateGreeting()
        {
            string name = CurrentUser == null ? "гость" : txtFullName.Text;
            txtGreeting.Text = $"{GetGreeting()}, {name}!";
        }

        // Запуск таймера
        private void InitializeTimer()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;
            UpdateTime();
            _timer.Start();

            Unloaded += Client_Unloaded;
        }

        // Обновление страницы каждую секунду
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (DateTime.Now.TimeOfDay >= new TimeSpan(19, 0, 1))
            {
                EndSession();
                return;
            }

            UpdateTime();
            UpdateGreeting();
        }

        // Часы и обратный отсчёт
        private void UpdateTime()
        {
            DateTime now = DateTime.Now;
            txtClock.Text = now.ToString("HH:mm:ss");

            TimeSpan remaining = new TimeSpan(19, 0, 0) - now.TimeOfDay;
            txtCountdown.Text = (remaining < TimeSpan.Zero
                ? TimeSpan.Zero
                : remaining).ToString(@"hh\:mm\:ss");
        }

        // Завершение сеанса
        private void EndSession()
        {
            _timer.Stop();

            if (NavigationService != null)
            {
                NavigationService.Navigate(new Autho());
                MessageBox.Show(
                    "Рабочий день окончен. Сеанс завершен",
                    "Завершение сеанса",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        // Остановка таймера при уходе со страницы
        private void Client_Unloaded(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
        }
    }
}