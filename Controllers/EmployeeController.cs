using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCcrudWithEntity.Models;

public class EmployeeController : Controller
{
    private IEmployeeService _employeeRepository;
    private readonly ILogger<EmployeeController> _logger;
    public EmployeeController(IEmployeeService employeeRepository,
    ILogger<EmployeeController> _logger)
    {
        _employeeRepository = employeeRepository;
        this._logger = _logger;
    }
    //DI in Method
    //you will get serialization error
    //add code in program.cs
    public  IActionResult Display([FromServices] IEmployeeService es)
    {
        var model = es.GetAllEmployee();
        return Json(model);
    }
//     //DI in View
    public ActionResult Dispview()
    { 
        return View();
    }
    // GET: EmployeeController
    public ActionResult Index()
    {
        _logger.LogInformation("Getting emp details");

        var model = _employeeRepository.GetAllEmployee();
        return View(model);
    }

//  // GET: EmployeeController/Details/5

    public ActionResult Details(int id)
    {
        var model = _employeeRepository.GetEmployee(id);
        if (model == null)
        {
            Response.StatusCode = 404;
            return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id 
                ?? HttpContext.TraceIdentifier 
            });
        }
        return View(model);
    }
    // GET: EmployeeController/Create
    public ActionResult Create()
    {
        IEnumerable<Department> DepartmentName= _employeeRepository.GetAllDepartment();           
        ViewData["DepartmentId"] = new SelectList(DepartmentName, "Id", "Name");
        return View();
    }
    
// POST: EmployeeController/Create
    [HttpPost]
    // [ValidateAntiForgeryToken]
    public ActionResult Create(Employee employee ) // IFormCollection col)
    {
        IEnumerable<Department> DepartmentName = _employeeRepository.GetAllDepartment();
       // try
         //{
            if (ModelState.IsValid)
            {
                var model = _employeeRepository.Add(employee);
                return RedirectToAction(nameof(Index));
            }
           ViewData["DepartmentId"] = new SelectList(DepartmentName, "Id", "Name", employee.DepartmentId);
            ViewData["xyz"] = new SelectList(DepartmentName, "Id", "Name");
           // return View(employee);  
            return View();             
        // }
        // catch
        // {
        //     return View(employee);
        // }
    } 
//     public ActionResult Edit(int id)
//     {
//         var model = _employeeRepository.GetEmployee(id);

//         if (model == null)
//             throw new Exception();

//         IEnumerable<Department> DepartmentName = _employeeRepository.GetAllDepartment();

//         ViewData["DepartmentId"] = new SelectList(DepartmentName, "Id", "Name", model.DepartmentId);

//         return View(model);

//     }

}