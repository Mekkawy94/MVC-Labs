using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Context;
using WebApplication1.Filters;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    public class DeptController : Controller
    {
        MVCLabs_CenterContext db;
        public DeptController(MVCLabs_CenterContext _db)
        {
            db = _db;
        }
        public IActionResult getAll()
        {
            var result = db.Departments.ToList();
            return View("getAll", result);
        }

        public IActionResult Add()
        {
            return View();
        }

        public IActionResult AddNew(Department s)
        {
            if (s.Name != null)
            {
                db.Departments.Add(s);
                db.SaveChanges();

                return RedirectToAction(nameof(getAll));
            }
            return View("Add", s);
        }

        public IActionResult AddV2()
        {
            return View();
        }

        [HttpPost]
        [CheckLocationFilter]
        public IActionResult AddNewV2(Department department)
        {
            if (department.Name != null)
            {
                db.Departments.Add(department);
                db.SaveChanges();

                return RedirectToAction(nameof(getAll));
            }
            return View("Add", department);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = db.Departments.FirstOrDefault(s => s.Id == id);
            return View(result);
        }

        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (department.Name != "")
            {
                db.Departments.Update(department);
                db.SaveChanges();
                return RedirectToAction(nameof(getAll));
            }

            return View(department);
        }

        public IActionResult Delete(int id)
        {
            var student = db.Departments.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound();
            db.Departments.Remove(student);
            db.SaveChanges();
            return RedirectToAction(nameof(getAll));
        }
    }
}
