using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using BikeDrive;

class IntegrationTests
{
    static List<string> results = new List<string>();
    static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        results.Add("PASS " + label);
    }
    static void Pump()
    {
        Application.Current.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => {}));
    }
    static void Capture(Window window, string name)
    {
        window.Show();
        Pump();
        window.UpdateLayout();
        var content = (FrameworkElement)window.Content;
        var bitmap = new RenderTargetBitmap((int)content.ActualWidth, (int)content.ActualHeight,96,96,PixelFormats.Pbgra32);
        var visual = new DrawingVisual();
        using (var drawing = visual.RenderOpen())
        {
            drawing.DrawRectangle(Brushes.White,null,new Rect(0,0,content.ActualWidth,content.ActualHeight));
            drawing.DrawRectangle(new VisualBrush(content),null,new Rect(0,0,content.ActualWidth,content.ActualHeight));
        }
        bitmap.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using (var stream = File.Create(Path.Combine(OUTDIR,name+".png"))) encoder.Save(stream);
    }
    const string OUTDIR = @"C:\Users\Госпожа\OneDrive\Desktop\Прил_В2_КОД 09.02.07-2-2026-ПУ\BikeDrive_Exam\BikeDrive_Exam\docs\verification";
    [STAThread]
    static int Main()
    {
        Directory.CreateDirectory(OUTDIR);
        try
        {
            var app = new App();
            app.InitializeComponent();
            app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var main = new MainWindow();
            Capture(main,"01_login");
            Check(Db.Login("' OR 1=1 --","bad")==null,"Неверный логин и SQL-инъекция отклонены");
            Check(Db.Login("94d5ous@gmail.com","UZWC67")==null,"Регистр пароля учитывается");
            var admin = Db.Login("94d5ous@gmail.com","uzWC67");
            Check(admin!=null && admin.FullName.Split(' ').Length>=3,"Авторизация администратора и полное ФИО");
            Session.SignInAsGuest();
            var guest = new ProductsPage();
            main.Open(guest);
            Capture(main,"02_guest");
            Check(((FrameworkElement)guest.FindName("ToolPanel")).Visibility==Visibility.Collapsed,"Гость без поиска и изменения данных");
            Check(Db.GetProducts().Count==10,"Полный импорт товаров");
            try { Db.DeleteProduct(-1); throw new Exception("Гостю разрешена запись"); }
            catch(UnauthorizedAccessException) { results.Add("PASS Запись гостем запрещена в слое данных"); }
            var client = Db.Login("yzls62@outlook.com","JlFRCZ");
            Check(client!=null,"Авторизация клиента");
            Session.SignIn(client);
            var cp = new ProductsPage();
            main.Open(cp);
            Capture(main,"03_client");
            Check(!Session.CanSearch && ((FrameworkElement)cp.FindName("ToolPanel")).Visibility==Visibility.Collapsed,"Клиент только просматривает товары");
            Session.SignIn(Db.Login("ptec8ym@yahoo.com","LdNyos"));
            Check(Session.IsManager,"Авторизация менеджера");
            Check(Db.GetOrders().Count==10,"Менеджер видит все заказы");
            var mp = new ProductsPage();
            main.Open(mp);
            Capture(main,"04_manager");
            Check(((Button)mp.FindName("AddButton")).Visibility==Visibility.Collapsed,"Менеджер без кнопки добавления");
            try { Db.DeleteOrder(-1); throw new Exception("Менеджеру разрешена запись"); }
            catch(UnauthorizedAccessException) { results.Add("PASS Изменение заказа менеджером запрещено"); }
            Session.SignIn(admin);
            var page = new ProductsPage();
            main.Open(page);
            Capture(main,"05_admin");
            var all = Db.GetProducts();
            var search=(TextBox)page.FindName("SearchBox");
            var sort=(ComboBox)page.FindName("SortBox");
            var filter=(ComboBox)page.FindName("FilterBox");
            search.Text=all[0].Article+" "+all[0].ManufacturerName;
            Check(((ItemsControl)page.FindName("ProductsList")).Items.Count==1,"Поиск по нескольким текстовым атрибутам");
            search.Text="несуществующийтовар999";
            Check(((ItemsControl)page.FindName("ProductsList")).Items.Count==0,"Пустой результат поиска");
            search.Clear();
            sort.SelectedIndex=4;
            filter.SelectedIndex=1;
            var filtered=((ItemsControl)page.FindName("ProductsList")).Items.Cast<Product>().ToList();
            Check(filtered.Select(item=>item.Price).SequenceEqual(filtered.OrderByDescending(item=>item.Price).Select(item=>item.Price)),"Сортировка сохраняется при фильтрации");
            filter.SelectedIndex=0;
            Check(((ItemsControl)page.FindName("ProductsList")).Items.Count==10,"Сброс фильтра восстанавливает список");
            var p=new Product{Discount=15,StockQuantity=1,Price=100};
            Check(p.RowBrush.ToString()=="#FFFFFFFF","Граничная скидка не подсвечивается");
            p.Discount=15+0.01m;
            Check(p.RowBrush.ToString()=="#FF483D8B","Скидка выше порога подсвечивается");
            p.StockQuantity=0;
            Check(p.RowBrush.ToString()=="#FFD3D3D3","Отсутствие товара имеет приоритет подсветки");
            p=all[0];
            p.ProductId=0;
            p.Article="TEST"+DateTime.Now.ToString("HHmmss");
            Db.SaveProduct(p);
            Check(Db.GetProduct(p.ProductId)!=null,"Добавление товара ADO.NET");
            Check(p.ProductId==all.Max(item=>item.ProductId)+1,"ID нового товара равен максимальному ID плюс один");
            p.Price=123.45m;
            Db.SaveProduct(p);
            Check(Db.GetProduct(p.ProductId).Price==123.45m,"Редактирование товара с копейками");
            var order=new Order{OrderDate=DateTime.Today,DeliveryDate=DateTime.Today.AddDays(2),PickupPointId=1,UserId=1,OrderStatusId=1};
            Db.SaveOrder(order,new List<OrderItem>{new OrderItem{ProductId=p.ProductId,Quantity=2}});
            Check(Db.GetOrder(order.OrderId).ArticleText.Contains(p.Article),"Добавление заказа с позициями");
            try { Db.DeleteProduct(p.ProductId); throw new Exception("Удален заказанный товар"); }
            catch(System.Data.SqlClient.SqlException) { results.Add("PASS Внешний ключ запрещает удалять товар из заказа"); }
            var before=Db.GetOrder(order.OrderId);
            order.OrderStatusId=2;
            try { Db.SaveOrder(order,new List<OrderItem>{new OrderItem{ProductId=-999,Quantity=1}}); throw new Exception("Некорректный заказ сохранен"); }
            catch(System.Data.SqlClient.SqlException) { results.Add("PASS Ошибка позиции вызывает откат транзакции"); }
            Check(Db.GetOrder(order.OrderId).OrderStatusId==before.OrderStatusId && Db.GetOrder(order.OrderId).ArticleText==before.ArticleText,"Откат сохраняет заголовок и состав заказа");
            Db.SaveOrder(order,new List<OrderItem>{new OrderItem{ProductId=p.ProductId,Quantity=3}});
            Check(Db.GetOrder(order.OrderId).OrderStatusId==2,"Редактирование статуса заказа");
            Db.DeleteOrder(order.OrderId);
            Db.DeleteProduct(p.ProductId);
            Check(Db.GetProducts().Count==10 && Db.GetOrders().Count==10,"Удаление тестовых записей и сохранность исходных данных");
            var editor=new ProductEditWindow(all[1].ProductId);
            Capture(editor,"06_product_editor");
            Check(!editor.LoadFailed && ((TextBox)editor.FindName("IdBox")).IsReadOnly,"Редактор загружает товар и защищает ID");
            editor.Close();
            main.Open(new OrdersPage());
            Capture(main,"07_orders");
            var oe=new OrderEditWindow(1);
            Capture(oe,"08_order_editor");
            Check(!oe.LoadFailed,"Редактор загружает заказ");
            oe.Close();
            string image=ImageHelper.SaveResized(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ResourcesTest.png"));
            var bmp=ImageHelper.Load(image);
            Check(bmp.PixelWidth<=300 && bmp.PixelHeight<=200,"Ограничение фото 300x200");
            ImageHelper.Delete(image);
            Check(!File.Exists(ImageHelper.GetFullPath(image)),"Удаление замененного фото");
            main.ShowLogin();
            Check(!Session.IsLoggedIn,"Выход сбрасывает сессию");
            main.Close();
            File.WriteAllLines(Path.Combine(OUTDIR,"test_results.txt"),results);
            return 0;
        }
        catch(Exception ex)
        {
            results.Add("FAIL "+ex);
            File.WriteAllLines(Path.Combine(OUTDIR,"test_results.txt"),results);
            return 1;
        }
    }
}
