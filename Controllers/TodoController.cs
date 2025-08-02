using Microsoft.AspNetCore.Mvc;
using ToDoMVCApp.Models;

namespace ToDoMVCApp.Controllers
{
    public class TodoController : Controller
    {
        private static List<TodoItem> todos = new();

        public IActionResult Index()
        {
            return View(todos);
        }

        [HttpPost]
        public IActionResult Add(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {
                todos.Add(new TodoItem
                {
                    Id = todos.Count + 1,
                    Title = title,
                    IsCompleted = false,
                    CreatedAt = DateTime.Now
                });
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var item = todos.FirstOrDefault(x => x.Id == id);
            if (item != null) todos.Remove(item);
            return RedirectToAction("Index");
        }

        public IActionResult Complete(int id)
        {
            var item = todos.FirstOrDefault(x => x.Id == id);
            if (item != null) item.IsCompleted = true;
            return RedirectToAction("Index");
        }
    }
}
