using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCday2trailer.Context;
using MVCday2trailer.Models;

namespace MVCday2trailer.Controllers
{
    public class StudentController : Controller
    {
        SchoolContext db = new SchoolContext();

        [HttpGet]
        public IActionResult Index()
        {
            var students = db.Students.Include(e => e.Department);
            return View(students);
        }

        public IActionResult Details(int id)
        {
            var student = db.Students.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (student == null)
            {
                return RedirectToAction("Index");
            }
            return View(student);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag._Depts = new SelectList(db.Departments, "DeptId", "DeptName");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            db.Students.Add(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = db.Students.Include(e => e.Department).FirstOrDefault(e => e.Id == id);
            if (student == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag._Depts = new SelectList(db.Departments, "DeptId", "DeptName");
            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            var oldStudent = db.Students.Find(student.Id);
            if (oldStudent == null)
            {
                return RedirectToAction("Index");
            }
            oldStudent.Name = student.Name;
            oldStudent.Age = student.Age;
            oldStudent.Address = student.Address;
            oldStudent.DeptId = student.DeptId;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var student = db.Students.Find(id);
            if (student == null)
            {
                return RedirectToAction("Index");
            }
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
