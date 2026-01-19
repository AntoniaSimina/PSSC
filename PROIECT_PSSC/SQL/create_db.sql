CREATE DATABASE proiect;
GO

USE proiect;
GO

CREATE TABLE [dbo].[Products] (
    [ProductId] INT IDENTITY(1,1) NOT NULL,
    [ProductName] VARCHAR(255) NOT NULL,
    [Stock] INT NOT NULL,
    [Price] DECIMAL(18, 2) NOT NULL,
    CONSTRAINT [PK_Product] PRIMARY KEY CLUSTERED ([ProductId] ASC)
);
GO

CREATE TABLE [dbo].[OrderHeaders] (
    [OrderId] INT IDENTITY(1,1) NOT NULL,
    [Address] VARCHAR(100) NOT NULL,
    [Total] DECIMAL(18, 2) NOT NULL,
    [OrderingTime] DATE NOT NULL,
    CONSTRAINT [PK_OrderHeader] PRIMARY KEY CLUSTERED ([OrderId] ASC)
);
GO

CREATE TABLE [dbo].[OrderLines] (
    [OrderLineId] INT IDENTITY(1,1) NOT NULL,
    [OrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [PK_OrderLine] PRIMARY KEY CLUSTERED ([OrderLineId] ASC),
    CONSTRAINT [FK_OrderLine_Product] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([ProductId]),
    CONSTRAINT [FK_OrderLine_OrderHeader] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[OrderHeaders]([OrderId])
);
GO

CREATE TABLE [dbo].[Receipts] (
    [ReceiptId] INT IDENTITY(1,1) NOT NULL,
    [OrderId] INT NOT NULL,
    [IssuedDate] DATE NOT NULL,
    [Total] DECIMAL(18, 2) NOT NULL,
    CONSTRAINT [PK_Receipt] PRIMARY KEY CLUSTERED ([ReceiptId] ASC),
    CONSTRAINT [FK_Receipt_OrderHeader] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[OrderHeaders]([OrderId])
);
GO

CREATE TABLE [dbo].[AWBs] (
    [AwbId] INT IDENTITY(1,1) NOT NULL,
    [OrderId] INT NOT NULL,
    [AwbValue] VARCHAR(11) NOT NULL,
    [ShippingProvider] VARCHAR(50) NOT NULL,
    [GeneratedDate] DATE NOT NULL,
    CONSTRAINT [PK_Awb] PRIMARY KEY CLUSTERED ([AwbId] ASC),
    CONSTRAINT [FK_Awb_OrderHeader] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[OrderHeaders]([OrderId])
);
GO

-- pentru test:
USE proiect;

DELETE FROM [dbo].[AWBs];
DELETE FROM [dbo].[Receipts];
DELETE FROM [dbo].[OrderLines];
DELETE FROM [dbo].[OrderHeaders];
DELETE FROM [dbo].[Products];
DBCC CHECKIDENT ('[dbo].[Products]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[OrderHeaders]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[OrderLines]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[Receipts]', RESEED, 0);
DBCC CHECKIDENT ('[dbo].[AWBs]', RESEED, 0);
INSERT INTO [dbo].[Products] ([ProductName], [Stock], [Price])
VALUES
    ('Laptop', 10, 4500.00),
    ('Mouse', 50, 75.99),
    ('Monitor', 20, 1200.50),
    ('Tastatura', 15, 320.00),
    ('Casti', 30, 250.99);