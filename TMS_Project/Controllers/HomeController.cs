using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TMS_Project.Data;

namespace TMS_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly MemberDAL memberDAL;
        private readonly StatusDAL statusDAL;
        private readonly TaskDAL taskDAL;
        public HomeController(IConfiguration configuration)
        {
            string connStr = configuration.GetConnectionString("constr");

            memberDAL = new MemberDAL(connStr);
            statusDAL = new StatusDAL(connStr);
            taskDAL = new TaskDAL(connStr);
        }
        public IActionResult Dashboard()
        {
            ViewBag.UserName = TempData["UserName"];
            return View();
        }
        public IActionResult Member(int Id)
        {

            var users = memberDAL.GetAllMembers(Id);
            ViewBag.StatusList = new SelectList(statusDAL.GetRoles(), "Id", "Name");

            return View(users);
        }
        [HttpPost]
        public IActionResult UpdateStatus([FromBody] UpdateStatusRequest req)
        {
            bool result = taskDAL.UpdateStatus(req.TaskIds, req.Status);

            if (result)
                return Json(new { success = true, message = "Status updated" });
            else
                return Json(new { success = false, message = "Failed to update" });
        }
    }

    public class UpdateStatusRequest
    {
        public List<int> TaskIds { get; set; }
        public string Status { get; set; }
    }
}

