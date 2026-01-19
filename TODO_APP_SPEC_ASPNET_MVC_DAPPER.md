
# Todo Application Specification  
(ASP.NET Core MVC + MySQL + Dapper)

## Objective

Build a **simple server-side rendered Todo application** using **ASP.NET Core MVC**.

The application must:
- Use MVC with **server-side HTML rendering**
- Perform full CRUD operations on Todos
- Persist data in **MySQL**
- Interact with the database using **raw SQL via Dapper**
- Follow clean separation of concerns

This specification is authoritative and assessment-focused.

---

## Technology Stack

- Language: **C#**
- Framework: **ASP.NET Core MVC**
- Database: **MySQL (local installation)**
- Data Access: **Dapper (micro-ORM, raw SQL only)**
- View Engine: **Razor Views**
- Runtime: **.NET SDK (installed locally)**

Equivalent mental model:
> ASP.NET Core MVC + Razor + Dapper  
> ≈  
> Spring Boot + Thymeleaf + JdbcTemplate

---

## Application Type

- **Server-side rendered MVC application**
- Views must return **HTML pages**, not JSON
- No SPA frameworks
- No REST-only APIs

---

## Functional Requirements

### Todo Entity

Each Todo item must contain:

| Field | Type | Description |
|----|----|----|
| Id | INT | Primary key, auto-increment |
| Title | VARCHAR | Todo text |
| IsCompleted | BOOLEAN | Completion status |
| CreatedAt | DATETIME | Creation timestamp |

---

## CRUD Requirements

The application must support:

1. **Create Todo**
   - HTML form
   - POST request
2. **Read Todos**
   - List view
   - Server-rendered HTML
3. **Update Todo**
   - Edit form
   - Update title and completion status
4. **Delete Todo**
   - POST-based deletion

All actions must return views or redirects, not JSON.

---

## Routing Expectations

Recommended routes:

| Action | Method | Route |
|----|----|----|
| List Todos | GET | /todos |
| Create Todo | POST | /todos |
| Edit Todo | GET | /todos/edit/{id} |
| Update Todo | POST | /todos/edit/{id} |
| Delete Todo | POST | /todos/delete/{id} |

---

## View Requirements (Razor)

- Use `.cshtml` Razor views
- Minimum pages:
  - Todo list
  - Create/Edit form
- Views must:
  - Render models
  - Show validation errors
  - Use tag helpers

---

## Database Requirements

### MySQL Setup

- MySQL installed locally
- Database name: `todo_db`
- Connection string stored in:
  ```
  appsettings.json
  ```

### Table Definition

```sql
CREATE TABLE todos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    is_completed BOOLEAN NOT NULL DEFAULT FALSE,
    created_at DATETIME NOT NULL
);
```

---

## Data Access Rules (IMPORTANT)

- ❌ Do NOT use Entity Framework
- ❌ Do NOT use LINQ-to-Entities
- ❌ Do NOT use database migrations frameworks
- ✅ Use **Dapper only**
- ✅ Write **explicit SQL queries**
- ✅ Use parameterized queries (prevent SQL injection)

Dapper must be used as a **thin mapper only**, not as an abstraction layer.

---

## Repository Layer Design

The application must include a repository layer responsible for:

- Fetching all todos
- Fetching a todo by ID
- Inserting a new todo
- Updating an existing todo
- Deleting a todo

Repositories:
- Contain SQL
- Use Dapper directly
- Have no business logic

---

## Application Configuration

- Connection string in `appsettings.json`
- Environment: `Development`
- No hard-coded credentials in code

---

## Non-Goals (Explicitly Excluded)

The following must NOT be implemented:

- Entity Framework
- REST APIs returning JSON
- Authentication / Authorization
- Frontend frameworks (React, Angular, etc.)
- Docker / Dev Containers
- Cloud deployment

This is an **assessment-focused MVC application**.

---

## Validation Criteria

The application is correct if:

1. Pages render HTML views
2. Full CRUD works
3. Data persists in MySQL
4. Dapper is used with raw SQL
5. No Entity Framework is present
6. App runs using `dotnet run`

---

## Evaluation Focus

This assessment evaluates:
- MVC fundamentals
- Server-side rendering
- SQL knowledge
- Clean architecture
- Practical backend skills

Simplicity, clarity, and correctness are preferred.
