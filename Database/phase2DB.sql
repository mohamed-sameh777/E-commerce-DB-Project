DROP TABLE IF EXISTS Review;
DROP TABLE IF EXISTS Shipment;
DROP TABLE IF EXISTS Payment;
DROP TABLE IF EXISTS OrderItem;
DROP TABLE IF EXISTS [Order];
DROP TABLE IF EXISTS CartItem;
DROP TABLE IF EXISTS ShoppingCart;
DROP TABLE IF EXISTS Product;
DROP TABLE IF EXISTS Category;
DROP TABLE IF EXISTS Address;
DROP TABLE IF EXISTS Customer;
DROP TABLE IF EXISTS Seller;




-- SELLER
CREATE TABLE Seller (
    SellerID        INT             PRIMARY KEY,
    Fname           VARCHAR(50)     NOT NULL,
    Mname           VARCHAR(50),
    Lname           VARCHAR(50)     NOT NULL,
    PhoneNumber     VARCHAR(20)
    
);

-- CUSTOMER
CREATE TABLE Customer (
    CustomerID      INT             PRIMARY KEY,
    Fname           VARCHAR(50)     NOT NULL,
    Mname           VARCHAR(50),
    Lname           VARCHAR(50)     NOT NULL,
    Email           VARCHAR(100)    UNIQUE NOT NULL,
    PhoneNumber     VARCHAR(20),
    [Password]      VARCHAR(255)    NOT NULL
);

-- ADDRESS
CREATE TABLE Address (
    AddressID       INT             PRIMARY KEY,
    CustomerID      INT             NOT NULL,
    ApartmentNumber INT,
    FloorNumber     INT,
    PostalCode      VARCHAR(20),
    City            VARCHAR(50),
    StreetName      VARCHAR(100),
    BuildingNumber  INT,
    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID)
);

-- CATEGORY
CREATE TABLE Category (
    CategoryID      INT             PRIMARY KEY,
    CategoryName    VARCHAR(100)    NOT NULL,
    [Description]   TEXT
);

-- PRODUCT
CREATE TABLE Product (
    ProductID       INT             PRIMARY KEY,
    ProductName     VARCHAR(255)    NOT NULL,
    [Description]   TEXT,
    UnitPrice       DECIMAL(18,2)   NOT NULL CHECK (UnitPrice >= 0),
    StockQuantity   INT             NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    ProductStatus   VARCHAR(50)     NOT NULL CHECK (ProductStatus IN ('Available', 'Out of Stock')),
    CategoryID      INT             NOT NULL,
    SellerID        INT             NOT NULL,
    FOREIGN KEY (CategoryID) REFERENCES Category(CategoryID),
    FOREIGN KEY (SellerID)   REFERENCES Seller(SellerID)
);

-- SHOPPING CART
CREATE TABLE ShoppingCart (
    CartID          INT             PRIMARY KEY,
    CustomerID      INT             UNIQUE NOT NULL,
    CreatedDate     DATETIME        NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID)
);

-- CART ITEM
CREATE TABLE CartItem (
    CartID          INT             NOT NULL,
    ItemNo          INT             NOT NULL,
    Quantity        INT             NOT NULL CHECK (Quantity > 0),
    ProductID       INT             NOT NULL,
    PRIMARY KEY (CartID, ItemNo),
    FOREIGN KEY (CartID)      REFERENCES ShoppingCart(CartID),
    FOREIGN KEY (ProductID)   REFERENCES Product(ProductID)
);

-- ORDER
CREATE TABLE [Order] (
    OrderID         INT             PRIMARY KEY,
    CustomerID      INT             NOT NULL,
    [Date]          DATETIME        NOT NULL DEFAULT GETDATE(),
    [Status]        VARCHAR(50)     NOT NULL
                    CHECK ([Status] IN ('Pending', 'Processing', 'Shipped', 'Delivered', 'Cancelled')),
    FOREIGN KEY (CustomerID) REFERENCES Customer(CustomerID)
);

-- ORDER ITEM
CREATE TABLE OrderItem (
    OrderID         INT             NOT NULL,
    ItemNo          INT             NOT NULL,
    Quantity        INT             NOT NULL CHECK (Quantity > 0),
    UnitPrice       DECIMAL(18,2)   NOT NULL CHECK (UnitPrice >= 0),
    ProductID       INT             NOT NULL,
    PRIMARY KEY (OrderID, ItemNo),
    FOREIGN KEY (OrderID)     REFERENCES [Order](OrderID),
    FOREIGN KEY (ProductID)   REFERENCES Product(ProductID)
);

-- PAYMENT
CREATE TABLE Payment (
    PaymentID       INT             PRIMARY KEY,
    OrderID         INT             UNIQUE NOT NULL,
    Amount          DECIMAL(18,2)   NOT NULL CHECK (Amount >= 0),
    [Date]          DATETIME        NOT NULL DEFAULT GETDATE(),
    [Status]        VARCHAR(50)     NOT NULL
                    CHECK ([Status] IN ('Pending', 'Completed', 'Refunded')),
    FOREIGN KEY (OrderID) REFERENCES [Order](OrderID)
);

