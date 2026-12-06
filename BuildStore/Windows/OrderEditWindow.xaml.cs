using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows;

namespace BuildStore
{
    /// <summary>Форма добавления и редактирования заказа (только администратор).</summary>
    public partial class OrderEditWindow : Window
    {
        private readonly int orderId;   

        public bool LoadFailed { get; private set; }

        public OrderEditWindow(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;
            Title = orderId == 0 ? "Добавление заказа" : "Редактирование заказа";

            try
            {
                StatusBox.ItemsSource = Db.GetStatuses();
                PickupBox.ItemsSource = Db.GetPickupPoints();
                ClientBox.ItemsSource = Db.GetClients();

                if (orderId == 0)
                {
                    IdPanel.Visibility = Visibility.Collapsed;
                    CodePanel.Visibility = Visibility.Collapsed;   
                    OrderDatePicker.SelectedDate = DateTime.Today;
                    StatusBox.SelectedIndex = 0;
                }
                else
                {
                    Order order = Db.GetOrder(orderId);
                    if (order == null)
                    {
                        Dialogs.Error("Заказ не найден в базе данных. Возможно, он уже удалён. Обновите список заказов.");
                        LoadFailed = true;
                        return;
                    }
                    IdBox.Text = order.OrderId.ToString();
                    ArticleBox.Text = order.ArticleText;
                    StatusBox.SelectedValue = order.OrderStatusId;
                    PickupBox.SelectedValue = order.PickupPointId;
                    ClientBox.SelectedValue = order.UserId;
                    OrderDatePicker.SelectedDate = order.OrderDate;
                    DeliveryDatePicker.SelectedDate = order.DeliveryDate;
                    CodeBox.Text = order.PickupCode.ToString();
                }
            }
            catch (Exception ex)
            {
                LoadFailed = true;
                Dialogs.DbError(ex);
            }
        }

        /// <summary>Разбирает строку «артикул, кол-во, артикул, кол-во» в состав заказа.</summary>
        private List<OrderItem> ParseItems(string text, Dictionary<string, int> articleMap, List<string> errors)
        {
            var items = new List<OrderItem>();
            var used = new HashSet<int>();

            string[] parts = text.Split(',');
            for (int i = 0; i < parts.Length; i++) parts[i] = parts[i].Trim();

            if (text.Trim().Length == 0)
            {
                errors.Add("Укажите артикул заказа в формате: артикул, количество (например: G843H5, 2).");
                return items;
            }
            if (parts.Length % 2 != 0)
            {
                errors.Add("Артикул заказа должен состоять из пар «артикул, количество», разделённых запятыми. " +
                           "Сейчас у одного из артикулов не указано количество.");
                return items;
            }

            for (int i = 0; i < parts.Length; i += 2)
            {
                string article = parts[i];
                int productId;
                if (!articleMap.TryGetValue(article, out productId))
                {
                    errors.Add("Товар с артикулом «" + article + "» не найден. Проверьте артикул и раскладку клавиатуры " +
                               "(латиница и кириллица различаются).");
                    continue;
                }

                int quantity;
                if (!int.TryParse(parts[i + 1], NumberStyles.None, CultureInfo.InvariantCulture, out quantity) || quantity <= 0)
                {
                    errors.Add("Количество для артикула «" + article + "» должно быть целым числом больше 0.");
                    continue;
                }
                if (!used.Add(productId))
                {
                    errors.Add("Артикул «" + article + "» указан в заказе несколько раз. Объедините количество в одну пару.");
                    continue;
                }
                items.Add(new OrderItem { ProductId = productId, Quantity = quantity });
            }
            return items;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var errors = new List<string>();
            List<OrderItem> items = new List<OrderItem>();

            try
            {
                items = ParseItems(ArticleBox.Text, Db.GetArticleMap(), errors);
            }
            catch (Exception ex)
            {
                Dialogs.DbError(ex);
                return;
            }

            if (StatusBox.SelectedValue == null) errors.Add("Выберите статус заказа из списка.");
            if (PickupBox.SelectedValue == null) errors.Add("Выберите адрес пункта выдачи из списка.");
            if (ClientBox.SelectedValue == null) errors.Add("Выберите клиента из списка.");
            if (OrderDatePicker.SelectedDate == null) errors.Add("Укажите дату заказа.");
            if (DeliveryDatePicker.SelectedDate == null) errors.Add("Укажите дату выдачи.");
            if (OrderDatePicker.SelectedDate != null && DeliveryDatePicker.SelectedDate != null &&
                DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
                errors.Add("Дата выдачи не может быть раньше даты заказа. Измените одну из дат.");

            if (errors.Count > 0)
            {
                Dialogs.Warning("Данные не сохранены. Исправьте следующие ошибки и нажмите «Сохранить» ещё раз:\n\n• " +
                                string.Join("\n• ", errors), "Проверьте введённые данные");
                return;
            }

            var order = new Order
            {
                OrderId = orderId,
                OrderStatusId = (int)StatusBox.SelectedValue,
                PickupPointId = (int)PickupBox.SelectedValue,
                UserId = (int)ClientBox.SelectedValue,
                OrderDate = OrderDatePicker.SelectedDate.Value,
                DeliveryDate = DeliveryDatePicker.SelectedDate.Value
            };

            try
            {
                Db.SaveOrder(order, items);
                DialogResult = true;
            }
            catch (SqlException ex)
            {
                Dialogs.DbError(ex);
            }
            catch (Exception ex)
            {
                Dialogs.Error("Не удалось сохранить заказ:\n" + ex.Message, "Ошибка сохранения");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
