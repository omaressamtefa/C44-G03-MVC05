using Demo.BusinessLogic.DataTransferObjects.Employees;
using Demo.BusinessLogic.Services.Classes;
using Demo.BusinessLogic.Services.Interfaces;
using Demo.DataAccess.Models.Employees;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly ILogger<EmployeesController> _logger;
        private readonly IWebHostEnvironment _env;

        public EmployeesController(IEmployeeService employeeService,ILogger<EmployeesController>logger,IWebHostEnvironment env )
        {
            _employeeService = employeeService;
            _logger = logger;
            _env = env;
        }
        public IActionResult Index()
        {
            var employees = _employeeService.GetAllEmployees();
            return View(employees);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(CreatedEmployeeDto employeeDto)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = _employeeService.CreateEmployee(employeeDto);
                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Can't Create Employee Right Now");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating employee: {Message}", ex.Message);
                    if (_env.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An error occurred.");
                    }
                }
            }
            
            return View(employeeDto);
        }
        public IActionResult Details(int? id)
        {
            if (id is null || id <= 0)
            {
                return BadRequest();//400
            }
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null)
            {
                return NotFound();//404
            }
            return View(employee);

        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id is null) return BadRequest(); // 400
            var employee = _employeeService.GetEmployeeById(id.Value);
            if (employee is null) return NotFound();

            return View(new UpdatedEmployeeDto
            {
                Id = id.Value,
                Name = employee.Name,
                Address = employee.Address,
                Age = employee.Age,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                HiringDate = DateTime.SpecifyKind(employee.HiringDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Unspecified),
                Gender = Enum.Parse<Gender>(employee.Gender),
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType)
            });
        }
      
        [HttpPost]  
        public IActionResult Edit([FromRoute] int? id, UpdatedEmployeeDto employeeDto)
        {
            if (id is null || id != employeeDto.Id)
            {
                _logger.LogWarning("Invalid ID or mismatch: Route ID={Id}, DTO ID={EmployeeDtoId}", id, employeeDto.Id);
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    var result = _employeeService.UpdateEmployee(employeeDto);
                    _logger.LogInformation("Update result for ID {Id}: {Result}", id, result);
                    if (result > 0)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Employee is not Updated");
                        _logger.LogWarning("Update failed for ID {Id}", id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating employee ID {Id}: {Message}", id, ex.Message);
                    if (_env.IsDevelopment())
                    {
                        ModelState.AddModelError(string.Empty, ex.Message);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An error occurred.");
                    }
                }
            }
            else
            {
                _logger.LogWarning("Model state invalid for ID {Id}", id);
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning("Validation error: {Error}", error.ErrorMessage);
                }
            }
            return View(employeeDto);
        }
        [HttpPost]
        public IActionResult Delete([FromRoute] int? id)
        {
            if (id is null) return BadRequest();

            try
            {
                var result = _employeeService.DeleteEmployee(id.Value);
                if (result)
                    return RedirectToAction(nameof(Index));
                else
                    _logger.LogError("Employee Can't be deleted");
            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, ex.Message);
                else
                    _logger.LogError(ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
