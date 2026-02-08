using Microsoft.AspNetCore.Mvc;
using TodoApp.Models;

namespace TodoApp.Controllers
{
    public class TodoController : Controller
    {
        // dữ liệu giả
        static List<Todo> todos = new List<Todo>()
        {
            new Todo{ Id=1, Title="Đi chợ", IsDone=false },
            new Todo{ Id=2, Title="Chơi thể thao", IsDone=true },
            new Todo{ Id=3, Title="Chơi game", IsDone=false },
            new Todo{ Id=4, Title="Học bài", IsDone=true }
        };

        // ===== DANH SÁCH =====
        public IActionResult Index()
        {
            return View(todos);
        }

        // ===== CHI TIẾT =====
        public IActionResult Details(int id)
        {
            var t = todos.FirstOrDefault(x => x.Id == id);
            return View(t);
        }

        // ===== THÊM =====
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Todo t)
        {
            t.Id = todos.Max(x => x.Id) + 1;
            todos.Add(t);
            return RedirectToAction("Index");
        }

        // ===== SỬA =====
        public IActionResult Edit(int id)
        {
            var t = todos.FirstOrDefault(x => x.Id == id);
            return View(t);
        }

        [HttpPost]
        public IActionResult Edit(Todo t)
        {
            var old = todos.First(x => x.Id == t.Id);
            old.Title = t.Title;
            old.IsDone = t.IsDone;
            return RedirectToAction("Index");
        }

        // ===== XÓA =====
        public IActionResult Delete(int id)
        {
            var t = todos.FirstOrDefault(x => x.Id == id);
            todos.Remove(t);
            return RedirectToAction("Index");
        }
    }
}
