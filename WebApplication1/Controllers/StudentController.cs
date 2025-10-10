using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Context;
using WebApplication1.Filters;
using WebApplication1.Middlewares;
using WebApplication1.Models;
using WebApplication1.Repositry;
using WebApplication1.IRepo;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;
        private readonly GenericStudentRepo _studentRepo;
        private readonly GenericDepartment _deptRepo;
        public StudentController(GenericStudentRepo studentRepo, GenericDepartment deptRepo)
        {
            _studentRepo = studentRepo;
            _deptRepo = deptRepo;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _studentRepo.GetStudentAsync();
            return View("Index", result);
        }

        public async Task<IActionResult> getone(int ssn)
        {
            var result = await _studentRepo.GetByIdAsync(ssn);
            return View("getAll", result);
        }

        public async Task<IActionResult> getAll()
        {
            var result = await _studentRepo.GetStudentAsync();
            return View("getAll", result);
        }

        public async Task<IActionResult> Add()
        {
            ViewBag.dept = await _deptRepo.GetAllAsync();
            return View();
        }

        public async Task<IActionResult> AddNew(Student s)
        {
            if (s.Name != null)
            {
                await _studentRepo.AddAsync(s);
                HttpContext.Session.SetString("LastStudentName", s.Name);
                HttpContext.Session.SetInt32("StudentId", s.ID);
                CookieOptions op = new CookieOptions();
                op.Expires = DateTime.Now.AddDays(1);
                Response.Cookies.Append("LastDepartment", s.DeptId.ToString(), op);
                TempData["SuccessMessage"] = "Student added successfully!";
                return RedirectToAction(nameof(getAll));
            }
            ViewBag.dept = await _deptRepo.GetAllAsync();
            return View("Add", s);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var result = await _studentRepo.GetByIdAsync(id);
            ViewBag.dept = await _deptRepo.GetAllAsync();
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Student student)
        {
            if (!string.IsNullOrEmpty(student.Name))
            {
                await _studentRepo.UpdateAsync(student);
                return RedirectToAction(nameof(getAll));
            }
            ViewBag.dept = await _deptRepo.GetAllAsync();
            return View(student);
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _studentRepo.DeleteAsync(id);
            return RedirectToAction(nameof(getAll));
        }
    }
}
