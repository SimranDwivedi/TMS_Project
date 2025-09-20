using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TMS_Project.Data;
using TMS_Project.Models;

namespace TMS_Project.Controllers
{
    public class RoleController : Controller
    {
       

        public RoleController( )
        {
               
        }

        public IActionResult Index()
        {
            return View();
        }

        
    }
}
