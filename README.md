# Todo Application - ASP.NET Core MVC

A server-side rendered Todo application for managing tasks with create, read, update, and delete operations.

## Technology Stack

- **Framework**: ASP.NET Core MVC
- **Database**: MySQL
- **ORM**: Dapper (raw SQL, parameterized queries)
- **View Engine**: Razor Views (.cshtml)
- **Language**: C#

## How to Run

### Prerequisites
- .NET SDK 10.0+
- MySQL 8.0+

### Steps

1. **Setup Database**
   ```bash
   mysql -u root -p < database-setup.sql
   ```

2. **Configure Connection String**
   
   Edit `TodoApp/appsettings.json` and update password:
   ```json
   "DefaultConnection": "Server=localhost;Database=todo_db;User=root;Password=YOUR_PASSWORD;"
   ```

3. **Run Application**
   ```bash
   cd TodoApp
   dotnet run
   ```

4. **Access App**
   
   Open browser:  `http://localhost:5125`

---

**Features**: Create, Read, Update, Delete todos | Server-side rendered HTML | MySQL persistence
