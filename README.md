# FoodHub Management System

## Overview
This is a Windows Forms application for managing a food delivery company's operations. The system is built using C# .NET Framework 4.0 and SQL Server.

## Features
- **Login System**: Hard-coded admin credentials (admin/admin123)
- **Customer Management**: Add, update, delete, and search customers
- **Food Items Management**: Manage food items with categories and pricing
- **Orders Management**: Handle food orders and delivery assignments
- **Reports**: Various reports for business analytics
- **Placeholder Forms**: Additional forms for riders, motor bikes, ingredients, etc.

## Database Setup
1. Run the SQL script located at `Database/FoodHubDB_Setup.sql` in SQL Server Management Studio
2. This will create the FoodHubManagement database with sample data
3. Update the connection string in `DatabaseHelper.cs` if needed

## Login Credentials
- Username: admin
- Password: admin123

## Project Structure
- **LoginForm**: Application entry point with authentication
- **MainDashboard**: Main navigation form
- **CustomersForm**: Complete customer management functionality
- **FoodItemsForm**: Complete food items management functionality
- **OrdersForm**: Complete orders management functionality
- **ReportsForm**: Basic reporting functionality
- **Other Forms**: Placeholder forms for future development

## Database Schema
The application uses the following main tables:
- Customers
- FoodItems
- Orders
- OrderItems
- Riders
- MotorBikes
- Ingredients
- Dependents
- BikeAssignments
- BikeColors
- FoodItemIngredients

## Requirements
- .NET Framework 4.0 or higher
- SQL Server (LocalDB, Express, or Full)
- Windows Forms Application

## Getting Started
1. Setup the database using the provided SQL script
2. Update connection string if necessary
3. Build and run the application
4. Use admin/admin123 to login

## Future Enhancements
- Complete implementation of all placeholder forms
- Advanced reporting features
- User role management
- Order tracking system
- Inventory management