-- SHIPMENT
CREATE TABLE Shipment (
    ShipmentID      INT             PRIMARY KEY,
    OrderID         INT             UNIQUE NOT NULL,
    DeliveryStatus  VARCHAR(50)     NOT NULL
                    CHECK (DeliveryStatus IN ('Preparing', 'Not Shipped', 'In Transit', 'Delivered', 'Returned')),
    TrackingNumber  VARCHAR(100)    UNIQUE,
    [Date]          DATETIME        NOT NULL,
    AddressID       INT             NOT NULL,
    FOREIGN KEY (OrderID)     REFERENCES [Order](OrderID),
    FOREIGN KEY (AddressID)   REFERENCES Address(AddressID)
);

-- REVIEW
CREATE TABLE Review (
    ReviewID        INT             PRIMARY KEY,
    CustomerID      INT             NOT NULL,
    ProductID       INT             NOT NULL,
    Rate            INT             NOT NULL CHECK (Rate BETWEEN 1 AND 5),
    [Date]          DATETIME        NOT NULL DEFAULT GETDATE(),
    Comment         TEXT,
    FOREIGN KEY (CustomerID)  REFERENCES Customer(CustomerID),
    FOREIGN KEY (ProductID)   REFERENCES Product(ProductID)
);


--data

INSERT INTO Seller (SellerID, Fname, Mname, Lname, PhoneNumber) VALUES
(1, 'Tech',    'A.', 'Corp',  '01011111111'),
(2, 'Electro', 'B.', 'Store', '01022222222'),
(3, 'Modern',  'C.', 'Home',  '01033333333'),
(4, 'Fashion', 'D.', 'Hub',   '01044444444'),
(5, 'Game',    'E.', 'Zone',  '01055555555');

INSERT INTO Customer (CustomerID, Fname, Mname, Lname, Email, PhoneNumber, [Password]) VALUES
(1, 'Demo', 'A.', 'Customer1', 'demo1@example.com', '00000000001', 'DEMO_PASSWORD_1'),
(2, 'Test', 'B.', 'Customer2', 'demo2@example.com', '00000000002', 'DEMO_PASSWORD_2'),
(3, 'Sample', 'C.', 'Customer3', 'demo3@example.com', '00000000003', 'DEMO_PASSWORD_3'),
(4, 'Example', 'D.', 'Customer4', 'demo4@example.com', '00000000004', 'DEMO_PASSWORD_4'),
(5, 'User', 'E.', 'Customer5', 'demo5@example.com', '00000000005', 'DEMO_PASSWORD_5');

INSERT INTO Address (AddressID, CustomerID, ApartmentNumber, FloorNumber, PostalCode, City, StreetName, BuildingNumber) VALUES
(1, 1, 1, 1, '00001', 'DemoCity', 'Demo Street 1', 1),
(2, 2, 2, 2, '00002', 'DemoCity', 'Demo Street 2', 2),
(3, 3, 3, 3, '00003', 'DemoCity', 'Demo Street 3', 3),
(4, 4, 4, 4, '00004', 'DemoCity', 'Demo Street 4', 4),
(5, 5, 5, 5, '00005', 'DemoCity', 'Demo Street 5', 5);

INSERT INTO Category (CategoryID, CategoryName, [Description]) VALUES
(1, 'Electronics',   'Phones, Laptops, and gadgets'),
(2, 'Fashion',       'Clothing, shoes, and accessories'),
(3, 'Home & Garden', 'Furniture and decor'),
(4, 'Toys',          'Games and children activities'),
(5, 'Books',         'Educational and fiction novels');

INSERT INTO Product (ProductID, ProductName, [Description], UnitPrice, StockQuantity, ProductStatus, CategoryID, SellerID) VALUES
(1, 'Laptop Pro',     'High-end gaming laptop',    25000.00, 10,  'Available', 1, 1),
(2, 'Smartphone X',   'Latest OLED display phone', 12000.00, 25,  'Available', 1, 2),
(3, 'Summer Shirt',   'Linen-cotton blend',           450.00, 50,  'Available', 2, 4),
(4, 'Office Chair',   'Ergonomic mesh chair',        3500.00,  5,  'Available', 3, 3),
(5, 'Wireless Mouse', 'Silent clicking mouse',        600.00, 100, 'Available', 1, 1);

INSERT INTO ShoppingCart (CartID, CustomerID, CreatedDate) VALUES
(1, 1, '2026-04-01'),
(2, 2, '2026-04-02'),
(3, 3, '2026-04-03'),
(4, 4, '2026-04-04'),
(5, 5, '2026-04-05');

INSERT INTO CartItem (CartID, ItemNo, Quantity, ProductID) VALUES
(1, 1, 1, 1),
(1, 2, 2, 5),
(2, 1, 1, 2),
(3, 1, 3, 3),
(4, 1, 1, 4);

INSERT INTO [Order] (OrderID, CustomerID, [Date], [Status]) VALUES
(1001, 1, '2026-04-10', 'Shipped'),
(1002, 2, '2026-04-11', 'Pending'),
(1003, 3, '2026-04-12', 'Delivered'),
(1004, 4, '2026-04-13', 'Processing'),
(1005, 5, '2026-04-14', 'Cancelled');

