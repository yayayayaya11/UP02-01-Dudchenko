using System;
using System.Windows;
using System.Windows.Controls;

namespace BuildStore
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            Loaded += (sender, e) => LoginBox.Focus();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (login.Length == 0 || password.Length == 0)
            {
                Dialogs.Warning("Введите логин и пароль. Оба поля обязательны для заполнения.", "Не заполнены поля");
                return;
            }

            try
            {
                User user = Db.Login(login, password);
                if (user == null)
                {
                    Dialogs.Error("Пользователь с таким логином и паролем не найден.\n" +
                                  "Проверьте раскладку клавиатуры и регистр символов и повторите ввод.", "Ошибка входа");
                    PasswordBox.Clear();
                    PasswordBox.Focus();
                    return;
                }
                Session.SignIn(user);
                MainWindow.Instance.Open(new ProductsPage());
            }
            catch (Exception ex)
            {
                Dialogs.DbError(ex);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Session.SignInAsGuest();
            MainWindow.Instance.Open(new ProductsPage());
        }
    }
}
