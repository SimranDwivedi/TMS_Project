using Microsoft.AspNetCore.Mvc;
using TMS_Project.Data;

namespace TMS_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly MemberDAL memberDAL;
        public HomeController(IConfiguration configuration)
        {
            string connStr = configuration.GetConnectionString("constr");
           
            memberDAL = new MemberDAL(connStr);
        }
        public IActionResult Dashboard()
        {
            ViewBag.UserName = TempData["UserName"];
            return View();
        }
        public IActionResult Member(int Id)
        {
            
            var users = memberDAL.GetAllMembers(Id);
            return View(users);
        }
    } 
}
