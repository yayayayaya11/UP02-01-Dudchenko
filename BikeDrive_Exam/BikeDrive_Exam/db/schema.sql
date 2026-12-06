USE master;
GO
IF DB_ID(N'BikeDrivePractice') IS NOT NULL THROW 50001,N'База уже существует. Скрипт не удаляет существующие данные.',1;
GO
CREATE DATABASE [BikeDrivePractice];
GO
USE [BikeDrivePractice];
GO

-- Справочники
CREATE TABLE dbo.Roles (
    RoleId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
);
CREATE TABLE dbo.Categories (
    CategoryId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Categories_CategoryName UNIQUE
);
CREATE TABLE dbo.Manufacturers (
    ManufacturerId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Manufacturers PRIMARY KEY,
    ManufacturerName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Manufacturers_ManufacturerName UNIQUE
);
CREATE TABLE dbo.Suppliers (
    SupplierId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Suppliers PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Suppliers_SupplierName UNIQUE
);
CREATE TABLE dbo.Units (
    UnitId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Units PRIMARY KEY,
    UnitName NVARCHAR(20) NOT NULL CONSTRAINT UQ_Units_UnitName UNIQUE
);
CREATE TABLE dbo.OrderStatuses (
    OrderStatusId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderStatuses PRIMARY KEY,
    StatusName    NVARCHAR(50) NOT NULL CONSTRAINT UQ_OrderStatuses_StatusName UNIQUE
);
CREATE TABLE dbo.PickupPoints (
    PickupPointId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PickupPoints PRIMARY KEY,
    Address       NVARCHAR(200) NOT NULL CONSTRAINT UQ_PickupPoints_Address UNIQUE
);
GO

-- Пользователи
CREATE TABLE dbo.Users (
    UserId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    RoleId     INT NOT NULL CONSTRAINT FK_Users_Roles REFERENCES dbo.Roles(RoleId),
    LastName   NVARCHAR(50) NOT NULL,
    FirstName  NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50) NULL,
    Login      NVARCHAR(100) NOT NULL CONSTRAINT UQ_Users_Login UNIQUE,
    Password   NVARCHAR(50) NOT NULL
);

-- Товары
CREATE TABLE dbo.Products (
    ProductId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    Article        NVARCHAR(20) NOT NULL CONSTRAINT UQ_Products_Article UNIQUE,
    ProductName    NVARCHAR(200) NOT NULL,
    UnitId         INT NOT NULL CONSTRAINT FK_Products_Units REFERENCES dbo.Units(UnitId),
    Price          DECIMAL(10,2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    SupplierId     INT NOT NULL CONSTRAINT FK_Products_Suppliers REFERENCES dbo.Suppliers(SupplierId),
    ManufacturerId INT NOT NULL CONSTRAINT FK_Products_Manufacturers REFERENCES dbo.Manufacturers(ManufacturerId),
    CategoryId     INT NOT NULL CONSTRAINT FK_Products_Categories REFERENCES dbo.Categories(CategoryId),
    Discount       DECIMAL(5,2) NOT NULL CONSTRAINT DF_Products_Discount DEFAULT 0
                   CONSTRAINT CK_Products_Discount CHECK (Discount BETWEEN 0 AND 100),
    StockQuantity  INT NOT NULL CONSTRAINT DF_Products_Stock DEFAULT 0
                   CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0),
    Description    NVARCHAR(MAX) NULL,
    PhotoPath      NVARCHAR(260) NULL      -- относительный путь к фото, например Images\1.jpg
);

