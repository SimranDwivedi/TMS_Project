using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mysqlx.Crud;
using TMS_Project.Data;
using TMS_Project.Models;

namespace TMS_Project.Controllers
{
    public class ProjectController : Controller
    {
        private readonly ProjectDAL projectDAL;
        private readonly StatusDAL statusDAL;
        private readonly UserDAL userDAL;
        private readonly PriorityDAL priorityDAL;
        private readonly TaskDAL taskDAL;
        public ProjectController(IConfiguration configuration) 
        {
            string connStr = configuration.GetConnectionString("constr");
            projectDAL = new ProjectDAL(connStr);
            statusDAL = new StatusDAL(connStr);
            userDAL=new UserDAL(connStr);
            priorityDAL = new PriorityDAL(connStr);
            taskDAL = new TaskDAL(connStr);
        }
        
        public IActionResult Index()
        {
            var project = projectDAL.GetAllUsers();
            return View(project);
        }

        public IActionResult AddProject()
        {
            ViewBag.Status = new SelectList(statusDAL.GetRoles(), "Id", "Name");
            ViewBag.UserId = new SelectList(userDAL.GetUserId(), "Id", "First_Name");
            ViewBag.Priority = new SelectList(priorityDAL.GetPriority(), "Id", "Name");

            return View();
        }
        [HttpPost]
        public IActionResult AddProject(Project project)
        {
          
                projectDAL.AddProjects(project);
                return RedirectToAction("Index", "Project");
            
          
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            projectDAL.DeleteUser(id);
            return RedirectToAction("Index","Project");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var project = projectDAL.GetById(id);
            var status = statusDAL.GetRoles();
            var userid = userDAL.GetUserId();
            var priority = priorityDAL.GetPriority();
            ViewBag.Status = new SelectList(status, "Id", "Name", project.Status);
            ViewBag.UserId = new SelectList(userid, "Id", "First_Name", project.UserId);
            ViewBag.Priority = new SelectList(priority, "Id", "Name", project.Priority);

            if (project == null)
            {
                return NotFound();
            }
            
            return View("AddProject",project);
        }
        [HttpPost]
        public IActionResult Edit(Project project)
        {
            if (ModelState.IsValid)
            {
                projectDAL.UpdateProject(project);
                return RedirectToAction("Index","Project");
            }
            ViewBag.Status = new SelectList(statusDAL.GetRoles(), "Id", "Name",project.Status);
            ViewBag.UserId = new SelectList(userDAL.GetUserId(), "Id", "First_Name",project.UserId);
            ViewBag.Priority = new SelectList(priorityDAL.GetPriority(), "Id", "Name",project.Priority);
            return View("Index",project);
        }
        public IActionResult Display(int id)
        {
            Project project = projectDAL.GetDetails(id);
            
            ViewBag.StatusList = new SelectList(statusDAL.GetRoles(), "Id", "Name");
            ViewBag.UserList = new SelectList(userDAL.GetMemberId(), "Id", "First_Name");
            ViewBag.PriorityList = new SelectList(priorityDAL.GetPriority(), "Id", "Name");
            ViewBag.ProjectId = id;
            
            ViewBag.ProjectTasks = taskDAL.GetTasksByProjectId(id);
            return View("Display",project);
        }
      
        public IActionResult AddTask()
        {
            ViewBag.Status = new SelectList(statusDAL.GetRoles(), "Id", "Name");
            ViewBag.UserId = new SelectList(userDAL.GetMemberId(), "Id", "First_Name");
            ViewBag.Priority = new SelectList(priorityDAL.GetPriority(), "Id", "Name");
            
            return View();
        }
        [HttpPost]
        public IActionResult AddTask(Tasks task)
        {
            taskDAL.AddTask(task);
            return RedirectToAction("Display", "Project", new { id = task.ProjectId });
        }
        [HttpPost]
        public IActionResult DeleteTasK(int id)
        {
            var IFD = id;
            var projectID = taskDAL.GetTaskDetails(id);
            var projID = projectID.ProjectId;
            taskDAL.DeleteTasks(id);
          
            return RedirectToAction("Display", "Project", new { id = projID });
        }
        
        [HttpGet]
        public IActionResult GetTaskDetails(int id)
        {
            var task = taskDAL.GetTaskDetails(id);
            if (task == null)
            {
                return NotFound();
            }
            
            return Json(new {
                id = task.Id,
                title = task.Title,
                projectId = task.ProjectId,
                assignedId = task.AssignedId,
                status = task.Status,
                priority = task.Priority
            });
        }
        
        [HttpPost]
        public IActionResult EditTask(Tasks project)
        {
            if (ModelState.IsValid)
            {
                taskDAL.UpdateTask(project);
                return RedirectToAction("Display", "Project", new { id = project.ProjectId });
            }

            ViewBag.Status = new SelectList(statusDAL.GetRoles(), "Id", "Name", project.Status);
            ViewBag.UserId = new SelectList(userDAL.GetMemberId(), "Id", "First_Name", project.AssignedId);
            ViewBag.Priority = new SelectList(priorityDAL.GetPriority(), "Id", "Name", project.Priority);

            return RedirectToAction("Display", "Project", new { id = project.ProjectId });
        }

        

    }
}
