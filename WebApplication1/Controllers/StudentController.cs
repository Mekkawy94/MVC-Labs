using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {
        DBContext dB = new DBContext();
        public IActionResult GetAll()
        {
            return View("ViewAll", dB.Students.ToList());
        }


        public IActionResult GetOne(int id)
        {
            var student = dB.Students.Find(id);
            return View("ViewOne", student);
        }

        public IActionResult Add()
        {
            return View("AddForm");
        }
        public IActionResult AddNew(Student s)
        {
            if(s.Name != null && s.Address != null && s.Age > 16 )
            {
                try
                {
                    dB.Students.Add(s);
                    dB.SaveChanges();
                    return RedirectToAction(nameof(GetAll));
                }
                catch (Exception ex)
                {
                    return View("AddForm",s);
                }

            }
            return View("AddForm",s);
        }
    }
}
