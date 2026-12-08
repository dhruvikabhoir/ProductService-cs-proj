CREATE DATABASE ProductDb;
GO

USE ProductDb;
GO

CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL
);

CREATE TABLE Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProductId INT NOT NULL,
    Qty INT NOT NULL,
    CONSTRAINT FK_Orders_Products FOREIGN KEY (ProductId) REFERENCES Products(Id)
);

-- some sample data so GET has something to return
INSERT INTO Products (Name, Price, Stock) VALUES
('Keyboard', 799.00, 25),
('Mouse', 399.00, 40),
('Monitor', 8999.00, 10);