INSERT INTO OrderItem (OrderID, ItemNo, Quantity, UnitPrice, ProductID) VALUES
(1001, 1, 1, 25000.00, 1),
(1001, 2, 1,   600.00, 5),
(1002, 1, 1, 12000.00, 2),
(1003, 1, 2,   450.00, 3),
(1004, 1, 1,  3500.00, 4),
(1005, 1, 1, 12000.00, 2);

INSERT INTO Payment (PaymentID, OrderID, Amount, [Date], [Status]) VALUES
(501, 1001, 25600.00, '2026-04-10', 'Completed'),
(502, 1002, 12000.00, '2026-04-11', 'Pending'),
(503, 1003,   900.00, '2026-04-12', 'Completed'),
(504, 1004,  3500.00, '2026-04-13', 'Completed'),
(505, 1005, 12000.00, '2026-04-14', 'Refunded');

INSERT INTO Shipment (ShipmentID, OrderID, DeliveryStatus, TrackingNumber, [Date], AddressID) VALUES
(901, 1001, 'In Transit', 'TRK123456', '2026-04-11', 1),
(905, 1005, 'Returned', 'TRK000005', '2026-04-15', 5),
(903, 1003, 'Delivered',  'TRK789012', '2026-04-13', 3),
(904, 1004, 'Preparing',  'TRK345678', '2026-04-14', 4),
(902, 1002, 'Not Shipped', 'TRK000002', '2026-04-11', 2);


INSERT INTO Review (ReviewID, CustomerID, ProductID, Rate, [Date], Comment) VALUES
(1, 1, 1, 5, '2026-04-15', 'Amazing performance!'),
(2, 2, 2, 4, '2026-04-16', 'Great phone but expensive.'),
(3, 3, 3, 5, '2026-04-17', 'Perfect for the summer heat.'),
(4, 4, 4, 3, '2026-04-18', 'Comfortable but assembly was hard.'),
(5, 1, 5, 5, '2026-04-19', 'Best silent mouse ever.');


-- STORED PROCEDURES


--seller

GO
CREATE OR ALTER PROCEDURE AddSeller
    @SellerID       INT,
    @Fname          VARCHAR(50),
    @Mname          VARCHAR(50),
    @Lname          VARCHAR(50),
    @PhoneNumber    VARCHAR(20)
    
AS
BEGIN
    INSERT INTO Seller (SellerID, Fname, Mname, Lname, PhoneNumber)
    VALUES (@SellerID, @Fname, @Mname, @Lname, @PhoneNumber);
END;
GO

CREATE OR ALTER PROCEDURE UpdateSeller
    @SellerID       INT,
    @Fname          VARCHAR(50),
    @Mname          VARCHAR(50),
    @Lname          VARCHAR(50),
    @PhoneNumber    VARCHAR(20)
    
AS
BEGIN
    UPDATE Seller
    SET Fname           = @Fname,
        Mname           = @Mname,
        Lname           = @Lname,
        PhoneNumber     = @PhoneNumber
       
    WHERE SellerID = @SellerID;
END;
GO

CREATE OR ALTER PROCEDURE DeleteSeller
    @SellerID INT
AS
BEGIN
    BEGIN TRANSACTION;

    DELETE FROM Review
    WHERE ProductID IN (SELECT ProductID FROM Product WHERE SellerID = @SellerID);

    DELETE FROM CartItem
    WHERE ProductID IN (SELECT ProductID FROM Product WHERE SellerID = @SellerID);

    
    DELETE FROM Shipment
    WHERE OrderID IN (
        SELECT DISTINCT oi.OrderID FROM OrderItem oi
        INNER JOIN Product p ON oi.ProductID = p.ProductID
        WHERE p.SellerID = @SellerID);

    DELETE FROM Payment
    WHERE OrderID IN (
        SELECT DISTINCT oi.OrderID FROM OrderItem oi
        INNER JOIN Product p ON oi.ProductID = p.ProductID
        WHERE p.SellerID = @SellerID);

    DELETE FROM OrderItem
    WHERE ProductID IN (SELECT ProductID FROM Product WHERE SellerID = @SellerID);

    DELETE FROM [Order]
    WHERE OrderID NOT IN (SELECT DISTINCT OrderID FROM OrderItem);

    DELETE FROM Product WHERE SellerID = @SellerID;
    DELETE FROM Seller  WHERE SellerID = @SellerID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE GetAllSeller
AS
BEGIN
    SELECT * FROM Seller;
END;
GO


-- customer

GO
CREATE OR ALTER PROCEDURE AddCustomer
    @CustomerID     INT,
    @Fname          VARCHAR(50),
    @Mname          VARCHAR(50),
    @Lname          VARCHAR(50),
    @Email          VARCHAR(100),
    @PhoneNumber    VARCHAR(20),
    @Password       VARCHAR(255)
AS
BEGIN
    INSERT INTO Customer (CustomerID, Fname, Mname, Lname, Email, PhoneNumber, [Password])
    VALUES (@CustomerID, @Fname, @Mname, @Lname, @Email, @PhoneNumber, @Password);
END;
GO

