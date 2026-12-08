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
        public Client()
        {
            InitializeComponent();

            CurrentRole = "Guest";

            txtFullName.Text = "Не авторизован";
            txtRole.Text = "Гость";

            UpdateGreeting();
            InitializeTimer();
        }

        // Конструктор для авторизованного пользователя
        public Client(Users user, string role)
        {
            InitializeComponent();

            CurrentUser = user;
            CurrentRole = role;

            LoadUserInfo();
            InitializeTimer();
        }

        // Получение информации о пользователе
        private void LoadUserInfo()
        {
            try
            {
                using (var db = new HousingManagementDBEntities())
                {
                    string fullName = "";

                    // Поиск пользователя среди жителей
                    var resident = db.Residents.FirstOrDefault(
                        x => x.UserID == CurrentUser.UserID
                    );

                    if (resident != null)
                    {
                        fullName = string.Join(" ", new[]
                        {
                            resident.LastName,
                            resident.FirstName,
                            resident.MiddleName
                        }.Where(s => !string.IsNullOrWhiteSpace(s)));
                    }
                    else
                    {
                        // Поиск пользователя среди сотрудников
                        var employee = db.Employees.FirstOrDefault(
                            x => x.UserID == CurrentUser.UserID
                        );

                        if (employee != null)
                        {
                            fullName = string.Join(" ", new[]
                            {
                                employee.LastName,
                                employee.FirstName,
                                employee.MiddleName
                            }.Where(s => !string.IsNullOrWhiteSpace(s)));
                        }
                    }

                    txtFullName.Text = string.IsNullOrWhiteSpace(fullName)
                        ? "Данные не найдены"
                        : fullName;
                }

                txtRole.Text = CurrentRole;

                UpdateGreeting();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки информации о пользователе:\n\n" + ex.ToString()
                );
            }
        }

        // Определение приветствия по времени суток
        private string GetGreeting()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;

            TimeSpan morningStart = new TimeSpan(10, 0, 0);
            TimeSpan dayStart = new TimeSpan(12, 1, 0);
            TimeSpan eveningStart = new TimeSpan(17, 1, 0);
            TimeSpan workingEnd = new TimeSpan(19, 0, 0);

            if (now >= morningStart && now < dayStart)
            {
                return "Доброе утро";
            }
            else if (now >= dayStart && now < eveningStart)
            {
                return "Добрый день";
            }
            else if (now >= eveningStart && now <= workingEnd)
            {
                return "Добрый вечер";
            }

            return "Здравствуйте";
        }

        // Обновление приветствия
        private void UpdateGreeting()
        {
            string greeting = GetGreeting();

            if (CurrentUser == null)
            {
                txtGreeting.Text = greeting + ", гость!";
            }
            else
            {
                string fullName = txtFullName.Text;
                txtGreeting.Text = greeting + ", " + fullName + "!";
            }
        }

        // Создание и запуск таймера
        private void InitializeTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            UpdateTime();
            _timer.Start();

            Unloaded += Client_Unloaded;
        }

        // Выполнение действий каждую секунду
        private void Timer_Tick(object sender, EventArgs e)
        {
            DateTime currentTime = DateTime.Now;

            // Проверка окончания рабочего дня
            TimeSpan sessionEnd = new TimeSpan(19, 0, 1);

            if (currentTime.TimeOfDay >= sessionEnd)
            {
                EndSession();
                return;
            }

            UpdateTime();
            UpdateGreeting();
        }

        // Обновление часов и обратного отсчёта
        private void UpdateTime()
        {
            DateTime currentTime = DateTime.Now;

            // Текущее время
            txtClock.Text = currentTime.ToString("HH:mm:ss");

            // Время до окончания рабочего дня
            TimeSpan workingEnd = new TimeSpan(19, 0, 0);
            TimeSpan remaining = workingEnd - currentTime.TimeOfDay;

            if (remaining < TimeSpan.Zero)
            {
                remaining = TimeSpan.Zero;
            }

            txtCountdown.Text = remaining.ToString(@"hh\:mm\:ss");
        }

        // Автоматическое завершение сеанса
        private void EndSession()
        {
            if (_timer != null)
            {
                _timer.Stop();
            }

            if (NavigationService != null)
            {
                NavigationService.Navigate(new Autho());

                MessageBox.Show(
                    "Рабочий день окончен. Сеанс завершен",
                    "Завершение сеанса",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
        }

        // Остановка таймера при уходе со страницы
        private void Client_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
            }
        }
    }
}