# BookStore Console Application

A fully functional, object-oriented console application for managing a bookstore. Built with .NET 10.

## Features
- **Add/Remove/Search Books**: Manage inventory efficiently.
- **Support for Multiple Formats**: Built with the Open-Closed Principle. New formats (Paperback, E-Book, Audiobook) are supported without modifying core logic.
- **Customer & Order Management**: Register customers and process concurrent orders safely.
- **Statistics**: Calculate total revenue, top customers, and best-selling books.
- **Custom Rules**: Apply dynamic rules (e.g., global discounts) via delegates.
- **Stock Alerts**: Uses C# events to notify when a book runs out of stock.
- **Data Persistence**: Automatically saves and loads data asynchronously via JSON serialization.

## How to Run
1. Make sure you have the [.NET 10 SDK](https://dotnet.microsoft.com/) installed.
2. Clone this repository.
3. Open a terminal in the project directory.
4. Run the application:
   ```bash
   dotnet run
   ```

## Sample Usage
When the application starts, you'll be greeted by the interactive menu. From there, simply type the number of the action you'd like to perform.

> Example: Press `1` to add a new book, providing its format, title, author, price, and initial stock.

*(Insert Sample Screenshots of your running console here)*
