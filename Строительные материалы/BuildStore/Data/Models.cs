using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BuildStore
{

    public class Lookup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public override string ToString() { return Name; }
    }

    public class Product
    {
        public static readonly CultureInfo Ru = new CultureInfo("ru-RU");

        private static SolidColorBrush MakeBrush(string hex)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }

        private static readonly Brush HighDiscountBrush = MakeBrush("#F4A460"); // скидка больше 15%
        private static readonly Brush OutOfStockBrush = MakeBrush("#ADD8E6");   // нет на складе
        private static readonly Brush WhiteBrush = MakeBrush("#FFFFFF");
        private static readonly Brush RedBrush = MakeBrush("#FF0000");
        private static readonly Brush BlackBrush = MakeBrush("#000000");

        // ----- данные из БД -----
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string ProductName { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Price { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Discount { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string PhotoPath { get; set; }

        // ----- свойства для отображения в списке -----
        private BitmapImage photo;
        public BitmapImage Photo { get { return photo ?? (photo = ImageHelper.Load(PhotoPath)); } }

        public string Title { get { return CategoryName + " | " + ProductName; } }
        public string DiscountText { get { return Discount.ToString("0.##", Ru) + "%"; } }

        public bool HasDiscount { get { return Discount > 0; } }
        public decimal FinalPrice { get { return Math.Round(Price * (100 - Discount) / 100m, 2); } }
        public string PriceText { get { return Price.ToString("N2", Ru) + " руб."; } }
        public string FinalPriceText { get { return FinalPrice.ToString("N2", Ru) + " руб."; } }

        // Если цена снижена: основная цена красная и зачёркнутая, рядом итоговая чёрная
        public Brush OldPriceBrush { get { return HasDiscount ? RedBrush : BlackBrush; } }
        public TextDecorationCollection OldPriceDecorations { get { return HasDiscount ? TextDecorations.Strikethrough : null; } }
        public Visibility FinalPriceVisibility { get { return HasDiscount ? Visibility.Visible : Visibility.Collapsed; } }

        // Подсветка строки: нет на складе — серый; скидка больше 15% — #F4A460
        public Brush RowBrush
        {
            get
            {
                if (StockQuantity <= 0) return OutOfStockBrush;
                if (Discount > 12) return HighDiscountBrush;
                return WhiteBrush;
            }
        }
        public Brush DiscountForeground
        {
            get { return (StockQuantity > 0 && Discount > 12) ? BlackBrush : BlackBrush; }
        }

        public Visibility DeleteVisibility { get { return Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed; } }
        public Cursor CardCursor { get { return Session.IsAdmin ? Cursors.Hand : Cursors.Arrow; } }

        // Текст для поиска: все текстовые поля товара в нижнем регистре
        private string searchText;
        public string SearchText
        {
            get
            {
                if (searchText == null)
                {
                    searchText = string.Join(" ", new[]
                    {
                        Article, ProductName, CategoryName, Description, ManufacturerName, SupplierName, UnitName, PhotoPath
                    }).ToLower(Ru);
                }
                return searchText;
            }
        }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public int PickupPointId { get; set; }
        public string Address { get; set; }
        public int UserId { get; set; }
        public string ClientName { get; set; }
        public int PickupCode { get; set; }
        public int OrderStatusId { get; set; }
        public string StatusName { get; set; }

        /// <summary>Состав заказа в виде «артикул, кол-во, артикул, кол-во».</summary>
        public string ArticleText { get; set; }

        public string StatusText { get { return "Статус заказа: " + StatusName; } }
        public string AddressText { get { return "Адрес пункта выдачи: " + Address; } }
        public string OrderDateText { get { return "Дата заказа: " + OrderDate.ToString("dd.MM.yyyy"); } }
        public string DeliveryDateText { get { return DeliveryDate.ToString("dd.MM.yyyy"); } }

        public Visibility DeleteVisibility { get { return Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed; } }
        public Cursor CardCursor { get { return Session.IsAdmin ? Cursors.Hand : Cursors.Arrow; } }
    }

    public class OrderItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
