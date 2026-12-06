using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BuildStore
{
    public partial class ProductsPage : Page
    {
        private List<Product> allProducts = new List<Product>();
        private bool isDataLoaded;

        public ProductsPage()
        {
            InitializeComponent();

            SortBox.ItemsSource = new[]
            {
                "Без сортировки",
                "Количество на складе: по возрастанию", "Количество на складе: по убыванию",
                "Цена: по возрастанию", "Цена: по убыванию",
                "Скидка: по возрастанию", "Скидка: по убыванию"
            };
            SortBox.SelectedIndex = 0;

            FilterBox.ItemsSource = new[] { "Все производители" };
            FilterBox.SelectedIndex = 0;

            // Гость и клиент видят только список; остальным доступны поиск, сортировка, фильтр
            ToolPanel.Visibility = Session.CanSearch ? Visibility.Visible : Visibility.Collapsed;
            AddButton.Visibility = Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrdersButton.Visibility = Session.CanSearch ? Visibility.Visible : Visibility.Collapsed;

            // Поиск, сортировка и фильтр работают в реальном времени и совместно
            SearchBox.TextChanged += (sender, e) => ApplyFilters();
            SortBox.SelectionChanged += (sender, e) => ApplyFilters();
            FilterBox.SelectionChanged += (sender, e) => ApplyFilters();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (isDataLoaded) return;
            isDataLoaded = true;
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                allProducts = Db.GetProducts();
                string selected = FilterBox.SelectedItem as string;
                FilterBox.ItemsSource = new[] { "Все производители" }.Concat(allProducts.Select(p => p.ManufacturerName).Distinct().OrderBy(n => n)).ToList();
                FilterBox.SelectedItem = selected;
                if (FilterBox.SelectedIndex < 0) FilterBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                allProducts = new List<Product>();
                Dialogs.DbError(ex);
            }
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<Product> query = allProducts;

            if (Session.CanSearch)
            {
                // Поиск: каждое слово должно встретиться в любом из текстовых полей товара
                string[] words = SearchBox.Text.ToLower(Product.Ru).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string word in words)
                {
                    string w = word;
                    query = query.Where(p => p.SearchText.Contains(w));
                }

                if (FilterBox.SelectedIndex > 0)
                    query = query.Where(p => p.ManufacturerName == (string)FilterBox.SelectedItem);

                switch (SortBox.SelectedIndex)
                {
                    case 1: query = query.OrderBy(p => p.StockQuantity);
                        break;
                    case 2: query = query.OrderByDescending(p => p.StockQuantity);
                        break;
                    case 3: query = query.OrderBy(p => p.Price);
                        break;
                    case 4: query = query.OrderByDescending(p => p.Price);
                        break;
                    case 5: query = query.OrderBy(p => p.Discount);
                        break;
                    case 6: query = query.OrderByDescending(p => p.Discount);
                        break;
                }
            }

            List<Product> result = query.ToList();
            ProductsList.ItemsSource = result;
            EmptyText.Visibility = result.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            CountText.Text = "Показано товаров: " + result.Count + " из " + allProducts.Count;
        }

     
        private void Card_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!Session.IsAdmin) return;
            var product = (sender as FrameworkElement).DataContext as Product;
            if (product != null) OpenEditor(product.ProductId);
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(0);
        }

     
        private void OpenEditor(int productId)
        {
            var window = new ProductEditWindow(productId) { Owner = Window.GetWindow(this) };
            if (window.LoadFailed) return;
            if (window.ShowDialog() == true) LoadProducts();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as FrameworkElement).DataContext as Product;
            if (product == null) return;

            try
            {
                if (Db.IsProductInOrders(product.ProductId))
                {
                    Dialogs.Warning("Товар «" + product.ProductName + "» нельзя удалить: он присутствует в заказах.\n" +
                                    "Сначала измените или удалите эти заказы, затем повторите удаление.", "Удаление запрещено");
                    return;
                }
                if (!Dialogs.Confirm("Удалить товар «" + product.ProductName + "»?\nЭто действие необратимо.", "Подтверждение удаления"))
                    return;

                Db.DeleteProduct(product.ProductId);
                ImageHelper.Delete(product.PhotoPath);
                LoadProducts();
            }
            catch (Exception ex)
            {
                Dialogs.DbError(ex);
            }
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Instance.Open(new OrdersPage());
        }
    }
}