-- Заказы
CREATE TABLE dbo.Orders (
    OrderId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    OrderDate     DATE NOT NULL,
    DeliveryDate  DATE NOT NULL,
    PickupPointId INT NOT NULL CONSTRAINT FK_Orders_PickupPoints REFERENCES dbo.PickupPoints(PickupPointId),
    UserId        INT NOT NULL CONSTRAINT FK_Orders_Users REFERENCES dbo.Users(UserId),
    PickupCode    INT NOT NULL,
    OrderStatusId INT NOT NULL CONSTRAINT FK_Orders_OrderStatuses REFERENCES dbo.OrderStatuses(OrderStatusId),
    CONSTRAINT CK_Orders_Dates CHECK (DeliveryDate >= OrderDate)
);
-- Состав заказа 
CREATE TABLE dbo.OrderItems (
    OrderId   INT NOT NULL CONSTRAINT FK_OrderItems_Orders REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
    ProductId INT NOT NULL CONSTRAINT FK_OrderItems_Products REFERENCES dbo.Products(ProductId),
    Quantity  INT NOT NULL CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderId, ProductId)
);
GO



SET XACT_ABORT ON;
BEGIN TRANSACTION;
SET IDENTITY_INSERT dbo.Roles ON;
INSERT INTO dbo.Roles (RoleId,RoleName) VALUES (1,N'Администратор');
INSERT INTO dbo.Roles (RoleId,RoleName) VALUES (2,N'Менеджер');
INSERT INTO dbo.Roles (RoleId,RoleName) VALUES (3,N'Авторизированный клиент');
SET IDENTITY_INSERT dbo.Roles OFF;
SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (1,N'Велосипед взрослый горный');
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (2,N'Велосипед городской подростковый');
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (3,N'Велосипед городской взрослый');
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (4,N'Велосипед детский горный');
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (5,N'Велосипед детский городской');
SET IDENTITY_INSERT dbo.Categories OFF;
SET IDENTITY_INSERT dbo.Manufacturers ON;
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (1,N'Slash');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (2,N'Shimano');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (3,N'Skill bike');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (4,N'NEXT');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (5,N'Aero');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (6,N'Fizard');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (7,N'kari');
SET IDENTITY_INSERT dbo.Manufacturers OFF;
SET IDENTITY_INSERT dbo.Suppliers ON;
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (1,N'ВелоСтрана');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (2,N'ЯндексМаркет');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (3,N'Скилс');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (4,N'ПерспективаГрупп');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (5,N'kari');
SET IDENTITY_INSERT dbo.Suppliers OFF;
SET IDENTITY_INSERT dbo.Units ON;
INSERT INTO dbo.Units (UnitId,UnitName) VALUES (1,N'шт.');
SET IDENTITY_INSERT dbo.Units OFF;
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (1,1,N'Никифорова',N'Весения',N'Николаевна',N'94d5ous@gmail.com',N'uzWC67');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (2,1,N'Сазонов',N'Руслан',N'Германович',N'uth4iz@mail.com',N'2L6KZG');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (3,1,N'Одинцов',N'Серафим',N'Артёмович',N'5d4zbu@tutanota.com',N'rwVDh9');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (4,2,N'Ситдикова',N'Елена',N'Анатольевна',N'ptec8ym@yahoo.com',N'LdNyos');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (5,2,N'Ворсин',N'Петр',N'Евгеньевич',N'1qz4kw@mail.com',N'gynQMT');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (6,2,N'Старикова',N'Елена',N'Павловна',N'4np6se@mail.com',N'AtnDjr');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (7,3,N'Никифорова',N'Анна',N'Семеновна',N'yzls62@outlook.com',N'JlFRCZ');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (8,3,N'Стелина',N'Евгения',N'Петровна',N'1diph5e@tutanota.com',N'8ntwUp');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (9,3,N'Михайлюк',N'Анна',N'Вячеславовна',N'tjde7c@yahoo.com',N'YOyhfR');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (10,3,N'Степанов',N'Михаил',N'Артёмович',N'wpmrc3do@tutanota.com',N'RSbvHv');
SET IDENTITY_INSERT dbo.Users OFF;
SET IDENTITY_INSERT dbo.PickupPoints ON;
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (1,N'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (2,N'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (3,N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (4,N'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (5,N'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (6,N'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (7,N'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (8,N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (9,N'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (10,N'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (11,N'410172, г. Лесной, ул. Северная, 13');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (12,N'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (13,N'454311, г.Лесной, ул. Новая, 19');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (14,N'660007, г.Лесной, ул. Октябрьская, 19');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (15,N'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (16,N'394060, г.Лесной, ул. Фрунзе, 43');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (17,N'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (18,N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (19,N'625683, г. Лесной, ул. 8 Марта');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (20,N'450983, г.Лесной, ул. Комсомольская, 26');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (21,N'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (22,N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (23,N'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (24,N'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (25,N'614164, г.Лесной,  ул. Степная, 30');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (26,N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (27,N'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (28,N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (29,N'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (30,N'625283, г. Лесной, ул. Победы, 46');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (31,N'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (32,N'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (33,N'450375, г. Лесной ул. Клубная, 44');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (34,N'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (35,N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO dbo.PickupPoints (PickupPointId,Address) VALUES (36,N'190949, г. Лесной, ул. Мичурина, 26');
SET IDENTITY_INSERT dbo.PickupPoints OFF;
SET IDENTITY_INSERT dbo.OrderStatuses ON;
INSERT INTO dbo.OrderStatuses (OrderStatusId,StatusName) VALUES (1,N'Новый');
INSERT INTO dbo.OrderStatuses (OrderStatusId,StatusName) VALUES (2,N'Завершен');
SET IDENTITY_INSERT dbo.OrderStatuses OFF;
SET IDENTITY_INSERT dbo.Products ON;
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (1,N'А112Т4',N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)',1,19775,1,1,1,30,15,N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки. ',N'Images\1.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (2,N'G843H5',N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)',1,19791,1,1,1,30,9,N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки. ',N'Images\2.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (3,N'D325D4',N'Велосипед городской подростковый серый',1,9919,2,2,2,5,12,N'Городской подростковый велосипед - идеальный выбор для активного образа жизни!
Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом. ',N'Images\3.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (4,N'S432T5',N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный',1,16442,3,3,3,15,15,N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.',N'Images\4.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (5,N'F325D4',N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость',1,17985,3,3,1,18,50,N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.',N'Images\5.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (6,N'G432G6',N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость',1,17621,3,3,1,20,0,N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.',N'Images\6.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (7,N'H542F5',N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей',1,13509,4,4,1,4,5,N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.',N'Images\7.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (8,N'C346F5',N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный',1,15212,4,5,4,5,4,N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.',N'Images\8.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (9,N'F256G6',N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый',1,15126,4,6,4,25,3,N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.',N'Images\9.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (10,N'J532V5',N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный',1,6417,5,7,5,8,6,N'
Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.',NULL);
SET IDENTITY_INSERT dbo.Products OFF;
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (1,N'2023-02-27',N'2023-04-20',1,10,901,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (2,N'2022-09-28',N'2023-04-21',11,1,902,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (3,N'2023-03-21',N'2023-04-22',2,2,903,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (4,N'2023-02-20',N'2023-04-23',11,3,904,2);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (5,N'2023-03-17',N'2023-04-24',2,10,905,2);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (6,N'2023-03-01',N'2023-04-25',15,1,906,2);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (7,N'2023-02-28',N'2023-04-26',3,2,907,2);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (8,N'2023-03-31',N'2023-04-27',19,3,908,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (9,N'2023-04-02',N'2023-04-28',5,10,909,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (10,N'2023-04-03',N'2023-04-29',19,10,910,1);
SET IDENTITY_INSERT dbo.Orders OFF;
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (1,1,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (1,2,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (2,2,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (2,1,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (3,3,10);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (3,4,10);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (4,5,5);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (4,3,4);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (5,6,20);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (5,7,20);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (6,1,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (6,2,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (7,8,3);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (7,9,3);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (8,5,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (8,6,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (9,10,5);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (9,9,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (10,9,5);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (10,10,5);
COMMIT;
GO
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO