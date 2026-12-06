USE master;
GO
IF DB_ID(N'ToyStorePractice') IS NOT NULL THROW 50001,N'База уже существует. Скрипт не удаляет существующие данные.',1;
GO
CREATE DATABASE [ToyStorePractice];
GO
USE [ToyStorePractice];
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
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (1,N'Игровой набор');
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (2,N'Конструктор');
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (3,N'Детский музыкальный инструмент');
INSERT INTO dbo.Categories (CategoryId,CategoryName) VALUES (4,N'Машинка');
SET IDENTITY_INSERT dbo.Categories OFF;
SET IDENTITY_INSERT dbo.Manufacturers ON;
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (1,N'ABSпластик');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (2,N'BambiniFelici');
INSERT INTO dbo.Manufacturers (ManufacturerId,ManufacturerName) VALUES (3,N'Junion');
SET IDENTITY_INSERT dbo.Manufacturers OFF;
SET IDENTITY_INSERT dbo.Suppliers ON;
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (1,N'Pikeshop');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (2,N'Playbig');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (3,N'Knauf');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (4,N'CHILITOY');
INSERT INTO dbo.Suppliers (SupplierId,SupplierName) VALUES (5,N'Vinylon');
SET IDENTITY_INSERT dbo.Suppliers OFF;
SET IDENTITY_INSERT dbo.Units ON;
INSERT INTO dbo.Units (UnitId,UnitName) VALUES (1,N'шт.');
SET IDENTITY_INSERT dbo.Units OFF;
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (1,1,N'Ворсин',N'Петр',N'Евгеньевич',N'94d5ous@gmail.com',N'uzWC67');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (2,1,N'Старикова',N'Елена',N'Павловна',N'uth4iz@mail.com',N'2L6KZG');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (3,1,N'Одинцов',N'Серафим',N'Артёмович',N'yzls62@outlook.com',N'JlFRCZ');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (4,2,N'Михайлюк',N'Анна',N'Вячеславовна',N'1diph5e@tutanota.com',N'8ntwUp');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (5,2,N'Ситдикова',N'Елена',N'Анатольевна',N'tjde7c@yahoo.com',N'YOyhfR');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (6,2,N'Никифорова',N'Весения',N'Николаевна',N'wpmrc3do@tutanota.com',N'RSbvHv');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (7,3,N'Степанов',N'Михаил',N'Артёмович',N'5d4zbu@tutanota.com',N'rwVDh9');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (8,3,N'Ворсин',N'Петр',N'Евгеньевич',N'ptec8ym@yahoo.com',N'LdNyos');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (9,3,N'Старикова',N'Елена',N'Павловна',N'1qz4kw@mail.com',N'gynQMT');
INSERT INTO dbo.Users (UserId,RoleId,LastName,FirstName,MiddleName,Login,Password) VALUES (10,3,N'Сазонов',N'Руслан',N'Германович',N'4np6se@mail.com',N'AtnDjr');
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
INSERT INTO dbo.OrderStatuses (OrderStatusId,StatusName) VALUES (1,N'Завершен');
INSERT INTO dbo.OrderStatuses (OrderStatusId,StatusName) VALUES (2,N'Новый');
SET IDENTITY_INSERT dbo.OrderStatuses OFF;
SET IDENTITY_INSERT dbo.Products ON;
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (1,N'PMEZMH',N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок',1,1414,1,1,1,22,50,N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей. ',N'Images\1.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (2,N'BPV4MM',N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)',1,771,2,1,2,15,26,N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.',N'Images\2.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (3,N'JVL42J',N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей',1,2750,2,2,3,15,0,N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.',N'Images\3.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (4,N'F895RB',N'Машинка игрушка диско шар светящаяся музыкальная',1,368,3,1,4,6,7,N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.',N'Images\4.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (5,N'3XBOTN',N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16',1,3426,3,2,1,10,21,N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.',N'Images\5.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (6,N'3L7RCZ',N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion',1,7400,3,3,1,15,0,N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.',N'Images\6.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (7,N'S72AM3',N'Синтезатор детский с микрофоном 61 клавиша',1,1749,4,3,3,10,35,N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.',N'Images\7.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (8,N'2G3280',N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы',1,1624,5,3,1,9,20,N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.',N'Images\8.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (9,N'MIO8YV',N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей',1,305,5,2,3,9,31,N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей',N'Images\9.jpg');
INSERT INTO dbo.Products (ProductId,Article,ProductName,UnitId,Price,SupplierId,ManufacturerId,CategoryId,Discount,StockQuantity,Description,PhotoPath) VALUES (10,N'UER2QD',N'Большой набор опытов и экспериментов для детей 14 в 1',1,2506,5,2,1,8,27,N'Большой набор опытов и экспериментов для детей 14 в 1',N'Images\10.jpg');
SET IDENTITY_INSERT dbo.Products OFF;
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (1,N'2025-02-27',N'2025-04-20',1,7,901,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (2,N'2024-09-28',N'2025-04-21',11,8,902,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (3,N'2025-03-21',N'2025-04-22',2,9,903,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (4,N'2025-02-20',N'2025-04-23',11,10,904,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (5,N'2025-03-17',N'2025-04-24',2,7,905,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (6,N'2025-03-01',N'2025-04-25',15,8,906,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (7,N'2025-02-28',N'2025-04-26',3,9,907,1);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (8,N'2025-03-31',N'2025-04-27',19,10,908,2);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (9,N'2025-04-02',N'2025-04-28',5,9,909,2);
INSERT INTO dbo.Orders (OrderId,OrderDate,DeliveryDate,PickupPointId,UserId,PickupCode,OrderStatusId) VALUES (10,N'2025-04-03',N'2025-04-29',19,10,910,2);
SET IDENTITY_INSERT dbo.Orders OFF;
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (1,1,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (1,2,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (2,3,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (2,4,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (3,5,10);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (3,6,10);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (4,7,5);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (4,8,4);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (5,9,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (5,10,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (6,1,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (6,2,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (7,3,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (7,4,1);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (8,5,10);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (8,6,10);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (9,7,5);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (9,8,4);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (10,9,2);
INSERT INTO dbo.OrderItems (OrderId,ProductId,Quantity) VALUES (10,10,2);
COMMIT;
GO
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO