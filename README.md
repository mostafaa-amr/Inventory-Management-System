# Inventory-Management-System
A simple console-based Inventory Management System developed in C# to demonstrate the core principles of Object-Oriented Programming (OOP). The application allows users to manage products and suppliers through an interactive menu, including adding, removing, updating, and displaying inventory items.

Features
Add new products with supplier information
Remove products by ID
Update product price and quantity
Display all products in the inventory
Console-based menu for user interaction
Input validation to prevent invalid numeric entries
OOP Concepts Demonstrated
Encapsulation: Private fields with public properties in classes such as Item, Product, and Supplier
Abstraction: The Inventory class hides the internal storage of products and exposes simple methods for managing them
Inheritance: Product inherits common properties (Id and Name) from the Item base class
Polymorphism: Product overrides the DisplayInfo() method from Item
Interface: Inventory implements IInventoryOperations, which defines the required inventory operations
Project Structure
Program.cs – Main entry point and user interface
IInventoryOperations.cs – Interface defining inventory operations
Item.cs – Base class for common item properties
Product.cs – Product class with price, quantity, and supplier
Supplier.cs – Supplier information class
Inventory.cs – Core inventory management logic
Technologies Used
C#
.NET Console Application
Object-Oriented Programming (OOP)
Purpose

This project was created as a university assignment to practice designing and implementing a real-world application using OOP concepts in C#.
