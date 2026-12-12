using cw10_models.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw10_models.Controllers
{
    public class DepsController : Controller
    {
        private DepsRepo _repo;
        public DepsController(IConfiguration configuration)
        {
            _repo = new DepsRepo(configuration);
        }
        // GET: DepsController
        public ActionResult List()
        {
            var deps = _repo.GetDepartments();
            return View(deps);
        }

        [HttpGet]
        public IActionResult AddDepartment()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddDepartment(Department department)
        {
            if (ModelState.IsValid)
            {
                _repo.InsertDepartment(department);
                return RedirectToAction(nameof(List));
            }

            return View(department);
        }
    }
}
