using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows;
using Microsoft.Win32;

namespace BuildStore
{
    /// <summary>Форма добавления и редактирования товара (только администратор).</summary>
    public partial class ProductEditWindow : Window
    {
        private readonly int productId;      
        private Product original;           
        private string newPhotoFile;        

        public bool LoadFailed { get; private set; }

        public ProductEditWindow(int productId)
        {
            InitializeComponent();
            this.productId = productId;
            Title = productId == 0 ? "Добавление товара" : "Редактирование товара";

            try
            {
                CategoryBox.ItemsSource = Db.GetCategories();
                SupplierBox.ItemsSource = Db.GetSuppliers();
                ManufacturerBox.ItemsSource = Db.GetManufacturerNames();
                UnitBox.ItemsSource = Db.GetUnitNames();

                if (productId == 0)
                {
                    IdPanel.Visibility = Visibility.Collapsed;  
                    DiscountBox.Text = "0";
                    StockBox.Text = "0";
                    PhotoImage.Source = ImageHelper.Load(null);  // картинка-заглушка
                }
                else
                {
                    original = Db.GetProduct(productId);
                    if (original == null)
                    {
                        Dialogs.Error("Товар не найден в базе данных. Возможно, он уже удалён. Обновите список товаров.");
                        LoadFailed = true;
                        return;
                    }
                    FillFields(original);
                }
            }
            catch (Exception ex)
            {
                LoadFailed = true;
                Dialogs.DbError(ex);
            }
        }

        private void FillFields(Product p)
        {
            IdBox.Text = p.ProductId.ToString();
            ArticleBox.Text = p.Article;
            NameBox.Text = p.ProductName;
            CategoryBox.SelectedValue = p.CategoryId;
            DescriptionBox.Text = p.Description;
            ManufacturerBox.Text = p.ManufacturerName;
            SupplierBox.SelectedValue = p.SupplierId;
            PriceBox.Text = p.Price.ToString("0.##", CultureInfo.CurrentCulture);
            UnitBox.Text = p.UnitName;
            StockBox.Text = p.StockQuantity.ToString();
            DiscountBox.Text = p.Discount.ToString("0.##", CultureInfo.CurrentCulture);
            PhotoImage.Source = ImageHelper.Load(p.PhotoPath);
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите фото товара",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                PhotoImage.Source = ImageHelper.LoadFile(dialog.FileName);
                newPhotoFile = dialog.FileName;
            }
            catch (Exception)
            {
                Dialogs.Error("Не удалось открыть выбранный файл как изображение.\nВыберите файл в формате JPG или PNG.", "Ошибка изображения");
            }
        }

        // Разбор числа: принимает и точку, и запятую
        private static bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out value);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var errors = new List<string>();

            string article = ArticleBox.Text.Trim();
            string name = NameBox.Text.Trim();
            string manufacturer = (ManufacturerBox.Text ?? "").Trim();
            string unit = (UnitBox.Text ?? "").Trim();

            if (article.Length == 0) errors.Add("Укажите артикул товара.");
            if (article.Length > 20) errors.Add("Артикул не должен превышать 20 символов.");
            if (name.Length > 200) errors.Add("Название не должно превышать 200 символов.");
            if (name.Length == 0) errors.Add("Укажите наименование товара.");
            if (CategoryBox.SelectedValue == null) errors.Add("Выберите категорию товара из списка.");
            if (manufacturer.Length == 0) errors.Add("Укажите производителя: выберите из списка или введите нового.");
            else if (manufacturer.Length > 100) errors.Add("Название производителя не должно превышать 100 символов.");
            if (SupplierBox.SelectedValue == null) errors.Add("Выберите поставщика из списка.");
            if (unit.Length == 0) errors.Add("Укажите единицу измерения (например, шт.).");
            else if (unit.Length > 20) errors.Add("Единица измерения не должна превышать 20 символов.");

            decimal price;
            if (!TryParseDecimal(PriceBox.Text, out price))
                errors.Add("Цена должна быть числом, например 15990 или 15990,50.");
            else if (price < 0)
                errors.Add("Цена не может быть отрицательной. Введите значение 0 или больше.");
            else if (Math.Round(price, 2) != price)
                errors.Add("В цене допускается не более двух знаков после запятой (сотые части).");
            else if (price > 99999999.99m)
                errors.Add("Цена слишком велика. Максимум — 99 999 999,99.");

            int stock;
            if (!int.TryParse(StockBox.Text.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out stock))
                errors.Add("Количество на складе должно быть целым числом.");
            else if (stock < 0)
                errors.Add("Количество на складе не может быть отрицательным. Введите 0 или больше.");

            decimal discount;
            if (!TryParseDecimal(DiscountBox.Text, out discount))
                errors.Add("Скидка должна быть числом от 0 до 100.");
            else if (discount < 0 || discount > 100)
                errors.Add("Скидка должна быть в диапазоне от 0 до 100 процентов.");
            else if (Math.Round(discount, 2) != discount)
                errors.Add("В скидке допускается не более двух знаков после запятой.");

            if (errors.Count > 0)
            {
                Dialogs.Warning("Данные не сохранены. Исправьте следующие ошибки и нажмите «Сохранить» ещё раз:\n\n• " +
                                string.Join("\n• ", errors), "Проверьте введённые данные");
                return;
            }

            var product = new Product
            {
                ProductId = productId,
                Article = article,
                ProductName = name,
                CategoryId = (int)CategoryBox.SelectedValue,
                Description = DescriptionBox.Text.Trim().Length == 0 ? null : DescriptionBox.Text.Trim(),
                ManufacturerName = manufacturer,
                SupplierId = (int)SupplierBox.SelectedValue,
                UnitName = unit,
                Price = price,
                StockQuantity = stock,
                Discount = discount,
                PhotoPath = original == null ? null : original.PhotoPath
            };

            string oldPhoto = product.PhotoPath;
            string newPhotoPath = null;
            try
            {
                if (newPhotoFile != null)
                {
                    newPhotoPath = ImageHelper.SaveResized(newPhotoFile);  
                    product.PhotoPath = newPhotoPath;
                }

                Db.SaveProduct(product);

                if (newPhotoPath != null) ImageHelper.Delete(oldPhoto);
                DialogResult = true;
            }
            catch (SqlException ex)
            {
                ImageHelper.Delete(newPhotoPath);   // откатываем сохранённое фото
                if (ex.Number == 2627 || ex.Number == 2601)
                    Dialogs.Error("Товар с артикулом «" + article + "» уже существует.\nУкажите другой уникальный артикул.", "Артикул уже используется");
                else
                    Dialogs.DbError(ex);
            }
            catch (Exception ex)
            {
                ImageHelper.Delete(newPhotoPath);
                Dialogs.Error("Не удалось сохранить товар:\n" + ex.Message, "Ошибка сохранения");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
