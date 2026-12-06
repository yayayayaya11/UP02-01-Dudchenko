using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace BuildStore
{
    public partial class MainWindow : Window
    {
        public static MainWindow Instance { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            Instance = this;
            ShowLogin();
        }

        public void ShowLogin()
        {
            Session.Logout();
            MainFrame.Navigate(new LoginPage());
        }

        public void Open(Page page)
        {
            MainFrame.Navigate(page);
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // переходы выполняются явно
            while (MainFrame.CanGoBack) MainFrame.RemoveBackEntry();

            var page = e.Content as Page;
            string pageTitle = page == null ? "" : page.Title;
            Title = "СтройМатериалы — " + pageTitle;
            TitleText.Text = pageTitle;

            UserText.Text = Session.FullName;
            LogoutButton.Visibility = Session.IsLoggedIn ? Visibility.Visible : Visibility.Collapsed;
            BackButton.Visibility = page is OrdersPage ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Open(new ProductsPage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            ShowLogin();
        }
    }
}