CREATE OR ALTER PROCEDURE UpdateCustomer
    @CustomerID     INT,
    @Fname          VARCHAR(50),
    @Mname          VARCHAR(50),
    @Lname          VARCHAR(50),
    @Email          VARCHAR(100),
    @PhoneNumber    VARCHAR(20),
    @Password       VARCHAR(255)
AS
BEGIN
    UPDATE Customer
    SET Fname       = @Fname,
        Mname       = @Mname,
        Lname       = @Lname,
        Email       = @Email,
        PhoneNumber = @PhoneNumber,
        [Password]  = @Password
    WHERE CustomerID = @CustomerID;
END;
GO

CREATE OR ALTER PROCEDURE DeleteCustomer
    @CustomerID INT
AS
BEGIN
    BEGIN TRANSACTION;

    -- Delete reviews written by this customer
    DELETE FROM Review
    WHERE CustomerID = @CustomerID;

    -- delete shipments of customers orders
    DELETE FROM Shipment
    WHERE OrderID IN (SELECT OrderID FROM [Order] WHERE CustomerID = @CustomerID);

    -- delete payments of customers orders
    DELETE FROM Payment
    WHERE OrderID IN (SELECT OrderID FROM [Order] WHERE CustomerID = @CustomerID);

    -- Delete order items of customer's orders
    DELETE FROM OrderItem
    WHERE OrderID IN (SELECT OrderID FROM [Order] WHERE CustomerID = @CustomerID);

    -- Delete customers orders
    DELETE FROM [Order]
    WHERE CustomerID = @CustomerID;

    -- Delete customer's cart items
    DELETE FROM CartItem
    WHERE CartID IN (SELECT CartID FROM ShoppingCart WHERE CustomerID = @CustomerID);

    -- Delete customers shopping cart
    DELETE FROM ShoppingCart
    WHERE CustomerID = @CustomerID;

    -- Delete customers addresses
    DELETE FROM Address
    WHERE CustomerID = @CustomerID;

    -- Delete customer
    DELETE FROM Customer
    WHERE CustomerID = @CustomerID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE GetAllCustomer
AS
BEGIN
    SELECT * FROM Customer;
END;
GO

CREATE OR ALTER PROCEDURE GetCustomerByEmail
    @Email VARCHAR(100)
AS
BEGIN
    SELECT CustomerID, Fname, Lname, Email, [Password]
    FROM Customer
    WHERE Email = @Email;
END;
GO


--address

GO
CREATE OR ALTER PROCEDURE AddAddress
    @AddressID      INT,
    @CustomerID     INT,
    @ApartmentNumber INT,
    @FloorNumber    INT,
    @PostalCode     VARCHAR(20),
    @City           VARCHAR(50),
    @StreetName     VARCHAR(100),
    @BuildingNumber INT
AS
BEGIN
    INSERT INTO Address (AddressID, CustomerID, ApartmentNumber, FloorNumber, PostalCode, City, StreetName, BuildingNumber)
    VALUES (@AddressID, @CustomerID, @ApartmentNumber, @FloorNumber, @PostalCode, @City, @StreetName, @BuildingNumber);
END;
GO

CREATE OR ALTER PROCEDURE UpdateAddress
    @AddressID      INT,
    @CustomerID     INT,
    @ApartmentNumber INT,
    @FloorNumber    INT,
    @PostalCode     VARCHAR(20),
    @City           VARCHAR(50),
    @StreetName     VARCHAR(100),
    @BuildingNumber INT
AS
BEGIN
    UPDATE Address
    SET CustomerID      = @CustomerID,
        ApartmentNumber = @ApartmentNumber,
        FloorNumber     = @FloorNumber,
        PostalCode      = @PostalCode,
        City            = @City,
        StreetName      = @StreetName,
        BuildingNumber  = @BuildingNumber
    WHERE AddressID = @AddressID;
END;
GO

CREATE OR ALTER PROCEDURE DeleteAddress
    @AddressID INT
AS
BEGIN
    BEGIN TRANSACTION;

   
    DELETE FROM Shipment
    WHERE AddressID = @AddressID;

    DELETE FROM Address
    WHERE AddressID = @AddressID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE GetAllAddress
AS
BEGIN
    SELECT * FROM Address;
END;
GO

CREATE OR ALTER PROCEDURE GetAddressByCustomer
    @CustomerID INT
AS
BEGIN
    SELECT * FROM Address
    WHERE CustomerID = @CustomerID;
END;
GO


--cATEGORY 

GO
CREATE OR ALTER PROCEDURE AddCategory
    @CategoryID     INT,
    @CategoryName   VARCHAR(100),
    @Description    TEXT
AS
BEGIN
    INSERT INTO Category (CategoryID, CategoryName, [Description])
    VALUES (@CategoryID, @CategoryName, @Description);
END;
GO

CREATE OR ALTER PROCEDURE UpdateCategory
    @CategoryID     INT,
    @CategoryName   VARCHAR(100),
    @Description    TEXT
AS
BEGIN
    UPDATE Category
    SET CategoryName    = @CategoryName,
        [Description]   = @Description
    WHERE CategoryID = @CategoryID;
END;
GO

CREATE OR ALTER PROCEDURE DeleteCategory
    @CategoryID INT
