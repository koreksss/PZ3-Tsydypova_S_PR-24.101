using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;
using ПР3_Цыдыпова_С_ПР_24._101.Services;

namespace ПР3_Цыдыпова_С_ПР_24._101.Pages
{
    public partial class Autho : Page
    {
        private int failedAttempts = 0;
        private int lockoutCount = 0;
        private DispatcherTimer lockoutTimer;
        private int remainingSeconds;

        public Autho()
        {
            InitializeComponent();

            lockoutTimer = new DispatcherTimer();
            lockoutTimer.Interval = TimeSpan.FromSeconds(1);
            lockoutTimer.Tick += LockoutTimer_Tick;
        }

        // Показ пароля
        private void chkShowPassword_Checked(object sender, RoutedEventArgs e)
        {
            txtbPasswordVisible.Text = pswbPassword.Password;
            pswbPassword.Visibility = Visibility.Collapsed;
            txtbPasswordVisible.Visibility = Visibility.Visible;
        }

        // Скрытие пароля
        private void chkShowPassword_Unchecked(object sender, RoutedEventArgs e)
        {
            pswbPassword.Password = txtbPasswordVisible.Text;
            txtbPasswordVisible.Visibility = Visibility.Collapsed;
            pswbPassword.Visibility = Visibility.Visible;
        }

        // Вход гостем
        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Client());
        }

        // Генерация CAPTCHA
        private void GenerateCaptcha()
        {
            txtBlockCaptcha.Visibility = Visibility.Visible;
            txtBlockCaptchaText.Visibility = Visibility.Visible;
            txtbCaptcha.Visibility = Visibility.Visible;
            btnRefreshCaptcha.Visibility = Visibility.Visible;

            string captchaText = CaptchaGenerator.GenerateCaptchaText(6);

            txtBlockCaptchaText.Text = captchaText;
            txtBlockCaptchaText.TextDecorations = TextDecorations.Strikethrough;
        }

        // Обновление CAPTCHA
        private void btnRefreshCaptcha_Click(object sender, RoutedEventArgs e)
        {
            GenerateCaptcha();
            txtbCaptcha.Clear();
        }

        // Сохранение попытки входа в LoginHistory
        private void SaveLoginAttempt(string login, bool isSuccess, string failReason)
        {
            try
            {
                using (var db = new HousingManagementDBEntities())
                {
                    var attempt = new LoginHistory
                    {
                        UserLogin = login,
                        AttemptTime = DateTime.Now,
                        IsSuccess = isSuccess,
                        FailReason = failReason
                    };

                    db.LoginHistory.Add(attempt);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка записи истории входов: " + ex.Message);
            }
        }

        // Ошибка авторизации
        private void RegisterFailedAttempt()
        {
            failedAttempts++;

            if (failedAttempts == 1)
            {
                MessageBox.Show("Вы ввели логин или пароль неверно!");

                GenerateCaptcha();

                txtBlockAttempts.Text = "Осталось попыток: 2";
                txtBlockAttempts.Visibility = Visibility.Visible;
            }
            else if (failedAttempts == 2)
            {
                MessageBox.Show("Вы ввели данные неверно!");

                GenerateCaptcha();
                txtbCaptcha.Clear();

                txtBlockAttempts.Text = "Осталось попыток: 1";
                txtBlockAttempts.Visibility = Visibility.Visible;
            }
            else if (failedAttempts >= 3)
            {
                MessageBox.Show("Превышено количество попыток входа!");

                StartLockout();
            }
        }

        // Запуск нарастающей блокировки
        private void StartLockout()
        {
            lockoutCount++;

            if (lockoutCount == 1)
            {
                remainingSeconds = 30;
            }
            else if (lockoutCount == 2)
            {
                remainingSeconds = 60;
            }
            else
            {
                remainingSeconds = 180;
            }

            txtbLogin.IsEnabled = false;
            pswbPassword.IsEnabled = false;
            txtbPasswordVisible.IsEnabled = false;
            chkShowPassword.IsEnabled = false;
            txtbCaptcha.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnRefreshCaptcha.IsEnabled = false;

            txtBlockTimer.Text =
                "Превышено число попыток. Повторный ввод доступен через: "
                + remainingSeconds + " сек.";

            txtBlockTimer.Visibility = Visibility.Visible;

            lockoutTimer.Start();
        }

        // Обратный отсчёт
        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            if (remainingSeconds > 0)
            {
                txtBlockTimer.Text =
                    $"Превышено число попыток. Повторный ввод доступен через: {remainingSeconds} сек.";
            }
            else
            {
                lockoutTimer.Stop();

                txtBlockTimer.Visibility = Visibility.Collapsed;

                txtbLogin.IsEnabled = true;
                pswbPassword.IsEnabled = true;
                txtbPasswordVisible.IsEnabled = true;
                chkShowPassword.IsEnabled = true;
                txtbCaptcha.IsEnabled = true;
                btnEnter.IsEnabled = true;
                btnRefreshCaptcha.IsEnabled = true;

                failedAttempts = 0;

                ResetCaptcha();
            }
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

            // Проверка CAPTCHA после первой ошибки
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
                        x.Login == login &&
                        x.PasswordHash == passwordHash);

                    if (user != null)
                    {
                        SaveLoginAttempt(login, true, null);

                        string role = user.Roles.RoleName;

                        MessageBox.Show("Вы вошли под: " + role);

                        LoadPage(role, user);
                    }
                    else
                    {
                        SaveLoginAttempt(login, false, "Неверный логин или пароль");

                        RegisterFailedAttempt();
                        txtbCaptcha.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при авторизации: " + ex.Message);
            }
        }

        // Переход на страницу пользователя
        private void LoadPage(string role, Users user)
        {
            ResetCaptcha();

            NavigationService.Navigate(new Client(user, role));
        }
    }
}