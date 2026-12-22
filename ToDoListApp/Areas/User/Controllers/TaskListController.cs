using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ToDoListApp.Data;
using ToDoListApp.Models;
namespace ToDoListApp.Areas.User.Controllers
{
    [Area("User")]
    public class TaskListController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

       
        public IActionResult Index()
        {
            // return Content("TaskList Controller Works!");
            var tasks = _context.TodoLists.AsQueryable();
            return View(tasks.AsEnumerable());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TaskViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var task = new TodoList
            {
                Title = model.Title,
                Description = model.Description,
                DeadLine = model.Deadline,
                Filename = "",
                FilePath = null,
                FileType = null
            };

            if (model.File != null && model.File.Length > 0)
            {
                var uploadFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads"
                );

                Directory.CreateDirectory(uploadFolder);

                var originalFileName = Path.GetFileName(model.File.FileName);
                var storedFileName = Guid.NewGuid().ToString()
                    + Path.GetExtension(originalFileName);

                var fullPath = Path.Combine(uploadFolder, storedFileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    model.File.CopyTo(stream);
                }

                task.Filename = originalFileName;
                task.FilePath = "/uploads/" + storedFileName;
                task.FileType = model.File.ContentType;
            }

            _context.TodoLists.Add(task);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }


       
        [HttpGet]
        public IActionResult Edite(int id)
        {
            var task = _context.TodoLists.FirstOrDefault(x => x.Id == id);

            if (task == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }

            return View(task);
        }


        [HttpPost]
        public IActionResult Edite(TodoList model, IFormFile? File)
        {

            var task = _context.TodoLists.Find(model.Id);

            if (task == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(task);

            task.Title = model.Title;
            task.Description = model.Description;
            task.DeadLine = model.DeadLine;

            if (File != null && File.Length > 0)
            {
                var folder = Path.Combine("wwwroot", "uploads");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + Path.GetExtension(File.FileName);
                var path = Path.Combine(folder, fileName);

                using var stream = new FileStream(path, FileMode.Create);
                File.CopyTo(stream);


                if (!string.IsNullOrEmpty(task.FilePath))
                {
                    var oldPath = Path.Combine("wwwroot", task.FilePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                task.Filename = Path.GetFileName(File.FileName);
                task.FilePath = "/uploads/" + fileName;
                task.FileType = File.ContentType;
            }

            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var task = _context.TodoLists.FirstOrDefault(x => x.Id == id);

            if (task == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }

            if (!string.IsNullOrEmpty(task.FilePath))
            {
                var uploadFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads"
                );

                var fileName = Path.GetFileName(task.FilePath);
                var fullPath = Path.Combine(uploadFolder, fileName);

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            _context.TodoLists.Remove(task);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