AS
BEGIN
    BEGIN TRANSACTION;

    -- Delete reviews of products in this category
    DELETE FROM Review
    WHERE ProductID IN (SELECT ProductID FROM Product WHERE CategoryID = @CategoryID);

    -- Delete cart items of products in this category
    DELETE FROM CartItem
    WHERE ProductID IN (SELECT ProductID FROM Product WHERE CategoryID = @CategoryID);

    -- Delete order items of products in this category
    DELETE FROM OrderItem
    WHERE ProductID IN (SELECT ProductID FROM Product WHERE CategoryID = @CategoryID);

    -- Delete products in this category
    DELETE FROM Product
    WHERE CategoryID = @CategoryID;

    -- Delete category
    DELETE FROM Category
    WHERE CategoryID = @CategoryID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE GetAllCategory
AS
BEGIN
    SELECT * FROM Category;
END;
GO


--PRODUCT

GO
CREATE OR ALTER PROCEDURE AddProduct
    @ProductID      INT,
    @ProductName    VARCHAR(255),
    @Description    TEXT,
    @UnitPrice      DECIMAL(18,2),
    @StockQuantity  INT,
    @ProductStatus  VARCHAR(50),
    @CategoryID     INT,
    @SellerID       INT
AS
BEGIN
    INSERT INTO Product (ProductID, ProductName, [Description], UnitPrice, StockQuantity, ProductStatus, CategoryID, SellerID)
    VALUES (@ProductID, @ProductName, @Description, @UnitPrice, @StockQuantity, @ProductStatus, @CategoryID, @SellerID);
END;
GO

CREATE OR ALTER PROCEDURE UpdateProduct
    @ProductID      INT,
    @ProductName    VARCHAR(255),
    @Description    TEXT,
    @UnitPrice      DECIMAL(18,2),
    @StockQuantity  INT,
    @ProductStatus  VARCHAR(50),
    @CategoryID     INT,
    @SellerID       INT
AS
BEGIN
    UPDATE Product
    SET ProductName     = @ProductName,
        [Description]   = @Description,
        UnitPrice       = @UnitPrice,
        StockQuantity   = @StockQuantity,
        ProductStatus   = @ProductStatus,
        CategoryID      = @CategoryID,
        SellerID        = @SellerID
    WHERE ProductID = @ProductID;
END;
GO

CREATE OR ALTER PROCEDURE DeleteProduct
    @ProductID INT
AS
BEGIN
    BEGIN TRANSACTION;

    DELETE FROM Review
    WHERE ProductID = @ProductID;

    DELETE FROM CartItem
    WHERE ProductID = @ProductID;

    DELETE FROM OrderItem
    WHERE ProductID = @ProductID;

    DELETE FROM Product
    WHERE ProductID = @ProductID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE GetAllProduct
AS
BEGIN
    SELECT * FROM Product;
END;
GO

CREATE OR ALTER PROCEDURE GetProductsByCategory
    @CategoryID INT
AS
BEGIN
    SELECT * FROM Product
    WHERE CategoryID = @CategoryID
    AND ProductStatus = 'Available';
END;
GO

CREATE OR ALTER PROCEDURE SearchProducts
    @Keyword VARCHAR(255)
AS
BEGIN
    SELECT * FROM Product
    WHERE ProductName LIKE '%' + @Keyword + '%'
    AND ProductStatus = 'Available';
END;
GO


--SHOPPING CART 

GO
CREATE OR ALTER PROCEDURE AddShoppingCart
    @CartID     INT,
    @CustomerID INT
AS
BEGIN
    INSERT INTO ShoppingCart (CartID, CustomerID, CreatedDate)
    VALUES (@CartID, @CustomerID, GETDATE());
END;
GO

CREATE OR ALTER PROCEDURE UpdateShoppingCart
    @CartID     INT,
    @CustomerID INT
AS
BEGIN
    UPDATE ShoppingCart
    SET CustomerID = @CustomerID
    WHERE CartID = @CartID;
END;
GO

CREATE OR ALTER PROCEDURE DeleteShoppingCart
    @CartID INT
AS
BEGIN
    BEGIN TRANSACTION;

    DELETE FROM CartItem
    WHERE CartID = @CartID;

    DELETE FROM ShoppingCart
    WHERE CartID = @CartID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE GetAllShoppingCart
AS
BEGIN
    SELECT * FROM ShoppingCart;
END;
GO

CREATE OR ALTER PROCEDURE GetCartByCustomer
    @CustomerID INT
AS
BEGIN
    SELECT
        sc.CartID,
        ci.ItemNo,
        ci.ProductID,
        p.ProductName,
        p.UnitPrice,
        ci.Quantity,
        (ci.Quantity * p.UnitPrice) AS LineTotal
    FROM ShoppingCart sc
    INNER JOIN CartItem ci ON sc.CartID = ci.CartID
    INNER JOIN Product  p  ON ci.ProductID = p.ProductID
    WHERE sc.CustomerID = @CustomerID;
END;
GO


--cart item

GO
CREATE OR ALTER PROCEDURE GetAllCartItem
AS
BEGIN
    SELECT * FROM CartItem;
END;
GO

CREATE OR ALTER PROCEDURE AddCartItem
    @CartID     INT,
    @ItemNo     INT,
    @Quantity   INT,
    @ProductID  INT
