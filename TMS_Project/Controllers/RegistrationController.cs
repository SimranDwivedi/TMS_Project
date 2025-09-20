using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TMS_Project.Data;
using TMS_Project.Models;


namespace TMS_Project.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly RegistrationDAL registrationDAL;
        private readonly RoleDAL roleDAL;

        public RegistrationController(IConfiguration configuration) 
        {
            string connStr = configuration.GetConnectionString("constr");

            registrationDAL = new RegistrationDAL(connStr);
            roleDAL = new RoleDAL(connStr);
        }
        public IActionResult Index()
        {
            
            return View();
        }
        [HttpGet]
        public IActionResult Register() 
        {
            ViewBag.Roles = new SelectList(roleDAL.GetAdminRoles(),"Id","Name");
            return View(new User());
        }
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                registrationDAL.RegisterUser(user);
                return RedirectToAction("Login", "User");
            }
            var roles = roleDAL.GetAdminRoles();
            ViewBag.Roles = new SelectList(roles ?? new List<Role>(),"Id","Name");
            return View(User);
        }
    }
}
