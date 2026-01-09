-- FoodHub Management System Database Setup
-- SQL Server Database Creation Script

-- Create Database
CREATE DATABASE FoodHubManagement;
GO

USE FoodHubManagement;
GO

-- Create Customers Table
CREATE TABLE Customers (
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(100) NOT NULL,
    NIC NVARCHAR(20) UNIQUE NOT NULL,
    DateOfBirth DATE NOT NULL,
    ContactNumber NVARCHAR(15) NOT NULL,
    LocationNo NVARCHAR(10),
    Lane NVARCHAR(50),
    Street NVARCHAR(50),
    City NVARCHAR(50) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Create Food Items Table
CREATE TABLE FoodItems (
    ItemNumber INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL,
    ItemCategory NVARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Create Ingredients Table
CREATE TABLE Ingredients (
    IngredientID INT IDENTITY(1,1) PRIMARY KEY,
    IngredientName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255),
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Create Food Item Ingredients Junction Table
CREATE TABLE FoodItemIngredients (
    FoodItemID INT,
    IngredientID INT,
    Quantity NVARCHAR(50),
    PRIMARY KEY (FoodItemID, IngredientID),
    FOREIGN KEY (FoodItemID) REFERENCES FoodItems(ItemNumber) ON DELETE CASCADE,
    FOREIGN KEY (IngredientID) REFERENCES Ingredients(IngredientID) ON DELETE CASCADE
);

-- Create Riders (Employees) Table
CREATE TABLE Riders (
    EmployeeNumber INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50),
    LastName NVARCHAR(50) NOT NULL,
    NIC NVARCHAR(20) UNIQUE NOT NULL,
    DateOfBirth DATE NOT NULL,
    ContactNumber NVARCHAR(15) NOT NULL,
    LicenseNumber NVARCHAR(20) UNIQUE NOT NULL,
    LocationNo NVARCHAR(10),
    Lane NVARCHAR(50),
    Street NVARCHAR(50),
    City NVARCHAR(50) NOT NULL,
    Age AS (DATEDIFF(YEAR, DateOfBirth, GETDATE())),
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Create Dependents Table
CREATE TABLE Dependents (
    DependentID INT IDENTITY(1,1) PRIMARY KEY,
    RiderEmployeeNumber INT NOT NULL,
    DependentName NVARCHAR(100) NOT NULL,
    Relationship NVARCHAR(50) NOT NULL,
    DateOfBirth DATE NOT NULL,
    FOREIGN KEY (RiderEmployeeNumber) REFERENCES Riders(EmployeeNumber) ON DELETE CASCADE
);

-- Create Motor Bikes Table
CREATE TABLE MotorBikes (
    VehicleRegistrationNumber NVARCHAR(20) PRIMARY KEY,
    Brand NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    EngineNumber NVARCHAR(50) UNIQUE NOT NULL,
    VehicleRegisteredDate DATE NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Create Bike Colors Table
CREATE TABLE BikeColors (
    ColorID INT IDENTITY(1,1) PRIMARY KEY,
    VehicleRegistrationNumber NVARCHAR(20),
    ColorName NVARCHAR(50) NOT NULL,
    FOREIGN KEY (VehicleRegistrationNumber) REFERENCES MotorBikes(VehicleRegistrationNumber) ON DELETE CASCADE
);

-- Create Orders Table
CREATE TABLE Orders (
    OrderNo INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    OrderTime TIME NOT NULL DEFAULT CAST(GETDATE() AS TIME),
    OrderStatus NVARCHAR(50) NOT NULL DEFAULT 'Pending',
    PaymentMethod NVARCHAR(50) NOT NULL,
    OrderAmount DECIMAL(10,2) NOT NULL CHECK (OrderAmount > 0),
    DispatchedTime DATETIME NULL,
    RiderEmployeeNumber INT NULL,
    VehicleRegistrationNumber NVARCHAR(20) NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    FOREIGN KEY (RiderEmployeeNumber) REFERENCES Riders(EmployeeNumber),
    FOREIGN KEY (VehicleRegistrationNumber) REFERENCES MotorBikes(VehicleRegistrationNumber)
);

-- Create Order Items Junction Table
CREATE TABLE OrderItems (
    OrderNo INT,
    ItemNumber INT,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2) NOT NULL,
    TotalPrice AS (Quantity * UnitPrice),
    PRIMARY KEY (OrderNo, ItemNumber),
    FOREIGN KEY (OrderNo) REFERENCES Orders(OrderNo) ON DELETE CASCADE,
    FOREIGN KEY (ItemNumber) REFERENCES FoodItems(ItemNumber)
);

-- Create Bike Assignment Table
CREATE TABLE BikeAssignments (
    AssignmentID INT IDENTITY(1,1) PRIMARY KEY,
    VehicleRegistrationNumber NVARCHAR(20) NOT NULL,
    RiderEmployeeNumber INT NOT NULL,
    AssignedDate DATE NOT NULL,
    StartMeterReading DECIMAL(10,2) NOT NULL,
    EndMeterReading DECIMAL(10,2) NULL,
    ReturnedDate DATE NULL,
    FOREIGN KEY (VehicleRegistrationNumber) REFERENCES MotorBikes(VehicleRegistrationNumber),
    FOREIGN KEY (RiderEmployeeNumber) REFERENCES Riders(EmployeeNumber)
);

-- Insert Sample Data

-- Sample Customers
INSERT INTO Customers (CustomerName, NIC, DateOfBirth, ContactNumber, LocationNo, Lane, Street, City) VALUES
('John Silva', '199512345678', '1995-05-15', '0771234567', '123', 'Main Lane', 'Galle Road', 'Colombo'),
('Mary Fernando', '198712345679', '1987-08-20', '0772345678', '456', 'Second Lane', 'Kandy Road', 'Kandy'),
('David Perera', '199012345680', '1990-12-10', '0773456789', '789', 'Third Lane', 'Matara Road', 'Matara'),
('Sarah Jayawardena', '199212345681', '1992-03-25', '0774567890', '321', 'Fourth Lane', 'Negombo Road', 'Negombo'),
('Michael De Silva', '198812345682', '1988-07-14', '0775678901', '654', 'Fifth Lane', 'Jaffna Road', 'Jaffna');

-- Sample Food Items
INSERT INTO FoodItems (ItemName, ItemCategory, Price) VALUES
('Chicken Burger', 'Burgers', 850.00),
('Beef Pizza', 'Pizza', 1200.00),
('Fish & Chips', 'Seafood', 950.00),
('Chicken Fried Rice', 'Rice', 750.00),
('Vegetable Sandwich', 'Sandwiches', 450.00),
('Chocolate Shake', 'Beverages', 350.00),
('French Fries', 'Sides', 300.00),
('Chicken Wings', 'Chicken', 650.00),
('Pasta Carbonara', 'Pasta', 890.00),
('Fruit Salad', 'Desserts', 400.00);

-- Sample Ingredients
INSERT INTO Ingredients (IngredientName, Description) VALUES
('Chicken Breast', 'Fresh chicken breast meat'),
('Beef Mince', 'Ground beef meat'),
('Fish Fillet', 'Fresh fish fillet'),
('Rice', 'Basmati rice'),
('Bread', 'Fresh bread slices'),
('Lettuce', 'Fresh lettuce leaves'),
('Tomato', 'Fresh tomatoes'),
('Onion', 'Fresh onions'),
('Cheese', 'Mozzarella cheese'),
('Potato', 'Fresh potatoes');

-- Sample Food Item Ingredients
INSERT INTO FoodItemIngredients (FoodItemID, IngredientID, Quantity) VALUES
(1, 1, '150g'), (1, 5, '2 slices'), (1, 6, '50g'),
(2, 2, '200g'), (2, 9, '100g'), (2, 7, '50g'),
(3, 3, '200g'), (3, 10, '300g'), (3, 6, '30g'),
(4, 1, '150g'), (4, 4, '200g'), (4, 8, '50g'),
(5, 5, '3 slices'), (5, 6, '50g'), (5, 7, '30g');

-- Sample Riders
INSERT INTO Riders (FirstName, MiddleName, LastName, NIC, DateOfBirth, ContactNumber, LicenseNumber, LocationNo, Lane, Street, City) VALUES
('Kasun', 'Chamara', 'Wickramasinghe', '199012345683', '1990-04-15', '0776789012', 'DL001234', '111', 'Rider Lane', 'Kandy Road', 'Colombo'),
('Nuwan', 'Pradeep', 'Gunasekara', '198812345684', '1988-09-22', '0777890123', 'DL001235', '222', 'Second Lane', 'Galle Road', 'Kandy'),
('Chaminda', 'Roshan', 'Jayasuriya', '199212345685', '1992-11-08', '0778901234', 'DL001236', '333', 'Third Lane', 'Matara Road', 'Matara'),
('Tharanga', 'Kumara', 'Silva', '199112345686', '1991-06-30', '0779012345', 'DL001237', '444', 'Fourth Lane', 'Negombo Road', 'Negombo'),
('Dinesh', 'Chathura', 'Fernando', '198912345687', '1989-02-18', '0770123456', 'DL001238', '555', 'Fifth Lane', 'Jaffna Road', 'Jaffna');

-- Sample Dependents
INSERT INTO Dependents (RiderEmployeeNumber, DependentName, Relationship, DateOfBirth) VALUES
(1, 'Sanduni Wickramasinghe', 'Wife', '1992-07-20'),
(1, 'Kavindi Wickramasinghe', 'Daughter', '2015-03-10'),
(2, 'Dilani Gunasekara', 'Wife', '1990-12-15'),
(3, 'Priyantha Jayasuriya', 'Father', '1965-05-25'),
(4, 'Kumari Silva', 'Mother', '1968-08-14');

-- Sample Motor Bikes
INSERT INTO MotorBikes (VehicleRegistrationNumber, Brand, Model, EngineNumber, VehicleRegisteredDate) VALUES
('CAB-1234', 'Honda', 'CBR150R', 'ENG001234', '2020-01-15'),
('CAB-1235', 'Yamaha', 'FZ-S', 'ENG001235', '2020-03-20'),
('CAB-1236', 'Bajaj', 'Pulsar NS200', 'ENG001236', '2021-06-10'),
('CAB-1237', 'TVS', 'Apache RTR 160', 'ENG001237', '2021-08-25'),
('CAB-1238', 'Hero', 'Xtreme 200R', 'ENG001238', '2022-01-30');

-- Sample Bike Colors
INSERT INTO BikeColors (VehicleRegistrationNumber, ColorName) VALUES
('CAB-1234', 'Red'), ('CAB-1234', 'Black'),
('CAB-1235', 'Blue'), ('CAB-1235', 'White'),
('CAB-1236', 'Green'), ('CAB-1236', 'Silver'),
('CAB-1237', 'Orange'), ('CAB-1237', 'Black'),
('CAB-1238', 'Purple'), ('CAB-1238', 'Gold');

-- Sample Orders
INSERT INTO Orders (CustomerID, OrderStatus, PaymentMethod, OrderAmount, RiderEmployeeNumber, VehicleRegistrationNumber) VALUES
(1, 'Delivered', 'Cash', 1500.00, 1, 'CAB-1234'),
(2, 'In Progress', 'Card', 2200.00, 2, 'CAB-1235'),
(3, 'Pending', 'Cash', 950.00, NULL, NULL),
(4, 'Dispatched', 'Card', 1250.00, 3, 'CAB-1236'),
(5, 'Delivered', 'Cash', 750.00, 4, 'CAB-1237');

-- Sample Order Items
INSERT INTO OrderItems (OrderNo, ItemNumber, Quantity, UnitPrice) VALUES
(1, 1, 1, 850.00), (1, 6, 2, 350.00),
(2, 2, 1, 1200.00), (2, 8, 1, 650.00), (2, 6, 1, 350.00),
(3, 3, 1, 950.00),
(4, 4, 1, 750.00), (4, 7, 1, 300.00), (4, 10, 1, 400.00),
(5, 4, 1, 750.00);

-- Sample Bike Assignments
INSERT INTO BikeAssignments (VehicleRegistrationNumber, RiderEmployeeNumber, AssignedDate, StartMeterReading, EndMeterReading, ReturnedDate) VALUES
('CAB-1234', 1, '2024-01-15', 15000.50, 15150.75, '2024-01-15'),
('CAB-1235', 2, '2024-01-15', 8500.25, NULL, NULL),
('CAB-1236', 3, '2024-01-16', 12000.00, 12085.30, '2024-01-16'),
('CAB-1237', 4, '2024-01-16', 9800.75, NULL, NULL),
('CAB-1238', 5, '2024-01-17', 6500.00, 6620.45, '2024-01-17');

GO

-- Create User for Application (Optional - for security demonstration)
CREATE LOGIN FoodHubUser WITH PASSWORD = 'FoodHub2024!';
CREATE USER FoodHubUser FOR LOGIN FoodHubUser;

-- Grant permissions
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO FoodHubUser;

GO

PRINT 'FoodHub Management Database setup completed successfully!';