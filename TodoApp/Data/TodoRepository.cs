using Dapper;
using MySqlConnector;
using TodoApp.Models;

namespace TodoApp.Data
{
    public interface ITodoRepository
    {
        Task<IEnumerable<Todo>> GetAllTodosAsync();
        Task<Todo> GetTodoByIdAsync(int id);
        Task<int> AddTodoAsync(Todo todo);
        Task UpdateTodoAsync(Todo todo);
        Task DeleteTodoAsync(int id);
    }

    public class TodoRepository : ITodoRepository
    {
        private readonly string _connectionString;

        public TodoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<IEnumerable<Todo>> GetAllTodosAsync()
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var todos = await connection.QueryAsync<Todo>(
                    "SELECT id as Id, title as Title, is_completed as IsCompleted, created_at as CreatedAt FROM todos ORDER BY created_at DESC"
                );
                return todos;
            }
        }

        public async Task<Todo> GetTodoByIdAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var todo = await connection.QueryFirstOrDefaultAsync<Todo>(
                    "SELECT id as Id, title as Title, is_completed as IsCompleted, created_at as CreatedAt FROM todos WHERE id = @Id",
                    new { Id = id }
                );
                return todo;
            }
        }

        public async Task<int> AddTodoAsync(Todo todo)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                var result = await connection.ExecuteAsync(
                    "INSERT INTO todos (title, is_completed, created_at) VALUES (@Title, @IsCompleted, @CreatedAt)",
                    new
                    {
                        Title = todo.Title,
                        IsCompleted = todo.IsCompleted,
                        CreatedAt = todo.CreatedAt
                    }
                );
                return result;
            }
        }

        public async Task UpdateTodoAsync(Todo todo)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(
                    "UPDATE todos SET title = @Title, is_completed = @IsCompleted WHERE id = @Id",
                    new
                    {
                        Title = todo.Title,
                        IsCompleted = todo.IsCompleted,
                        Id = todo.Id
                    }
                );
            }
        }

        public async Task DeleteTodoAsync(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                await connection.ExecuteAsync(
                    "DELETE FROM todos WHERE id = @Id",
                    new { Id = id }
                );
            }
        }
    }
}