AS
BEGIN
    INSERT INTO CartItem (CartID, ItemNo, Quantity, ProductID)
    VALUES (@CartID, @ItemNo, @Quantity, @ProductID);
END;
GO

CREATE OR ALTER PROCEDURE UpdateCartItem
    @CartID     INT,
    @ItemNo     INT,
    @Quantity   INT,
    @ProductID  INT
AS
BEGIN
    UPDATE CartItem
    SET Quantity    = @Quantity,
        ProductID   = @ProductID
    WHERE CartID = @CartID
      AND ItemNo = @ItemNo;
END;
GO

CREATE OR ALTER PROCEDURE DeleteCartItem
    @CartID INT,
    @ItemNo INT
AS
BEGIN
    DELETE FROM CartItem
    WHERE CartID = @CartID
      AND ItemNo = @ItemNo;
END;
GO


-- order

GO
CREATE OR ALTER PROCEDURE AddOrder
    @OrderID    INT,
    @CustomerID INT,
    @Status     VARCHAR(50)
AS
BEGIN
    INSERT INTO [Order] (OrderID, CustomerID, [Date], [Status])
    VALUES (@OrderID, @CustomerID, GETDATE(), @Status);
END;
GO

CREATE OR ALTER PROCEDURE UpdateOrder
    @OrderID    INT,
    @CustomerID INT,
    @Status     VARCHAR(50)
AS
BEGIN
    UPDATE [Order]
    SET CustomerID  = @CustomerID,
        [Status]    = @Status
    WHERE OrderID = @OrderID;
END;
GO

GO
CREATE OR ALTER PROCEDURE DeleteOrder
    @OrderID INT
AS
BEGIN
    BEGIN TRANSACTION;

    --restore stock

    UPDATE p
    SET p.StockQuantity = p.StockQuantity + oi.Quantity
    FROM Product p
    INNER JOIN OrderItem oi
        ON p.ProductID = oi.ProductID
    WHERE oi.OrderID = @OrderID;

    --update status

    UPDATE Product
    SET ProductStatus =
        CASE
            WHEN StockQuantity <= 0 THEN 'Out of Stock'
            ELSE 'Available'
        END
    WHERE ProductID IN (
        SELECT ProductID
        FROM OrderItem
        WHERE OrderID = @OrderID
    );

    

    DELETE FROM Shipment
    WHERE OrderID = @OrderID;

    DELETE FROM Payment
    WHERE OrderID = @OrderID;

    DELETE FROM OrderItem
    WHERE OrderID = @OrderID;

   --delete order nafso
    DELETE FROM [Order]
    WHERE OrderID = @OrderID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE GetAllOrder
AS
BEGIN
    SELECT * FROM [Order];
END;
GO




-- order item

GO
CREATE OR ALTER PROCEDURE GetAllOrderItem
AS
BEGIN
    SELECT * FROM OrderItem;
END;
GO

CREATE OR ALTER PROCEDURE GetOrderItemsByOrder
    @OrderID INT
AS
BEGIN
    SELECT
        oi.OrderID,
        oi.ItemNo,
        oi.ProductID,
        p.ProductName,
        oi.Quantity,
        oi.UnitPrice,
        (oi.Quantity * oi.UnitPrice) AS LineTotal
    FROM OrderItem oi
    INNER JOIN Product p ON oi.ProductID = p.ProductID
    WHERE oi.OrderID = @OrderID;
END;
GO

CREATE OR ALTER PROCEDURE AddOrderItem
    @OrderID    INT,
    @ItemNo     INT,
    @Quantity   INT,
    @UnitPrice  DECIMAL(18,2),
    @ProductID  INT
AS
BEGIN
    BEGIN TRANSACTION;

    -- Insert the order item
    INSERT INTO OrderItem (OrderID, ItemNo, Quantity, UnitPrice, ProductID)
    VALUES (@OrderID, @ItemNo, @Quantity, @UnitPrice, @ProductID);

    -- Decrease product stock
    UPDATE Product
    SET StockQuantity = StockQuantity - @Quantity
    WHERE ProductID = @ProductID;

    -- Update product status based on new stock
    UPDATE Product
    SET ProductStatus =
        CASE
            WHEN StockQuantity <= 0 THEN 'Out of Stock'
            ELSE 'Available'
        END
    WHERE ProductID = @ProductID;

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE UpdateOrderItem
    @OrderID    INT,
    @ItemNo     INT,
    @Quantity   INT,
    @UnitPrice  DECIMAL(18,2),
    @ProductID  INT
