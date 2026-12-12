using cw10_models.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw10_models.Controllers
{
    public class HomeController : Controller
    {
        private StudentsRepo _repo;
        private DepsRepo _depRepo;
        public HomeController(IConfiguration configuration)
        {
            _repo = new StudentsRepo(configuration);
            _depRepo = new DepsRepo(configuration);
        }
        // GET: HomeController
        public ActionResult Index()
        {
            
            return View();
        }
        public ActionResult List()
        {
            var students = _repo.GetStudents();
            return View(students);
        }
        //pusty formularz do dodania studenta
        [HttpGet]
        public IActionResult AddStudent()
        {
            ViewBag.deps = _depRepo.GetDepartments();
            return View();
        }

        //submit po uzupełnieniu formularza
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            ViewBag.deps = _depRepo.GetDepartments();
            if (ModelState.IsValid)
            {
                _repo.InsertStudent(student);
                return RedirectToAction(nameof(List));
            }
            return View();
        }
        public IActionResult Delete(int id)
        {
            _repo.DeleteStudent(id);
            return RedirectToAction(nameof(List));
        }
    }
}
