INSERT INTO [Users] (
    [Name],
    [UserName],
    [Password],
    [Email],
    [UserRole],
    [IsDisable]
)
VALUES (
    'Super Admin',
    'SuperAdmin',
    'JxNGvi6if82fQBQEcrk+LpX5D5NpBRmBy2od3cp8SOU=', 
    'admin@example.com',
    '1',
    0
);

-- SuperAdmin
--Super@dmin


INSERT INTO [CompanyInfos] (
    [Name],
    [Phone],
    [WhatsApp],
    [WebSiteLink],
    [Email],
    [Email2],
    [DhakaOfficeAddress],
    [HeadOfficeAddress],
    [SpecialNotice],
    [FacebookPage],
    [FacebookPage2],
    [FacebookPage3],
    [Logo],
    [Bkash],
    [Nagad],
    [Rocket]
)
VALUES (
    'M/S Rabbi Nijum Enterprice',
    '01675112598',
    '01675112598',
    'https://www.boniyadi.com',
    'info@Nijum.com',
    'support@Nijum.com',
    'Kakoli Mil, Fulpur, Mymensingh',
    'Main Office Address',
    'Welcome to M/S Rabbi Nijum Enterprice!',
    'https://facebook.com/boniyadi',
    '',
    '',
    NULL,
    '017XXXXXXXX',
    '017XXXXXXXX',
    '017XXXXXXXX'
);


INSERT INTO UnitOfMeasurement (Id, Name, Description, IsDeleted) VALUES (1, 'pcs', 'piece',0);
INSERT INTO UnitOfMeasurement (Id, Name, Description,IsDeleted) VALUES (2, 'kg', 'kilogram',0);
INSERT INTO UnitOfMeasurement (Id, Name, Description,IsDeleted) VALUES (3, 'gm', 'gram',0);
INSERT INTO UnitOfMeasurement (Id, Name, Description,IsDeleted) VALUES (4, 'l', 'liter',0);
INSERT INTO UnitOfMeasurement (Id, Name, Description,IsDeleted) VALUES (5, 'ml', 'milliliter',0);
INSERT INTO UnitOfMeasurement (Id, Name, Description,IsDeleted) VALUES (6, 'm', 'meter',0);
INSERT INTO UnitOfMeasurement (Id, Name, Description,IsDeleted) VALUES (7, 'cm', 'centimeter',0);
INSERT INTO UnitOfMeasurement (Id, Name, Description,IsDeleted) VALUES (8, 'Na', 'other',0);


INSERT INTO ReasonofAdjustment (Id, Name, Description, IsDeleted)
VALUES 
(3, 'Theft/Loss', 'Stock reduced due to theft or loss',0),
(5, 'Stock Correction (Overstated Inventory)', 'Adjustment due to incorrect inventory count',0),
(6, 'Warehouse Transfer Out', 'Stock moved to another warehouse',0),
(7, 'Sample Given Out', 'Product sample given away',0),
(8, 'Donation/Gift', 'Product donated or gifted',0),
(9, 'Production Consumption', 'Stock consumed in production',0);


INSERT INTO Packaging (Id, Name, Description, IsDeleted)
VALUES
(1, 'Boxes', 'Used to package, store, or ship items. Common in retail and logistics.',0),
(2, 'Cartons', 'Foldable paperboard containers often used for food and consumer goods.',0),
(3, 'Bags', 'Flexible packaging for lightweight items like snacks or clothes.',0),
(4, 'Cans', 'Metal containers typically used for beverages, food, or chemicals.',0),
(5, 'Jars', 'Round containers made of glass or plastic with a wide mouth.',0),
(6, 'Bottles', 'Narrow-neck containers, often used for liquids like drinks or oils.',0),
(7, 'Tubes', 'Squeezable cylindrical containers for gels, creams, and pastes.',0),
(8, 'Trays', 'Flat packaging used for displaying or organizing items.',0),
(9, 'Containers', 'General term for reusable or single-use holders of various shapes and sizes.',0);


INSERT INTO ProductsSize (Id, Name, Description, IsDeleted)
VALUES
-- General Sizes
(1, 'Small', 'Small-sized',0),
(2, 'Medium', 'Medium-sized',0),
(3, 'Large', 'Large-sized',0),
(4, 'Family Pack', 'Larger packaging for family use',0),

