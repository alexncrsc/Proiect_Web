# Magazin Online

Magazin Online is an ASP.NET Core MVC web application designed to manage and display a variety of products. This project includes features for searching, viewing, creating, editing, and deleting products, as well as filtering products by categories.

## Features

- **Product Management**: Create, read, update, and delete products.
- **Category Management**: Filter products by categories (e.g., Auto, Casa, Haina).
- **Search Functionality**: Search for products by name.
- **User Authentication**: User login and authentication.
- **Logging**: Log various actions within the application.

## Technologies Used

- ASP.NET Core MVC
- Entity Framework Core
- Bootstrap
- jQuery

## Getting Started

### Prerequisites

- .NET 5.0 SDK or later
- SQL Server

### Installation

1. **Clone the repository**:
    ```bash
    git clone https://github.com/your-username/magazin-online.git
    cd magazin-online
    ```

2. **Set up the database**:
    - Update the `appsettings.json` file with your SQL Server connection string.
    - Run the following commands to apply migrations and create the database:
      ```bash
      dotnet ef database update
      ```

3. **Run the application**:
    ```bash
    dotnet run
    ```

4. **Open your browser**:
    - Navigate to `https://localhost:5001` to view the application.

## Project Structure

- **Controllers**: Contains the MVC controllers for handling HTTP requests.
- **Models**: Contains the data models and database context.
- **Views**: Contains the Razor views for rendering HTML content.
- **wwwroot**: Contains static files such as CSS, JavaScript, and images.

## Key Components

### Controllers

#### `ProductsController`

- **Index**: Displays a list of all products.
- **Details**: Displays details of a specific product.
- **Create**: Allows the creation of a new product.
- **Edit**: Allows editing of an existing product.
- **Delete**: Allows deletion of a product.
- **Search**: Handles the search functionality.
- **CategoryProducts**: Filters products by category.

### Models

- **Product**: Represents a product in the store.
- **Category**: Represents a product category.
- **ProductDBContext**: The database context for EF Core.

### Views

- **Shared**: Contains shared layout and partial views.
- **Products**: Contains views related to product management.


