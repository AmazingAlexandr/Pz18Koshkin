-- PickupPointDB (MariaDB): создание БД, таблиц, ограничений и тестовых данных
SET NAMES utf8mb4;
CREATE DATABASE IF NOT EXISTS `PickupPointDB` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `PickupPointDB`;

DROP TABLE IF EXISTS OrderItems;
DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS Employees;
DROP TABLE IF EXISTS Customers;
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS PickupPoints;

CREATE TABLE PickupPoints (
    Id           INT NOT NULL AUTO_INCREMENT,
    Code         VARCHAR(10)  NOT NULL,
    City         VARCHAR(100) NOT NULL,
    Address      VARCHAR(200) NOT NULL,
    WorkingHours VARCHAR(100) NOT NULL,
    Phone        VARCHAR(20)  NOT NULL,
    CONSTRAINT PK_PickupPoints PRIMARY KEY (Id),
    CONSTRAINT UQ_PickupPoints_Code UNIQUE (Code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE Employees (
    Id            INT NOT NULL AUTO_INCREMENT,
    FullName      VARCHAR(150) NOT NULL,
    `Position`    VARCHAR(100) NOT NULL,
    Phone         VARCHAR(20)  NOT NULL,
    PickupPointId INT NOT NULL,
    CONSTRAINT PK_Employees PRIMARY KEY (Id),
    CONSTRAINT FK_Employees_PickupPoints FOREIGN KEY (PickupPointId) REFERENCES PickupPoints(Id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE Customers (
    Id       INT NOT NULL AUTO_INCREMENT,
    FullName VARCHAR(150) NOT NULL,
    Phone    VARCHAR(20)  NOT NULL,
    Email    VARCHAR(150) NOT NULL,
    CONSTRAINT PK_Customers PRIMARY KEY (Id),
    CONSTRAINT UQ_Customers_Email UNIQUE (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE Products (
    Id    INT NOT NULL AUTO_INCREMENT,
    Name  VARCHAR(200) NOT NULL,
    Sku   VARCHAR(30)  NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_Products PRIMARY KEY (Id),
    CONSTRAINT UQ_Products_Sku UNIQUE (Sku),
    CONSTRAINT CK_Products_Price CHECK (Price > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE Orders (
    Id                 INT NOT NULL AUTO_INCREMENT,
    OrderNumber        VARCHAR(20) NOT NULL,
    CustomerId         INT NOT NULL,
    PickupPointId      INT NOT NULL,
    CreatedAt          DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    Status             VARCHAR(20) NOT NULL,
    ArrivedAt          DATETIME(6) NULL,
    IssuedAt           DATETIME(6) NULL,
    IssuedByEmployeeId INT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (Id),
    CONSTRAINT UQ_Orders_Number UNIQUE (OrderNumber),
    CONSTRAINT FK_Orders_Customers    FOREIGN KEY (CustomerId)         REFERENCES Customers(Id),
    CONSTRAINT FK_Orders_PickupPoints FOREIGN KEY (PickupPointId)      REFERENCES PickupPoints(Id),
    CONSTRAINT FK_Orders_Employees    FOREIGN KEY (IssuedByEmployeeId) REFERENCES Employees(Id),
    CONSTRAINT CK_Orders_Status CHECK (Status IN ('Новый', 'В пути', 'В ПВЗ', 'Выдан', 'Возврат')),
    CONSTRAINT CK_Orders_Arrived CHECK (ArrivedAt IS NULL OR ArrivedAt >= CreatedAt),
    CONSTRAINT CK_Orders_Issued  CHECK (IssuedAt IS NULL OR IssuedAt >= CreatedAt),
    CONSTRAINT CK_Orders_IssuedStatus CHECK (Status <> 'Выдан' OR (IssuedAt IS NOT NULL AND IssuedByEmployeeId IS NOT NULL))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
CREATE INDEX IX_Orders_Status ON Orders(Status);

CREATE TABLE OrderItems (
    Id        INT NOT NULL AUTO_INCREMENT,
    OrderId   INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity  INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (Id),
    CONSTRAINT UQ_OrderItems_OrderProduct UNIQUE (OrderId, ProductId),
    CONSTRAINT FK_OrderItems_Orders   FOREIGN KEY (OrderId)   REFERENCES Orders(Id) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES Products(Id),
    CONSTRAINT CK_OrderItems_Qty   CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_Price CHECK (UnitPrice > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Тестовые данные
INSERT INTO PickupPoints (Code,City,Address,WorkingHours,Phone) VALUES
('MSK-01','Москва','ул. Тверская, д. 12','Пн–Вс 09:00–21:00','+74951234567'),
('SPB-01','Санкт-Петербург','Невский пр., д. 88','Пн–Вс 10:00–22:00','+78122345678'),
('KZN-01','Казань','ул. Баумана, д. 35','Пн–Сб 09:00–20:00','+78433456789');
INSERT INTO Employees (FullName,`Position`,Phone,PickupPointId) VALUES
('Смирнова Анна Петровна','Заведующий ПВЗ','+79161110001',1),
('Кузнецов Дмитрий Олегович','Оператор','+79161110002',1),
('Попова Мария Игоревна','Заведующий ПВЗ','+79211110003',2),
('Васильев Артём Сергеевич','Оператор','+79211110004',2),
('Галиева Лилия Рашидовна','Заведующий ПВЗ','+79271110005',3),
('Фёдоров Николай Андреевич','Оператор','+79271110006',3);
INSERT INTO Customers (FullName,Phone,Email) VALUES
('Иванов Иван Иванович','+79990001101','ivanov@example.com'),
('Петрова Елена Викторовна','+79990001102','petrova@example.com'),
('Сидоров Алексей Николаевич','+79990001103','sidorov@example.com'),
('Морозова Ольга Дмитриевна','+79990001104','morozova@example.com'),
('Николаев Павел Андреевич','+79990001105','nikolaev@example.com'),
('Орлова Татьяна Сергеевна','+79990001106','orlova@example.com'),
('Зайцев Максим Романович','+79990001107','zaytsev@example.com'),
('Белова Дарья Алексеевна','+79990001108','belova@example.com'),
('Громов Кирилл Евгеньевич','+79990001109','gromov@example.com'),
('Ким Анастасия Олеговна','+79990001110','kim@example.com');
INSERT INTO Products (Name,Sku,Price) VALUES
('Беспроводные наушники','SKU-1001',3490.00),
('Смарт-часы','SKU-1002',5990.00),
('Зарядное устройство 65 Вт','SKU-1003',1790.00),
('Чехол для смартфона','SKU-1004',590.00),
('Кофеварка капельная','SKU-1005',4290.00),
('Электрический чайник','SKU-1006',1990.00),
('Рюкзак городской','SKU-1007',2490.00),
('Кроссовки беговые','SKU-1008',4990.00),
('Футболка хлопковая','SKU-1009',890.00),
('Настольная лампа','SKU-1010',1390.00),
('Книга «Чистый код»','SKU-1011',1190.00),
('Набор посуды 12 предметов','SKU-1012',3290.00),
('Термос 1 л','SKU-1013',1090.00),
('Игровая мышь','SKU-1014',2190.00),
('Клавиатура механическая','SKU-1015',5490.00);
INSERT INTO Orders (OrderNumber,CustomerId,PickupPointId,CreatedAt,Status,ArrivedAt,IssuedAt,IssuedByEmployeeId) VALUES
('ORD-0001',4,2,'2026-10-03 10:00:00','Выдан','2026-10-05 10:00:00','2026-10-07 10:00:00',4),
('ORD-0002',7,3,'2026-10-05 10:00:00','Выдан','2026-10-07 10:00:00','2026-10-09 10:00:00',5),
('ORD-0003',10,1,'2026-10-07 10:00:00','В ПВЗ','2026-10-09 10:00:00',NULL,NULL),
('ORD-0004',3,2,'2026-10-09 10:00:00','В пути',NULL,NULL,NULL),
('ORD-0005',6,3,'2026-10-11 10:00:00','Новый',NULL,NULL,NULL),
('ORD-0006',9,1,'2026-10-13 10:00:00','Выдан','2026-10-15 10:00:00','2026-10-17 10:00:00',1),
('ORD-0007',2,2,'2026-10-15 10:00:00','Возврат','2026-10-17 10:00:00',NULL,NULL),
('ORD-0008',5,3,'2026-10-17 10:00:00','В ПВЗ','2026-10-19 10:00:00',NULL,NULL),
('ORD-0009',8,1,'2026-10-19 10:00:00','Выдан','2026-10-21 10:00:00','2026-10-23 10:00:00',2),
('ORD-0010',1,2,'2026-10-21 10:00:00','Новый',NULL,NULL,NULL),
('ORD-0011',4,3,'2026-10-23 10:00:00','Выдан','2026-10-25 10:00:00','2026-10-27 10:00:00',6),
('ORD-0012',7,1,'2026-10-25 10:00:00','Выдан','2026-10-27 10:00:00','2026-10-29 10:00:00',1),
('ORD-0013',10,2,'2026-10-27 10:00:00','В ПВЗ','2026-10-29 10:00:00',NULL,NULL),
('ORD-0014',3,3,'2026-10-29 10:00:00','В пути',NULL,NULL,NULL),
('ORD-0015',6,1,'2026-10-31 10:00:00','Новый',NULL,NULL,NULL),
('ORD-0016',9,2,'2026-11-02 10:00:00','Выдан','2026-11-04 10:00:00','2026-11-06 10:00:00',3),
('ORD-0017',2,3,'2026-11-04 10:00:00','Возврат','2026-11-06 10:00:00',NULL,NULL),
('ORD-0018',5,1,'2026-11-06 10:00:00','В ПВЗ','2026-11-08 10:00:00',NULL,NULL),
('ORD-0019',8,2,'2026-11-08 10:00:00','Выдан','2026-11-10 10:00:00','2026-11-12 10:00:00',4),
('ORD-0020',1,3,'2026-11-10 10:00:00','Новый',NULL,NULL,NULL);
INSERT INTO OrderItems (OrderId,ProductId,Quantity,UnitPrice) VALUES
(1,3,2,1790.00),
(1,8,1,4990.00),
(2,5,2,4290.00),
(2,10,1,1390.00),
(3,7,2,2490.00),
(3,12,1,3290.00),
(4,9,2,890.00),
(4,14,1,2190.00),
(5,11,2,1190.00),
(5,1,1,3490.00),
(6,13,2,1090.00),
(6,3,1,1790.00),
(7,15,2,5490.00),
(7,5,1,4290.00),
(8,2,2,5990.00),
(8,7,1,2490.00),
(9,4,2,590.00),
(9,9,1,890.00),
(10,6,2,1990.00),
(10,11,1,1190.00),
(11,8,2,4990.00),
(11,13,1,1090.00),
(12,10,2,1390.00),
(12,15,1,5490.00),
(13,12,2,3290.00),
(13,2,1,5990.00),
(14,14,2,2190.00),
(14,4,1,590.00),
(15,1,2,3490.00),
(15,6,1,1990.00),
(16,3,2,1790.00),
(16,8,1,4990.00),
(17,5,2,4290.00),
(17,10,1,1390.00),
(18,7,2,2490.00),
(18,12,1,3290.00),
(19,9,2,890.00),
(19,14,1,2190.00),
(20,11,2,1190.00),
(20,1,1,3490.00);
SELECT (SELECT COUNT(*) FROM PickupPoints) AS PickupPoints,(SELECT COUNT(*) FROM Employees) AS Employees,(SELECT COUNT(*) FROM Customers) AS Customers,(SELECT COUNT(*) FROM Products) AS Products,(SELECT COUNT(*) FROM Orders) AS Orders,(SELECT COUNT(*) FROM OrderItems) AS OrderItems;
