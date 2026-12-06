using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BuildStore
{
    public partial class OrdersPage : Page
    {
        private bool isDataLoaded;

        public OrdersPage()
        {
            InitializeComponent();
            // Добавлять, редактировать и удалять заказы может только администратор
            AddButton.Visibility = Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (isDataLoaded) return;
            isDataLoaded = true;
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                List<Order> orders = Db.GetOrders();
                OrdersList.ItemsSource = orders;
                EmptyText.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                Dialogs.DbError(ex);
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(0);
        }

        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!Session.IsAdmin) return;
            var order = (sender as FrameworkElement).DataContext as Order;
            if (order != null) OpenEditor(order.OrderId);
        }

        private void OpenEditor(int orderId)
        {
            var window = new OrderEditWindow(orderId) { Owner = Window.GetWindow(this) };
            if (window.LoadFailed) return;
            if (window.ShowDialog() == true) LoadOrders();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var order = (sender as FrameworkElement).DataContext as Order;
            if (order == null) return;

            if (!Dialogs.Confirm("Удалить заказ «" + order.ArticleText + "» от " + order.OrderDate.ToString("dd.MM.yyyy") +
                                 "?\nЭто действие необратимо.", "Подтверждение удаления"))
                return;
            try
            {
                Db.DeleteOrder(order.OrderId);
                LoadOrders();
            }
            catch (Exception ex)
            {
                Dialogs.DbError(ex);
            }
        }
    }
}
