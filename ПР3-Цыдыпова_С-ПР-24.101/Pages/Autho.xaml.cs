using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ПР3_Цыдыпова_С_ПР_24._101.Services;

namespace ПР3_Цыдыпова_С_ПР_24._101.Pages
{
    public partial class Autho : Page
    {
        private int failedAttempts = 0;
        private int lockoutCount = 0;
        private int remainingSeconds;
        private DispatcherTimer lockoutTimer;

        public Autho()
        {
            InitializeComponent();

            lockoutTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            lockoutTimer.Tick += LockoutTimer_Tick;
        }

        // Проверка рабочего времени
        private bool IsWorkingTime()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            return now >= TimeSpan.FromHours(10) &&
                   now <= TimeSpan.FromHours(19);
        }

        // Показ и скрытие пароля
        private void chkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            txtbPasswordVisible.Text = pswbPassword.Password;
            pswbPassword.Visibility = Visibility.Collapsed;
            txtbPasswordVisible.Visibility = Visibility.Visible;
        }

        private void chkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            pswbPassword.Password = txtbPasswordVisible.Text;
            txtbPasswordVisible.Visibility = Visibility.Collapsed;
            pswbPassword.Visibility = Visibility.Visible;
        }

        // Вход гостем
        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            if (!IsWorkingTime())
            {
                MessageBox.Show("Доступ запрещен. Рабочее время системы: с 10:00 до 19:00");
                return;
            }

            NavigationService.Navigate(new Client());
        }

        // Генерация CAPTCHA
        private void GenerateCaptcha()
        {
            txtBlockCaptcha.Visibility = Visibility.Visible;
            txtBlockCaptchaText.Visibility = Visibility.Visible;
            txtbCaptcha.Visibility = Visibility.Visible;
            btnRefreshCaptcha.Visibility = Visibility.Visible;

            txtBlockCaptchaText.Text = CaptchaGenerator.GenerateCaptchaText(6);
            txtBlockCaptchaText.TextDecorations = TextDecorations.Strikethrough;
        }

        private void btnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            txtbCaptcha.Clear();
        }

        // Запись попытки входа
        private void SaveLoginAttempt(string login, bool isSuccess, string failReason)
        {
            try
            {
                using (var db = new HousingManagementDBEntities())
                {
                    db.LoginHistory.Add(new LoginHistory
                    {
                        UserLogin = login,
                        AttemptTime = DateTime.Now,
                        IsSuccess = isSuccess,
                        FailReason = failReason
                    });

                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка записи истории входов: " + ex.Message);
            }
        }

        // Регистрация неудачной попытки
        private void RegisterFailedAttempt()
        {
            failedAttempts++;

            if (failedAttempts < 3)
            {
                MessageBox.Show("Вы ввели данные неверно!");
                GenerateCaptcha();

                txtBlockAttempts.Text = "Осталось попыток: " + (3 - failedAttempts);
                txtBlockAttempts.Visibility = Visibility.Visible;

                if (failedAttempts == 2)
                    txtbCaptcha.Clear();
            }
            else
            {
                MessageBox.Show("Превышено количество попыток входа!");
                StartLockout();
            }
        }

        // Запуск блокировки
        private void StartLockout()
        {
            lockoutCount++;
            remainingSeconds = lockoutCount == 1 ? 30 :
                               lockoutCount == 2 ? 60 : 180;

            SetLoginControlsEnabled(false);

            txtBlockTimer.Text =
                $"Превышено число попыток. Повторный ввод доступен через: {remainingSeconds} сек.";
            txtBlockTimer.Visibility = Visibility.Visible;

            lockoutTimer.Start();
        }

        // Включение и отключение элементов авторизации
        private void SetLoginControlsEnabled(bool enabled)
        {
            txtbLogin.IsEnabled = enabled;
            pswbPassword.IsEnabled = enabled;
            txtbPasswordVisible.IsEnabled = enabled;
            chkShowPassword.IsEnabled = enabled;
            txtbCaptcha.IsEnabled = enabled;
            btnEnter.IsEnabled = enabled;
            btnRefreshCaptcha.IsEnabled = enabled;
        }

        // Обратный отсчёт блокировки
        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            if (remainingSeconds > 0)
            {
                txtBlockTimer.Text =
                    $"Превышено число попыток. Повторный ввод доступен через: {remainingSeconds} сек.";
                return;
            }

            lockoutTimer.Stop();
            txtBlockTimer.Visibility = Visibility.Collapsed;
            SetLoginControlsEnabled(true);
            ResetCaptcha();
        }

        // Сброс CAPTCHA
        public void ResetCaptcha()
        {
            failedAttempts = 0;

            txtBlockCaptcha.Visibility = Visibility.Collapsed;
            txtBlockCaptchaText.Visibility = Visibility.Collapsed;
            txtbCaptcha.Visibility = Visibility.Collapsed;
            btnRefreshCaptcha.Visibility = Visibility.Collapsed;
            txtBlockAttempts.Visibility = Visibility.Collapsed;

            txtbCaptcha.Clear();
            txtBlockCaptchaText.Text = "";
            txtBlockAttempts.Text = "";
        }

        // Авторизация
        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            string login = txtbLogin.Text.Trim();
            string password = chkShowPassword.IsChecked == true
                ? txtbPasswordVisible.Text
                : pswbPassword.Password;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            if (failedAttempts > 0 &&
                txtbCaptcha.Text.Trim() != txtBlockCaptchaText.Text)
            {
                SaveLoginAttempt(login, false, "Неверная CAPTCHA");
                RegisterFailedAttempt();
                txtbCaptcha.Clear();
                return;
            }

            try
            {
                using (var db = new HousingManagementDBEntities())
                {
                    string passwordHash = Hash.HashPassword(password);

                    var user = db.Users.FirstOrDefault(x =>
                        x.Login == login && x.PasswordHash == passwordHash);

                    if (user == null)
                    {
                        SaveLoginAttempt(login, false, "Неверный логин или пароль");
                        RegisterFailedAttempt();
                        txtbCaptcha.Clear();
                        return;
                    }

                    if (!IsWorkingTime())
                    {
                        SaveLoginAttempt(login, false, "Попытка входа в нерабочее время");
                        MessageBox.Show("Доступ запрещен. Рабочее время системы: с 10:00 до 19:00");
                        return;
                    }

                    SaveLoginAttempt(login, true, null);

                    string role = user.Roles.RoleName;
                    MessageBox.Show("Вы вошли под: " + role);

                    LoadPage(role, user);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при авторизации: " + ex.Message);
            }
        }

        // Переход на главную страницу
        private void LoadPage(string role, Users user)
        {
            ResetCaptcha();
            NavigationService.Navigate(new Client(user, role));
        }
    }
}