using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;

namespace BuildStore
{
    /// <summary>Доступ к SQL Server через общий контекст EDMX и параметризованные команды.</summary>
    public static class Db
    {
        private static void RequireAdmin()
        {
            if (!Session.IsAdmin)
                throw new UnauthorizedAccessException("Изменение данных доступно только администратору.");
        }
        private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql, params object[] values)
        {
            var command = new SqlCommand(sql, connection, transaction);
            for (int i = 0; i < values.Length; i++)
                command.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
            return command;
        }
        private static DataTable Query(string sql, params object[] values)
        {
            var table = new DataTable();
            Core.WithConnection(connection =>
            {
                using (var command = Command(connection, null, sql, values))
                using (var adapter = new SqlDataAdapter(command))
                    adapter.Fill(table);
            });
            return table;
        }
        /// <summary>Читает товары и названия связанных справочников.</summary>
        public static List<Product> GetProducts()
        {
            return Core.Context.Products.AsNoTracking()
                .OrderBy(p => p.ProductId)
                .Select(p => new Product
                {
                    ProductId = p.ProductId,
                    Article = p.Article,
                    ProductName = p.ProductName,
                    UnitId = p.UnitId,
                    UnitName = p.Unit.UnitName,
                    Price = p.Price,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.SupplierName,
                    ManufacturerId = p.ManufacturerId,
                    ManufacturerName = p.Manufacturer.ManufacturerName,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category.CategoryName,
                    Discount = p.Discount,
                    StockQuantity = p.StockQuantity,
                    Description = p.Description,
                    PhotoPath = p.PhotoPath
                }).ToList();
        }
        public static Product GetProduct(int productId)
        {
            return GetProducts().FirstOrDefault(p => p.ProductId == productId);
        }
        // Имена объектов заданы константами кода, значения пользователя передаются SQL-параметрами.
        private static int EnsureLookup(SqlConnection connection, SqlTransaction transaction, string table, string key, string column, string value)
        {
            using (var command = Command(connection, transaction,
                "IF NOT EXISTS(SELECT 1 FROM " + table + " WITH(UPDLOCK,HOLDLOCK) WHERE " + column + "=@p0) " +
                "INSERT INTO " + table + "(" + column + ") VALUES(@p0); SELECT " + key + " FROM " + table + " WHERE " + column + "=@p0", value))
                return Convert.ToInt32(command.ExecuteScalar());
        }
        /// <summary>Атомарно сохраняет товар и новые значения справочников.</summary>
        /// <param name="product">Проверенные значения формы товара.</param>
        public static void SaveProduct(Product product)
        {
            RequireAdmin();
            Core.WithConnection(connection =>
            {
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    product.ManufacturerId = EnsureLookup(connection, transaction, "Manufacturers", "ManufacturerId", "ManufacturerName", product.ManufacturerName);
                    product.UnitId = EnsureLookup(connection, transaction, "Units", "UnitId", "UnitName", product.UnitName);
                    string sql = product.ProductId == 0
                        ? @"DECLARE @nextId int=(SELECT ISNULL(MAX(ProductId),0)+1 FROM Products WITH(UPDLOCK,HOLDLOCK));
                            SET IDENTITY_INSERT Products ON;
                            INSERT INTO Products(ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath)
                            OUTPUT INSERTED.ProductId VALUES(@nextId,@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10);
                            SET IDENTITY_INSERT Products OFF;"
                        : @"UPDATE Products SET Article=@p0,ProductName=@p1,UnitId=@p2,Price=@p3,SupplierId=@p4,ManufacturerId=@p5,
                            CategoryId=@p6,Discount=@p7,StockQuantity=@p8,Description=@p9,PhotoPath=@p10
                            OUTPUT INSERTED.ProductId WHERE ProductId=@p11";
                    using (var command = Command(connection, transaction, sql, product.Article, product.ProductName,
                        product.UnitId, product.Price, product.SupplierId, product.ManufacturerId, product.CategoryId,
                        product.Discount, product.StockQuantity, product.Description, product.PhotoPath, product.ProductId))
                    {
                        object id = command.ExecuteScalar();
                        if (id == null)
                            throw new InvalidOperationException("Товар уже удален. Обновите список.");
                        product.ProductId = Convert.ToInt32(id);
                    }
                    transaction.Commit();
                }
            });
        }
        public static bool IsProductInOrders(int productId)
        {
            return Query("SELECT TOP 1 ProductId FROM OrderItems WHERE ProductId=@p0", productId).Rows.Count > 0;
        }
        public static void DeleteProduct(int productId)
        {
            RequireAdmin();
            Core.WithConnection(connection =>
            {
                using (var command = Command(connection, null, "DELETE FROM Products WHERE ProductId=@p0", productId))
                    command.ExecuteNonQuery();
            });
        }
        private static List<Lookup> Lookups(string sql)
        {
            return Query(sql).AsEnumerable().Select(r => new Lookup { Id = (int)r[0], Name = (string)r[1] }).ToList();
        }
        public static List<Lookup> GetCategories()
        {
            return Lookups("SELECT CategoryId,CategoryName FROM Categories ORDER BY CategoryName");
        }
        public static List<Lookup> GetSuppliers()
        {
            return Lookups("SELECT SupplierId,SupplierName FROM Suppliers ORDER BY SupplierName");
        }
        public static List<string> GetManufacturerNames()
        {
            return Lookups("SELECT ManufacturerId,ManufacturerName FROM Manufacturers ORDER BY ManufacturerName").Select(x => x.Name).ToList();
        }
        public static List<string> GetUnitNames()
        {
            return Lookups("SELECT UnitId,UnitName FROM Units ORDER BY UnitName").Select(x => x.Name).ToList();
        }
        /// <summary>Проверяет учебные учетные данные с учетом регистра пароля, возвращает полное ФИО.</summary>
        public static User Login(string login, string password)
        {
            var table = Query(@"SELECT u.UserId,u.LastName+' '+u.FirstName+COALESCE(' '+u.MiddleName,'') FullName,r.RoleName
                FROM Users u JOIN Roles r ON r.RoleId=u.RoleId
                WHERE u.Login=@p0 AND u.Password COLLATE Latin1_General_100_BIN2=@p1", login, password);
            if (table.Rows.Count == 0)
                return null;
            var row = table.Rows[0];
            return new User { UserId = (int)row["UserId"], FullName = (string)row["FullName"], RoleName = (string)row["RoleName"] };
        }
        public static List<Order> GetOrders()
        {
            if (!Session.CanSearch)
                throw new UnauthorizedAccessException("Заказы доступны менеджеру и администратору.");
            var items = Query("SELECT oi.OrderId,p.Article,oi.Quantity FROM OrderItems oi JOIN Products p ON p.ProductId=oi.ProductId ORDER BY oi.OrderId,p.ProductId");
            return Query(@"SELECT o.*,s.StatusName,p.Address,u.LastName+' '+u.FirstName+COALESCE(' '+u.MiddleName,'') ClientName
                FROM Orders o JOIN OrderStatuses s ON s.OrderStatusId=o.OrderStatusId
                JOIN PickupPoints p ON p.PickupPointId=o.PickupPointId JOIN Users u ON u.UserId=o.UserId ORDER BY o.OrderId")
                .AsEnumerable().Select(r => new Order
                {
                    OrderId = r.Field<int>("OrderId"),
                    OrderDate = r.Field<DateTime>("OrderDate"),
                    DeliveryDate = r.Field<DateTime>("DeliveryDate"),
                    PickupPointId = r.Field<int>("PickupPointId"),
                    Address = r.Field<string>("Address"),
                    UserId = r.Field<int>("UserId"),
                    ClientName = r.Field<string>("ClientName"),
                    PickupCode = r.Field<int>("PickupCode"),
                    OrderStatusId = r.Field<int>("OrderStatusId"),
                    StatusName = r.Field<string>("StatusName"),
                    ArticleText = string.Join(", ", items.AsEnumerable().Where(i => i.Field<int>("OrderId") == r.Field<int>("OrderId"))
                        .SelectMany(i => new[] { i.Field<string>("Article"), i.Field<int>("Quantity").ToString() }))
                }).ToList();
        }
        public static Order GetOrder(int orderId)
        {
            return GetOrders().FirstOrDefault(o => o.OrderId == orderId);
        }
        public static Dictionary<string, int> GetArticleMap()
        {
            return GetProducts().ToDictionary(p => p.Article, p => p.ProductId, StringComparer.OrdinalIgnoreCase);
        }
        /// <summary>Сохраняет заголовок и все позиции в одной транзакции. Ошибка отменяет весь заказ.</summary>
        public static void SaveOrder(Order order, List<OrderItem> items)
        {
            RequireAdmin();
            if (items == null || items.Count == 0 || items.Any(i => i.Quantity <= 0))
                throw new ArgumentException("Добавьте хотя бы один товар с положительным количеством.");
            Core.WithConnection(connection =>
            {
                using (var transaction = connection.BeginTransaction())
                {
                    string sql = order.OrderId == 0
                        ? @"INSERT INTO Orders(OrderDate,DeliveryDate,PickupPointId,UserId,OrderStatusId,PickupCode)
                            OUTPUT INSERTED.OrderId VALUES(@p0,@p1,@p2,@p3,@p4,@p5)"
                        : @"UPDATE Orders SET OrderDate=@p0,DeliveryDate=@p1,PickupPointId=@p2,UserId=@p3,OrderStatusId=@p4
                            OUTPUT INSERTED.OrderId WHERE OrderId=@p6";
                    int id;
                    using (var command = Command(connection, transaction, sql, order.OrderDate, order.DeliveryDate,
                        order.PickupPointId, order.UserId, order.OrderStatusId, new Random().Next(1000,10000), order.OrderId))
                    {
                        object result = command.ExecuteScalar();
                        if (result == null)
                            throw new InvalidOperationException("Заказ уже удален. Обновите список.");
                        id = Convert.ToInt32(result);
                    }
                    using (var command = Command(connection, transaction, "DELETE FROM OrderItems WHERE OrderId=@p0", id))
                        command.ExecuteNonQuery();
                    foreach (var item in items)
                    {
                        using (var command = Command(connection, transaction,
                            "INSERT INTO OrderItems(OrderId,ProductId,Quantity) VALUES(@p0,@p1,@p2)", id, item.ProductId, item.Quantity))
                            command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    order.OrderId = id;
                }
            });
        }
        public static void DeleteOrder(int orderId)
        {
            RequireAdmin();
            Core.WithConnection(connection =>
            {
                using (var command = Command(connection, null, "DELETE FROM Orders WHERE OrderId=@p0", orderId))
                    command.ExecuteNonQuery();
            });
        }
        public static List<Lookup> GetStatuses()
        {
            return Lookups("SELECT OrderStatusId,StatusName FROM OrderStatuses ORDER BY OrderStatusId");
        }
        public static List<Lookup> GetPickupPoints()
        {
            return Lookups("SELECT PickupPointId,Address FROM PickupPoints ORDER BY PickupPointId");
        }
        public static List<Lookup> GetClients()
        {
            return Lookups("SELECT UserId,LastName+' '+FirstName+COALESCE(' '+MiddleName,'') FROM Users ORDER BY LastName,FirstName");
        }
    }
}
