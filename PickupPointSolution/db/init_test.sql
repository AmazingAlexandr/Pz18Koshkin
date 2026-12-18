-- PickupPointDB_Test (MariaDB): только схема, для юнит-тестов
SET NAMES utf8mb4;
CREATE DATABASE IF NOT EXISTS `PickupPointDB_Test` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `PickupPointDB_Test`;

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
