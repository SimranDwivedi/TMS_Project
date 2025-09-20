using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TMS_Project.Data;
using TMS_Project.Models;

namespace TMS_Project.Controllers
{
    public class UserController : Controller
    {
        private readonly UserDAL userDAL;
        private readonly RoleDAL roleDAL;
        public UserController(IConfiguration config)
        {
            string connStr = config.GetConnectionString("constr");
            userDAL = new UserDAL(connStr);
            roleDAL = new RoleDAL(connStr);
        }
        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Roles = new SelectList(roleDAL.GetRoles(), "Id", "Name");
            return View(new User());
        }
        [HttpPost]
        public IActionResult Add(User user)
        {
            if (ModelState.IsValid)
            {
                userDAL.AddUser(user);
                return RedirectToAction("Index", "User");
            }
            var roles = roleDAL.GetRoles();
            ViewBag.Roles = new SelectList(roles ?? new List<Role>(), "Id", "Name");
            return View(User);
        }                                                 
        public IActionResult Index()
        {
            var users = userDAL.GetAllUsers();
            return View(users); 
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Email , string Passwords)
        {
            if (Email== null)
            {
                ViewBag.Emailerr = "Email is required";
            }
            var user = userDAL.Loginx(Email, Passwords);
            



            if (user!=null)
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetInt32("RoleId", user.RoleId);

            int? userId = HttpContext.Session.GetInt32("UserId");
            int? roleId = HttpContext.Session.GetInt32("RoleId");
                ViewBag.username = user.First_Name;
                TempData["check"] = user.First_Name;
                if (roleId == 99)
                {
                    return RedirectToAction("Member", "Home" ,new { id = userId});
                }
                return RedirectToAction("Dashboard", "Home"); 
            }
            else
            {
                ViewBag.Error = "Invalid Email or Password!";
                return View();
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            userDAL.DeleteUser(id);  
            return RedirectToAction("Index"); 
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = userDAL.GetById(id);
            var roles = roleDAL.GetRoles();
            ViewBag.Roles=new SelectList(roles,"Id", "Name",user.RoleId);
            if (user == null)
            {
                return NotFound();
            }
            return View("Add", user);
        }
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                userDAL.UpdateUser(user);
                return RedirectToAction("Index");
            }
            ViewBag.Roles = new SelectList(roleDAL.GetRoles(), "Id", "Name", user.RoleId);

            return View(user);
        }
    }
}
