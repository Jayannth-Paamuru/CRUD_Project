using Crud_operations.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Crud_operations.Controllers
{
    public class CRUDController : Controller
    {

        CRUDContext _context = new CRUDContext();
        [HttpGet]
        public IActionResult Dashboard()
        {
            var recent5 = (from emp in _context.Employees
                           orderby emp.Dateofjoining descending
                           select emp)
                           .Include(e => e.Department)
                           .Include(e => e.Designation)
                           .Take(4).ToList();
            return View(recent5);
        }

        [HttpGet]
        public IActionResult AddUser()
        {
            ViewBag.StatusList = new SelectList(new[] { "Training", "Project", "Bench" });
            ViewBag.DeptList = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            ViewBag.DesgList = new SelectList(_context.Designations, "DesignationId", "DesignationName");

            return View();
        }

        [HttpPost]
        public IActionResult AddUser(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                
                    ViewBag.StatusList = new SelectList(new[] { "Training", "Project", "Bench" });
                    ViewBag.DeptList = new SelectList(_context.Departments.ToList(), "DepartmentId", "DepartmentName");
                    ViewBag.DesgList = new SelectList(_context.Designations.ToList(), "DesignationId", "DesignationName");
                    return View(emp); 
                
            }

            //var submittedDate = emp.Dateofjoining;
            //var today = DateTime.Today; 

            //if (submittedDate > today)
            //{
            //    ModelState.AddModelError("DateOfJoining", "Joining date cannot be set for tomorrow or any future date.");

                
                
            //        ViewBag.StatusList = new SelectList(new[] { "Training", "Project", "Bench" });
            //        ViewBag.DeptList = new SelectList(_context.Departments.ToList(), "DepartmentId", "DepartmentName");
            //        ViewBag.DesgList = new SelectList(_context.Designations.ToList(), "DesignationId", "DesignationName");

            //        return View(emp);
                
            //}


            //var exists = _context.Employees.Any(e => e.Email == emp.Email);

            //    if (exists)
            //    {
            //        ModelState.AddModelError("Email", "This email address is already registered.");
            //        ViewBag.StatusList = new SelectList(new[] { "Training", "Project", "Bench" });
            //        ViewBag.DeptList = new SelectList(_context.Departments.ToList(), "DepartmentId", "DepartmentName");
            //        ViewBag.DesgList = new SelectList(_context.Designations.ToList(), "DesignationId", "DesignationName");
            //        return View(emp);
            //    }

                _context.Employees.Add(emp);
                _context.SaveChanges();
                return RedirectToAction("ViewAll");
            
        }

        [HttpGet]
        public IActionResult ViewAll()
        {
            var allEmployees = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .ToList();
            return View(allEmployees);
        }

        
        [HttpGet]
        public IActionResult SeeMore(int id)
        {
            var emp = _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Designation)
                .FirstOrDefault(e => e.EmpId == id);

            return View(emp);
        }

      
        [HttpGet]
        public IActionResult Update(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp == null) return RedirectToAction("ViewAll");

            ViewBag.StatusList = new SelectList(new[] { "Training", "Project", "Bench" });
            ViewBag.DeptList = new SelectList(_context.Departments, "DepartmentId", "DepartmentName");
            ViewBag.DesgList = new SelectList(_context.Designations, "DesignationId", "DesignationName");

            return View(emp);
        }

        
        [HttpPost]
        public IActionResult Update(Employee emp)
        {
            _context.Employees.Update(emp);
            _context.SaveChanges();
            return RedirectToAction("ViewAll");
        }

        
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var emp = _context.Employees.Find(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                _context.SaveChanges();
            }
            return RedirectToAction("ViewAll");
        }
    }
}







        
