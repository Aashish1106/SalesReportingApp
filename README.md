# Sales Reporting Application

A comprehensive .NET application for importing order data from Excel/Google Sheets and generating interactive sales reports with filtering and analytics.

## Project Structure

```
SalesReportingApp/
├── SalesReportingApp.Domain/          # Domain entities and enums
├── SalesReportingApp.Repository/      # Data access layer with EF Core
├── SalesReportingApp.Service/         # Business logic layer
└── SalesReportingApp.Web/             # ASP.NET Core MVC application
```

## Technologies Used

### Backend
- **ASP.NET Core 8.0** - Web framework
- **Entity Framework Core 8.0** - ORM
- **SQL Server** - Database
- **EPPlus 7.0** - Excel file processing
- **Serilog** - Logging framework
- **AutoMapper** - Object mapping

### Frontend
- **Bootstrap 5.3** - UI framework
- **Chart.js** - Data visualizations
- **jQuery** - DOM manipulation and AJAX
- **DataTables** - Advanced table features

### Architecture Patterns
- Clean Architecture (Layered)
- Repository Pattern
- Dependency Injection
- Async/Await
- DTOs/ViewModels

## Database Schema

The application uses a normalized database with the following structure:

### Tables

**Orders**
- OrderId (PK)
- OrderDate
- CustomerId
- TotalAmount
- PaymentType (enum)
- SalePinType (enum)
- CreatedAt

**OrderItems**
- OrderItemId (PK)
- OrderId (FK)
- ProductId (FK)
- Quantity
- Price
- Amount

**Products**
- ProductId (PK)
- ProductName
- Description

**Customers**
- CustomerId (PK)
- CustomerName
- Email
- Phone

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK or later
- SQL Server 2019 or later (or SQL Server Express)
- Visual Studio 2022 or Visual Studio Code
- Git

### Installation Steps

1. **Clone the repository**
```bash
git clone https://github.com/yourusername/SalesReportingApp.git
cd SalesReportingApp
```

2. **Update Database Connection String**

Edit `appsettings.json` in the Web project:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SalesReportingDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

3. **Apply Database Migrations**
```bash
cd SalesReportingApp.Web
dotnet ef database update
```

4. **Restore NuGet Packages**
```bash
dotnet restore
```

5. **Run the Application**
```bash
dotnet run --project SalesReportingApp.Web
```

6. **Access the Application**

Open browser and navigate to: `https://localhost:5001` or `http://localhost:5000`

## Features

### 1. Data Import Module
- Upload Excel files (XLSX format) or import from Google Sheets
- Automatic validation of data (dates, prices, required fields)
- Enum mapping for PaymentType and SalePinType
- Import summary showing processed and skipped records
- Error logging for failed records

### 2. Interactive Reports Dashboard
- **Date Range Filter**: Select start and end dates
- **Product Filter**: Multi-select dropdown for products
- **Payment Type Filter**: Optional filter by payment method
- **Summary Section**: Payment breakdown with percentages
- **Visual Charts**: Pie and bar charts for payment distribution
- **Data Table**: 
  - Sortable columns (Date, Amount, Product)
  - Global search functionality
  - Server-side pagination (10 records per page)
  - Responsive design

### 3. Export Functionality (Bonus)
- Export filtered results to Excel
- Export to PDF with formatted layout

### 4. Performance Optimization
- Server-side filtering and pagination
- Memory caching for frequently accessed data
- Async operations for all I/O
- Efficient LINQ queries

### 5. Authentication (Bonus)
- JWT-based authentication
- Login/Register functionality
- Role-based access control

## Usage Guide

### Importing Data

1. Navigate to **Import** page from the menu
2. Click **Choose File** and select your Excel file
3. Click **Import Data**
4. Review the import summary showing:
   - Total records processed
   - Successfully imported records
   - Skipped/failed records with reasons

### Viewing Reports

1. Navigate to **Reports** page
2. Apply filters:
   - Select date range
   - Choose products (optional)
   - Select payment types (optional)
3. Click **Apply Filters**
4. View:
   - Payment summary table with percentages
   - Visual charts (pie/bar)
   - Detailed order data table
5. Use search box for quick filtering
6. Export results using **Export to Excel** or **Export to PDF** buttons

## API Endpoints

### Import
- `POST /api/import/upload` - Upload and process Excel file

### Reports
- `GET /api/reports/summary` - Get payment summary
- `GET /api/reports/orders` - Get filtered order data (paginated)
- `GET /api/reports/export/excel` - Export to Excel
- `GET /api/reports/export/pdf` - Export to PDF

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration

## Testing

### Run Unit Tests
```bash
dotnet test
```

### Test Coverage
- Import service validation logic
- Report summary calculations
- Data validation rules
- Repository operations

## Development Notes

### Commit History
The repository contains incremental commits showing the development process:
- Initial project setup
- Added domain entities and enums
- Implemented repository layer with EF Core
- Created import service with validation
- Built reporting dashboard with filters
- Added Chart.js visualizations
- Implemented export functionality
- Added JWT authentication
- Performance optimization with caching
- Unit tests implementation

### Code Quality
- SOLID principles followed
- Clean code practices
- Comprehensive error handling
- Logging at all layers
- Async/await throughout
- Proper dependency injection

## Architecture Overview

### Domain Layer
Contains core business entities, enums, and interfaces. No dependencies on other layers.

**Key Classes:**
- Order
- OrderItem
- Product
- Customer
- PaymentType (enum)
- SalePinType (enum)

### Repository Layer
Handles all database operations using Entity Framework Core.

**Key Components:**
- ApplicationDbContext
- Generic Repository<T>
- OrderRepository
- ProductRepository
- Unit of Work pattern

### Service Layer
Contains business logic and orchestrates repository operations.

**Key Services:**
- ImportService - Handles Excel import and validation
- ReportService - Generates reports and summaries
- AuthService - JWT authentication logic

### Web Layer
ASP.NET Core MVC application with API controllers.

**Key Controllers:**
- ImportController - File upload and import
- ReportsController - Dashboard and data endpoints
- AuthController - Login/register

## Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure Windows Authentication or SQL Authentication is configured

### Import Failures
- Check Excel file format (XLSX)
- Verify column headers match expected format
- Review error logs in Logs folder

### Performance Issues
- Enable caching in appsettings.json
- Check database indexes
- Review query execution plans

## Future Enhancements

- Real-time data refresh with SignalR
- Advanced analytics and forecasting
- Email notifications for imports
- Scheduled automatic imports
- Multi-tenant support
- Mobile responsive improvements

## License

MIT License

## Contact

For questions or support, please open an issue on GitHub.

---

**Developed as part of .NET Developer Practical Assessment**