AS
BEGIN
    DECLARE @OldQuantity    INT;
    DECLARE @OldProductID   INT;

    BEGIN TRANSACTION;

    -- Capture old values before update
    SELECT
        @OldQuantity    = Quantity,
        @OldProductID   = ProductID
    FROM OrderItem
    WHERE OrderID = @OrderID
      AND ItemNo   = @ItemNo;

    -- Update the order item
    UPDATE OrderItem
    SET Quantity    = @Quantity,
        UnitPrice   = @UnitPrice,
        ProductID   = @ProductID
    WHERE OrderID = @OrderID
      AND ItemNo   = @ItemNo;

    -- if Product changed so restore old stock, reduce new product stock
    IF @OldProductID <> @ProductID
    BEGIN
        UPDATE Product
        SET StockQuantity = StockQuantity + @OldQuantity
        WHERE ProductID = @OldProductID;

        UPDATE Product
        SET StockQuantity = StockQuantity - @Quantity
        WHERE ProductID = @ProductID;
    END

    -- if same product, only quantity changed
    ELSE
    BEGIN
        UPDATE Product
        SET StockQuantity = StockQuantity - (@Quantity - @OldQuantity)
        WHERE ProductID = @ProductID;
    END

    -- Update status for old product
    UPDATE Product
    SET ProductStatus =
        CASE
            WHEN StockQuantity <= 0 THEN 'Out of Stock'
            ELSE 'Available'
        END
    WHERE ProductID = @OldProductID;

    -- Update status for new product
    UPDATE Product
    SET ProductStatus =
        CASE
            WHEN StockQuantity <= 0 THEN 'Out of Stock'
            ELSE 'Available'
        END
    WHERE ProductID = @ProductID;

    COMMIT;
END;
GO

-- delete order item + restore stock
CREATE OR ALTER PROCEDURE DeleteOrderItem
    @OrderID INT,
    @ItemNo  INT
AS
BEGIN
    DECLARE @Qty        INT;
    DECLARE @ProductID  INT;

    BEGIN TRANSACTION;

    -- get el values before delete
    SELECT
        @Qty        = Quantity,
        @ProductID  = ProductID
    FROM OrderItem
    WHERE OrderID = @OrderID
      AND ItemNo   = @ItemNo;

    -- Delete the item
    DELETE FROM OrderItem
    WHERE OrderID = @OrderID
      AND ItemNo   = @ItemNo;

    -- Restore product stock
    UPDATE Product
    SET StockQuantity = StockQuantity + @Qty
    WHERE ProductID = @ProductID;

    -- Update product status
    UPDATE Product
    SET ProductStatus =
        CASE
            WHEN StockQuantity <= 0 THEN 'Out of Stock'
            ELSE 'Available'
        END
    WHERE ProductID = @ProductID;

    COMMIT;
END;
GO


-- payment

GO
CREATE OR ALTER PROCEDURE GetAllPayment
AS
BEGIN
    SELECT * FROM Payment;
END;
GO

--add payment + update order status if completed
CREATE OR ALTER PROCEDURE AddPayment
    @PaymentID  INT,
    @OrderID    INT,
    @Amount     DECIMAL(18,2),
    @Status     VARCHAR(50)
AS
BEGIN
    BEGIN TRANSACTION;

    INSERT INTO Payment (PaymentID, OrderID, Amount, [Date], [Status])
    VALUES (@PaymentID, @OrderID, @Amount, GETDATE(), @Status);

    -- FIX: Bracket [Status] — it is a reserved word
    IF @Status = 'Completed'
    BEGIN
        UPDATE [Order]
        SET [Status] = 'Processing'
        WHERE OrderID = @OrderID;
    END

    COMMIT;
END;
GO

-- update payment + sync order status
CREATE OR ALTER PROCEDURE UpdatePayment
    @PaymentID  INT,
    @Amount     DECIMAL(18,2),
    @Status     VARCHAR(50)
AS
BEGIN
    BEGIN TRANSACTION;

    UPDATE Payment
    SET Amount      = @Amount,
        [Status]    = @Status
    WHERE PaymentID = @PaymentID;

    -- If payment completed thenn order moves to Processing
    IF @Status = 'Completed'
    BEGIN
        UPDATE [Order]
        SET [Status] = 'Processing'
        WHERE OrderID = (SELECT OrderID FROM Payment WHERE PaymentID = @PaymentID);
    END

    -- if payment refunded then order moves to Cancelled
    IF @Status = 'Refunded'
    BEGIN
        UPDATE [Order]
        SET [Status] = 'Cancelled'
        WHERE OrderID = (SELECT OrderID FROM Payment WHERE PaymentID = @PaymentID);
    END

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE DeletePayment
    @PaymentID INT
AS
BEGIN
    DELETE FROM Payment
    WHERE PaymentID = @PaymentID;
END;
GO


--shipment

GO
CREATE OR ALTER PROCEDURE GetAllShipment
AS
BEGIN
    SELECT * FROM Shipment;
END;
GO

-- add shipment + update order status 
CREATE OR ALTER PROCEDURE AddShipment
    @ShipmentID     INT,
    @OrderID        INT,
    @DeliveryStatus VARCHAR(50),
    @TrackingNumber VARCHAR(100),
    @Date           DATETIME,
    @AddressID      INT
AS
BEGIN
    BEGIN TRANSACTION;

    INSERT INTO Shipment (ShipmentID, OrderID, DeliveryStatus, TrackingNumber, [Date], AddressID)
    VALUES (@ShipmentID, @OrderID, @DeliveryStatus, @TrackingNumber, @Date, @AddressID);

    IF @DeliveryStatus IN ('In Transit', 'Delivered')
    BEGIN
        UPDATE [Order]
        SET [Status] = 'Shipped'
        WHERE OrderID = @OrderID;
    END

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE UpdateShipment
    @ShipmentID     INT,
    @DeliveryStatus VARCHAR(50),
    @AddressID      INT
