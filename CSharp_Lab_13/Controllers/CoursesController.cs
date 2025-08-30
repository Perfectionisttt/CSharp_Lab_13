using CSharp_Lab_13.Data;
using CSharp_Lab_13.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace CSharp_Lab_13.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Courses
        public IActionResult Index()
        {
            var courses = _context.Courses.Include(c => c.Instructor).ToList();
            return View(courses);
        }

        // GET: /Courses/Details/5
        public IActionResult Details(int id)
        {
            var course = _context.Courses
                .Include(c => c.Instructor)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound();

            var vm = new CourseVM
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                Category = course.Category,
                StartDate = course.StartDate,
                EndDate = course.EndDate,
                InstructorId = course.InstructorId
            };

            return View(vm);
        }

        // GET: /Courses/Create
        [HttpGet]
        public IActionResult Create()
        {
            Course course = new Course();
            ViewBag.c = _context.Instructors.ToList();
                return View(course);
        }

        // POST: /Courses/Create
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Course courseResult)
        {
            if (!ModelState.IsValid)
            {
                 return View(courseResult);
            }
 

            _context.Courses.Add(courseResult);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Courses/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
                return NotFound();

            var vm = BuildCourseVM(new CourseVM
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                Category = course.Category,
                InstructorId = course.InstructorId,
                StartDate = course.StartDate,
                EndDate = course.EndDate
            });

            return View(vm);
        }

        // POST: /Courses/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(CourseVM model)
        {
            if (!ModelState.IsValid)
            {
                model = BuildCourseVM(model);
                return View(model);
            }

            var course = _context.Courses.Find(model.Id);
            if (course == null)
                return NotFound();

            course.Name = model.Name;
            course.Description = model.Description;
            course.Category = model.Category;
            course.InstructorId = model.InstructorId;
            course.StartDate = model.StartDate;
            course.EndDate = model.EndDate;

            _context.Courses.Update(course);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Courses/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var course = _context.Courses
                .Include(c => c.Instructor)
                .FirstOrDefault(c => c.Id == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: /Courses/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // Helper to build dropdowns
        private CourseVM BuildCourseVM(CourseVM vm = null)
        {
            vm ??= new CourseVM();

            vm.Instructors = _context.Instructors
                .Where(i => i.IsActive)
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = $"{i.FirstName} {i.LastName}",
                    Selected = vm.InstructorId == i.Id
                }).ToList();

            vm.Categories = Enum.GetValues(typeof(CourseCategory))
                .Cast<CourseCategory>()
                .Select(c => new SelectListItem
                {
                    Value = c.ToString(),
                    Text = c.ToString(),
                    Selected = vm.Category == c
                }).ToList();

            return vm;
        }
    }
}