-- Volume-based Sizes
(5, '100ml', '100 milliliters',0),
(6, '250ml', '250 milliliters',0),
(7, '500ml', '500 milliliters',0),
(8, '1L', '1 liter',0),
(9, '2L', ' 2 liters',0),

-- Weight-based Sizes
(10, '100g', '100 grams',0),
(11, '250g', '250 grams',0),
(12, '500g', '500 grams',0),
(13, '1kg', '1 kilogram',0),
(14, '5kg', '5 kilograms',0),
(15, '10kg', '10 kilograms',0);


INSERT INTO ExpenseType (Id, Name, Description, IsDeleted)
VALUES
(1, 'Electricity Bill', 'Monthly electricity expenses',0),
(2, 'Water Bill', 'Monthly water usage charges',0),
(3, 'Internet Bill', 'Monthly internet charges',0),
(4, 'Staff Salary', 'Salaries for staff members',0),
(7, 'Home Rent', 'Monthly house rent',0);


--Below data must be insert 11 to 17
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (1, N'Cash', N'Cash',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (2, N'bKash', N'bKash',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (3, N'Nagad', N'Nagad',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (4, N'Rocket', N'Rocket',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (10, N'DRS Payment', N'DRS Payment',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (11, N'Return Product', N'Return Product',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (12, N'Damage Product', N'Damage Product Adjustment',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (13, N'SR Discount', N'SR Discount',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (14, N'Shop Due', N'Shop Due',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (15, N'Daily Expense', N'Daily Expense',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (16, N'Claim', N'Company Discound Value Added',0)
INSERT [dbo].[PaymentMethod] ([Id], [Name], [Description], IsDeleted) VALUES (17, N'Extra Return Product', N'Extra Return Product',0)

INSERT INTO ShippingMethod (Id, Name, Description, IsDeleted)
VALUES 
(1, 'Courier Service', 'Delivery through a third-party courier provider',0),
(2, 'Self Pickup', 'Customer picks up the product from the store or warehouse',0),
(3, 'Bike Delivery', 'Local delivery using a bicycle or motorbike',0);

INSERT INTO CustomerType (Id, Name, Description, IsDeleted)
VALUES
(1, 'DSR', 'Distributor Sales Representative',0),
(2, 'SR', 'Sales Representative',0),
(3, 'Staff', 'Company staff or internal employee',0),
(4, 'Shop Owner', 'Retail shop owner or vendor',0),
(5, 'Retail Customer', 'Individual buying for personal use',0),
(6, 'Wholesale Buyer', 'Customer purchasing in bulk for resale',0),
(7, 'Online Customer', 'Customer ordering through online channels',0),
(8, 'Corporate Client', 'Company or business making bulk purchases',0);


INSERT INTO Road (Id, Name, Description, IsDeleted)
VALUES
(1, 'Fulpur', 'Fulpur',0),
(2, 'Tarakanda', 'Tarakanda',0),
(3, 'Rampur', 'Rampur',0);


INSERT INTO DailyExpenseType (Id, Name, Description, IsDeleted)
VALUES
(1, 'Fuel', 'Fuel costs for transport or generators',0),
(2, 'Personal Due', 'Personal Due',0),
(3, 'Bazar Khoroc', 'Bazar Khoroc',0),
(4, 'Guest Entertainment', 'Expenses for guest hospitality',0);


INSERT [dbo].[Shop] ([Id], [Area], [ShopOwner], [Number], [Name], [Description], [IsDeleted]) VALUES (1, N'Fulpur Mach Bazar', N'Nashir Khan', N'01398626320', N'Khan Enterprise', NULL, 0)
INSERT [dbo].[Shop] ([Id], [Area], [ShopOwner], [Number], [Name], [Description], [IsDeleted]) VALUES (2, N'Chuwrasta, fulpur', N'Shojib ', N'01623968526', N'Vai Vai Store', NULL, 0)

---- Add demo supplier data for testing purpose
--SET IDENTITY_INSERT [dbo].[Suppliers] ON 
--INSERT [dbo].[Suppliers] ([Id], [Name], [Phone], [Address], IsDisable) VALUES (1, N'ACI Foods Limited', NULL, NULL, 0)
--SET IDENTITY_INSERT [dbo].[Suppliers] OFF

--DELETE FROM Suppliers;
--DBCC CHECKIDENT ('Suppliers', RESEED, 0);

---- Add demo product category data for testing purpose
--SET IDENTITY_INSERT [dbo].[ProductCategories] ON 
--INSERT [dbo].[ProductCategories] ([Id], [Name], [Description], [ProductNo], IsDeleted) VALUES (1, N'Noodles', N'Noodles', 1000, 0)
--INSERT [dbo].[ProductCategories] ([Id], [Name], [Description], [ProductNo], IsDeleted) VALUES (2, N'Chips', N'Chips', 2000, 0)
--INSERT [dbo].[ProductCategories] ([Id], [Name], [Description], [ProductNo], IsDeleted) VALUES (3, N'Biskut', N'Biskut', 3000, 0)
--INSERT [dbo].[ProductCategories] ([Id], [Name], [Description], [ProductNo], IsDeleted) VALUES (4, N'Chocolate', N'Chocolate', 4000, 0)
--SET IDENTITY_INSERT [dbo].[ProductCategories] OFF

--DELETE FROM ProductCategories;
--DBCC CHECKIDENT ('ProductCategories', RESEED, 0);

---- Add demo product data for testing purpose

--SET IDENTITY_INSERT [dbo].[Products] ON 
--INSERT [dbo].[Products] ([Id], [ProductNo], [Name], [SellingPrice], [BuyingPrice], [ReOrderLevel], [StockQty], [IsFreeProductOffer], [SupplierId], [UnitOfMeasurementId], [ProductCategoryId], [PackagingId], [ProductsSizeId], [CartunToPiece], [BoxToPiece], [Piece]) VALUES (1, 3001, N'Nati', 20, 18, 100, 0, 0, 1, 3, 3, 3, 10, 120, 24, NULL)
--INSERT [dbo].[Products] ([Id], [ProductNo], [Name], [SellingPrice], [BuyingPrice], [ReOrderLevel], [StockQty], [IsFreeProductOffer], [SupplierId], [UnitOfMeasurementId], [ProductCategoryId], [PackagingId], [ProductsSizeId], [CartunToPiece], [BoxToPiece], [Piece]) VALUES (2, 2001, N'Pran Potato', 15, 10, 0, 2350, 0, 1, 3, 2, 3, 10, 24, 12, NULL)
--INSERT [dbo].[Products] ([Id], [ProductNo], [Name], [SellingPrice], [BuyingPrice], [ReOrderLevel], [StockQty], [IsFreeProductOffer], [SupplierId], [UnitOfMeasurementId], [ProductCategoryId], [PackagingId], [ProductsSizeId], [CartunToPiece], [BoxToPiece], [Piece]) VALUES (3, 1001, N'Noodls', 40, 35, 88, 0, 0, 1, 3, 1, 1, 11, 44, 12, NULL)
--SET IDENTITY_INSERT [dbo].[Products] OFF

--DELETE FROM Products;
--DBCC CHECKIDENT ('Products', RESEED, 0);

-- Add demo Staff data for testing purpose

--SET IDENTITY_INSERT [dbo].[Customers] ON 
--INSERT [dbo].[Customers] ([Id], [CustomerTypeId], [Name], [Email], [HouseName], [HouseNumber], [Village], [Upazilla], [District], [Phone], [OptionalPhone], IsDisable) VALUES (1, 1, N'Faruk', NULL, NULL, NULL, N'Gudaria', N'Phulpur', N'Mymensingh', N'01408988949', NULL, 0)
--INSERT [dbo].[Customers] ([Id], [CustomerTypeId], [Name], [Email], [HouseName], [HouseNumber], [Village], [Upazilla], [District], [Phone], [OptionalPhone], IsDisable) VALUES (2, 2, N'Suhag', NULL, NULL, NULL, N'Sorchapur', N'Haluagat', N'Mymensingh', N'01955165280', NULL, 0)
--INSERT [dbo].[Customers] ([Id], [CustomerTypeId], [Name], [Email], [HouseName], [HouseNumber], [Village], [Upazilla], [District], [Phone], [OptionalPhone], IsDisable) VALUES (3, 3, N'Haiul', NULL, NULL, NULL, N'Katuli', N'Phulpur', N'Mymensingh', N'01339455716', NULL, 0)
--INSERT [dbo].[Customers] ([Id], [CustomerTypeId], [Name], [Email], [HouseName], [HouseNumber], [Village], [Upazilla], [District], [Phone], [OptionalPhone], IsDisable) VALUES (4, 4, N'Masud', NULL, NULL, NULL, N'Mukamia', N'Phulpur', N'Mymensingh', N'01906843201', NULL, 0)
--SET IDENTITY_INSERT [dbo].[Customers] OFF

--DELETE FROM Customers;
--DBCC CHECKIDENT ('Customers', RESEED, 0);

--UPDATE Products
--SET StockQty = 0;

-- --These tables likely have foreign key constraints, so use DELETE + RESEED
--DELETE FROM TransactionHistories;
--DBCC CHECKIDENT ('TransactionHistories', RESEED, 0);

--DELETE FROM SupplierPaymentHistories;
--DBCC CHECKIDENT ('SupplierPaymentHistories', RESEED, 0);

--DELETE FROM CustomerPaymentHistories;
--DBCC CHECKIDENT ('CustomerPaymentHistories', RESEED, 0);

--DELETE FROM SRPaymentHistories;
--DBCC CHECKIDENT ('SRPaymentHistories', RESEED, 0);

--DELETE FROM SRDiscounts;
--DBCC CHECKIDENT ('SRDiscounts', RESEED, 0);

--DELETE FROM PurchaseDetails;
--DBCC CHECKIDENT ('PurchaseDetails', RESEED, 0);

--DELETE FROM Purchases;
--DBCC CHECKIDENT ('Purchases', RESEED, 0);

--DELETE FROM ProductConsumptions;
--DBCC CHECKIDENT ('ProductConsumptions', RESEED, 0);

--DELETE FROM Expenses;
--DBCC CHECKIDENT ('Expenses', RESEED, 0);

--DELETE FROM DSRShopPaymentHistories;
--DBCC CHECKIDENT ('DSRShopPaymentHistories', RESEED, 0);

--DELETE FROM DSRShopDues;
--DBCC CHECKIDENT ('DSRShopDues', RESEED, 0);

--DELETE FROM DamageProducts;
--DBCC CHECKIDENT ('DamageProducts', RESEED, 0);

--DELETE FROM DamageProductReturns;
--DBCC CHECKIDENT ('DamageProductReturns', RESEED, 0);

--DELETE FROM DamageProductReturnDetails;
--DBCC CHECKIDENT ('DamageProductReturnDetails', RESEED, 0);

--DELETE FROM DamageProductHandovers;
--DBCC CHECKIDENT ('DamageProductHandovers', RESEED, 0);

--DELETE FROM DamageProductHandoverPaymentHistories;
--DBCC CHECKIDENT ('DamageProductHandoverPaymentHistories', RESEED, 0);

--DELETE FROM DamageProductHandoverDetails;
--DBCC CHECKIDENT ('DamageProductHandoverDetails', RESEED, 0);

--DELETE FROM CustomerProductReturns;
--DBCC CHECKIDENT ('CustomerProductReturns', RESEED, 0);

--DELETE FROM CustomerProductReturnDetails;
--DBCC CHECKIDENT ('CustomerProductReturnDetails', RESEED, 0);


--DELETE FROM FreeProductOffers;
--DBCC CHECKIDENT ('FreeProductOffers', RESEED, 0);

--DELETE FROM OrderDetails;
--DBCC CHECKIDENT ('OrderDetails', RESEED, 0);

--DELETE FROM OrderPaymentHistories;
--DBCC CHECKIDENT ('OrderPaymentHistories', RESEED, 0);

--DELETE FROM DailyExpenses;
--DBCC CHECKIDENT ('DailyExpenses', RESEED, 0);


--DELETE FROM Orders;
--DBCC CHECKIDENT ('Orders', RESEED, 0);


----DELETE FROM UnitOfMeasurement ;
----DELETE FROM ReasonofAdjustment ;
----DELETE FROM Packaging ;
----DELETE FROM ProductsSize ;
----DELETE FROM ExpenseType ;
----DELETE FROM PaymentMethod ;
----DELETE FROM ShippingMethod ;
----DELETE FROM CustomerType ;
----DELETE FROM Road ;
----DELETE FROM DailyExpenseType

----DELETE Customers FROM ProductConsumptions ;
---- 1. Drop the index that depends on CustomerId
--DROP INDEX [IX_ProductConsumptions_CustomerId] ON [dbo].[ProductConsumptions];
--GO

---- 2. Drop the column
--ALTER TABLE [dbo].[ProductConsumptions]
--DROP COLUMN [CustomerId];
--GO