AS
BEGIN
    BEGIN TRANSACTION;

    UPDATE Shipment
    SET DeliveryStatus  = @DeliveryStatus,
        AddressID       = @AddressID
    WHERE ShipmentID = @ShipmentID;

    -- sync order status when shipment is delivered
    IF @DeliveryStatus = 'Delivered'
    BEGIN
        UPDATE [Order]
        SET [Status] = 'Delivered'
        WHERE OrderID = (SELECT OrderID FROM Shipment WHERE ShipmentID = @ShipmentID);
    END

    -- sync order status when shipment is returned
    IF @DeliveryStatus = 'Returned'
    BEGIN
        UPDATE [Order]
        SET [Status] = 'Cancelled'
        WHERE OrderID = (SELECT OrderID FROM Shipment WHERE ShipmentID = @ShipmentID);
    END

    -- sync order status when shipment goes in transit
    IF @DeliveryStatus = 'In Transit'
    BEGIN
        UPDATE [Order]
        SET [Status] = 'Shipped'
        WHERE OrderID = (SELECT OrderID FROM Shipment WHERE ShipmentID = @ShipmentID);
    END

    COMMIT;
END;
GO

CREATE OR ALTER PROCEDURE DeleteShipment
    @ShipmentID INT
AS
BEGIN
    DELETE FROM Shipment
    WHERE ShipmentID = @ShipmentID;
END;
GO

CREATE OR ALTER PROCEDURE GetShipmentByOrder
    @OrderID INT
AS
BEGIN
    SELECT
        s.ShipmentID,
        s.OrderID,
        s.DeliveryStatus,
        s.TrackingNumber,
        s.[Date],
        a.City,
        a.StreetName,
        a.BuildingNumber,
        a.ApartmentNumber
    FROM Shipment s
    INNER JOIN Address a ON s.AddressID = a.AddressID
    WHERE s.OrderID = @OrderID;
END;
GO


--review

GO
CREATE OR ALTER PROCEDURE GetAllReview
AS
BEGIN
    SELECT * FROM Review;
END;
GO

CREATE OR ALTER PROCEDURE AddReview
    @ReviewID   INT,
    @CustomerID INT,
    @ProductID  INT,
    @Rate       INT,
    @Comment    TEXT
AS
BEGIN
    INSERT INTO Review (ReviewID, CustomerID, ProductID, Rate, [Date], Comment)
    VALUES (@ReviewID, @CustomerID, @ProductID, @Rate, GETDATE(), @Comment);
END;
GO

CREATE OR ALTER PROCEDURE UpdateReview
    @ReviewID   INT,
    @Rate       INT,
    @Comment    TEXT
AS
BEGIN
    UPDATE Review
    SET Rate    = @Rate,
        Comment = @Comment
    WHERE ReviewID = @ReviewID;
END;
GO

CREATE OR ALTER PROCEDURE DeleteReview
    @ReviewID INT
AS
BEGIN
    DELETE FROM Review
    WHERE ReviewID = @ReviewID;
END;
GO

CREATE OR ALTER PROCEDURE GetReviewsByProduct
    @ProductID INT
AS
BEGIN
    SELECT
        r.ReviewID,
        r.Rate,
        r.Comment,
        r.[Date],
        c.Fname + ' ' + c.Lname AS CustomerName
    FROM Review r
    INNER JOIN Customer c ON r.CustomerID = c.CustomerID
    WHERE r.ProductID = @ProductID
    ORDER BY r.[Date] DESC;
END;
GO


--==============
GO
CREATE OR ALTER PROCEDURE GetOrdersByCustomer
    @CustomerID INT
AS
BEGIN
    SELECT
        o.OrderID,
        o.[Date],
        o.[Status],
        ISNULL(SUM(oi.Quantity * oi.UnitPrice), 0) AS TotalAmount
    FROM [Order] o
    LEFT JOIN OrderItem oi
        ON o.OrderID = oi.OrderID
    WHERE o.CustomerID = @CustomerID
    GROUP BY
        o.OrderID,
        o.[Date],
        o.[Status]
    ORDER BY
        o.[Date] DESC;
END;
GO
--================
CREATE OR ALTER PROCEDURE GetOrderItemsByOrder
    @OrderID INT
AS
BEGIN
    SELECT
        oi.ItemNo,
        p.ProductName,
        oi.Quantity,
        oi.UnitPrice,
        (oi.Quantity * oi.UnitPrice) AS Total
    FROM OrderItem oi
    JOIN Product p
        ON oi.ProductID = p.ProductID
    WHERE oi.OrderID = @OrderID;
END;
GO


--====
CREATE OR ALTER PROCEDURE GetCartItemByProduct
    @CartID INT,
    @ProductID INT
AS
BEGIN
    SELECT * FROM CartItem
    WHERE CartID = @CartID AND ProductID = @ProductID
END;


--functions

GO
CREATE OR ALTER FUNCTION CalculateOrderTotal
(
    @OrderID INT
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = ISNULL(SUM(Quantity * UnitPrice), 0)
    FROM OrderItem
    WHERE OrderID = @OrderID;

    RETURN @Total;
END;
GO