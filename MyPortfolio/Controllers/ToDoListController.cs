using Microsoft.AspNetCore.Mvc;
using MyPortfolio.DataAccessLayer.Context;
using MyPortfolio.DataAccessLayer.Entities;

namespace MyPortfolio.Controllers
{
    public class ToDoListController : Controller
    {
        MyPortfolioContext context = new MyPortfolioContext();
        public IActionResult Index()
        {
            var values = context.ToDoLists.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult AddToDoList()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddToDoList(DataAccessLayer.Entities.ToDoList toDoList)
        {
            toDoList.Status = false;
            context.ToDoLists.Add(toDoList);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteToDoList(int id)
        {
            var values = context.ToDoLists.Find(id);
            if (values != null)
            {
                context.ToDoLists.Remove(values);
            }
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateToDoList(int id)
        {
            var values = context.ToDoLists.Find(id);
            return View(values);
        }

        [HttpPost]
        public IActionResult UpdateToDoList(ToDoList toDoList)
        {
            context.ToDoLists.Update(toDoList);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult ChangeStatusToTrue(int id)
        {
            var value = context.ToDoLists.Find(id);
            if (value != null)
            {
                value.Status = true;
                context.ToDoLists.Update(value);
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        public IActionResult ChangeStatusToFalse(int id)
        {
            var value = context.ToDoLists.Find(id);
            if (value != null)
            {
                value.Status = false;
                context.ToDoLists.Update(value);
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
