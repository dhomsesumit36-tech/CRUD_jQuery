using CRUD_MVC.Models;
using CRUD_MVC.Repository;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_MVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeRepository _employeeRepository;

        public EmployeeController(EmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

       
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> GetEmployees()
        {
            var data = await _employeeRepository.GetEmployees();
            return Json(data);
        }

        public async Task<IActionResult> DeleteEmployees(int id)
        {
            var data = await _employeeRepository.DeleteEmployees(id);
            return Ok(data);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(Employee emp)
        {
            var data = await _employeeRepository.CreateEmployee(emp);
            return Ok(emp);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _employeeRepository.GetById(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateEmployee(Employee emp)
        {
            var data = await _employeeRepository.UpdateEmployee(emp);
            return Ok(emp);
        }
    }
}
