using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    public class DepartmentController : Controller
    {
        DBContext dB = new DBContext();
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetAll()
        {
            List<DepartmentwithDetailsVM> Viewdeps = new List<DepartmentwithDetailsVM>();
            var deps = dB.Departments.Include(d => d.Students).Include(d=>d.Instructors).ToList();
            foreach(var dep in deps)
            {
                Viewdeps.Add(new DepartmentwithDetailsVM()
                {
                    Name = dep.Name,
                    Manager = dB.Instructors.FirstOrDefault( i => i.Id == dep.Mngr).Name,
                    InstructorsCount = dep.Instructors.Count(),
                    StudntCount = dep.Students.Count(),
                    StudentsNames = dep.Students.Select(s => s.Name).ToList(),
                    InstructorsNames = dep.Instructors.Select(s => s.Name).ToList(),
                    
                });
            }
            return View(Viewdeps);
        }

    }
}
