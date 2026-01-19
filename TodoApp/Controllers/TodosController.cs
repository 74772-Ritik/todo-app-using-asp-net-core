using Microsoft.AspNetCore.Mvc;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TodosController : Controller
    {
        private readonly ITodoRepository _repository;

        public TodosController(ITodoRepository repository)
        {
            _repository = repository;
        }

        // GET: /todos
        public async Task<IActionResult> Index()
        {
            var todos = await _repository.GetAllTodosAsync();
            return View(todos);
        }

        // POST: /todos
        [HttpPost]
        public async Task<IActionResult> Index(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                var todo = new Todo
                {
                    Title = title,
                    IsCompleted = false,
                    CreatedAt = DateTime.Now
                };
                await _repository.AddTodoAsync(todo);
            }
            return RedirectToAction("Index");
        }

        // GET: /todos/edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            var todo = await _repository.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }
            return View(todo);
        }

        // POST: /todos/edit/{id}
        [HttpPost]
        public async Task<IActionResult> Edit(int id, string title, bool isCompleted)
        {
            var todo = await _repository.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            todo.Title = title;
            todo.IsCompleted = isCompleted;
            await _repository.UpdateTodoAsync(todo);

            return RedirectToAction("Index");
        }

        // POST: /todos/delete/{id}
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var todo = await _repository.GetTodoByIdAsync(id);
            if (todo == null)
            {
                return NotFound();
            }

            await _repository.DeleteTodoAsync(id);
            return RedirectToAction("Index");
        }
    }
}
