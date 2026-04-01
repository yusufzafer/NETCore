using Microsoft.AspNetCore.Mvc;
using Basics.Models;
namespace Basics.Controllers
{
    public class EmployeeController : Controller
    {
        public IActionResult Index1()
        {
            string message=$"Hello World!{DateTime.Now.ToString()}";
            return View("Index1",message);
        }
        public ViewResult Index2()
        {
            var names = new String[]
            {
                "Ahmet",
                "Mehmet",
                "Can"     
            };

            return View(names);
        }
        public IActionResult Index3()
        {
            var list = new List<Employee>()
            {
                new Employee(){Id=1, FirstName="Ahmet", LastName="can", Age=24},
                new Employee(){Id=2, FirstName="Can", LastName="dağ", Age=24},
                new Employee(){Id=3, FirstName="Demir", LastName="güneş", Age=37}
            };
            return View("Index3", list);
        }
    }
    
}