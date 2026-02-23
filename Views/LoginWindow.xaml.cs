using OOO_Posuda.Helpers;
using OOO_Posuda.Services;
using OOO_Posuda.Views;
using System;
using System.Windows;
using System.Windows.Threading;

namespace OOO_Posuda.Views
{
    public partial class LoginWindow : Window
    {
        private DatabaseService _dbService;
        private int _failedAttempts = 0;
        private DateTime? _blockUntil = null;
        private DispatcherTimer _timer = new DispatcherTimer();
        private string _currentCaptcha = "";

        public LoginWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (_blockUntil.HasValue && _blockUntil.Value > DateTime.Now)
            {
                int secondsLeft = (int)(_blockUntil.Value - DateTime.Now).TotalSeconds;
                MessageBox.Show($"Система заблокирована. Подождите {secondsLeft} секунд.",
                              "Блокировка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Warning);
                return;
            }

            if (_failedAttempts >= 2)
            {
                if (!ValidateCaptcha())
                {
                    GenerateCaptcha();
                    MessageBox.Show("Неверный код с картинки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = _dbService.GetUserByLogin(login, password);

            if (user != null)
            {
                Session.CurrentUser = user;

                MessageBox.Show($"Добро пожаловать, {Session.UserFullName}!",
                              "Успешный вход",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                var productsWindow = new ProductsWindow();
                productsWindow.Show();
                this.Close();
            }
            else
            {
                _failedAttempts++;

                if (_failedAttempts >= 2)
                {
                    ShowCaptcha();
                }

                if (_failedAttempts >= 3)
                {
                    _blockUntil = DateTime.Now.AddSeconds(10);
                    StartBlockTimer();
                    MessageBox.Show("Слишком много неудачных попыток. Система заблокирована на 10 секунд.",
                                  "Блокировка",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                GenerateCaptcha();
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;

            var productsWindow = new ProductsWindow();
            productsWindow.Show();
            this.Close();
        }

        private void ShowCaptcha()
        {
            CaptchaPanel.Visibility = Visibility.Visible;
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random rand = new Random();

            char[] captchaChars = new char[4];
            for (int i = 0; i < 4; i++)
            {
                captchaChars[i] = chars[rand.Next(chars.Length)];
            }

            _currentCaptcha = new string(captchaChars);

            string distortedText = "";
            foreach (char c in captchaChars)
            {
                if (rand.Next(2) == 0)
                    distortedText += c.ToString().ToUpper();
                else
                    distortedText += c.ToString().ToLower();
            }

            CaptchaTextBlock.Text = distortedText;
            CaptchaInputTextBox.Text = "";
        }

        private bool ValidateCaptcha()
        {
            string input = CaptchaInputTextBox.Text.Trim().ToUpper();
            return input == _currentCaptcha.ToUpper();
        }

        private void StartBlockTimer()
        {
            TimerTextBlock.Visibility = Visibility.Visible;
            LoginButton.IsEnabled = false;
            GuestButton.IsEnabled = false;

            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (_blockUntil.HasValue)
            {
                int secondsLeft = (int)(_blockUntil.Value - DateTime.Now).TotalSeconds;

                if (secondsLeft <= 0)
                {
                    _timer.Stop();
                    TimerTextBlock.Visibility = Visibility.Collapsed;
                    LoginButton.IsEnabled = true;
                    GuestButton.IsEnabled = true;
                    _blockUntil = null;
                }
                else
                {
                    TimerTextBlock.Text = $"Подождите {secondsLeft} секунд";
                }
            }
        }
    }
}