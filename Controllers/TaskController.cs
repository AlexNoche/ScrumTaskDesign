using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using STD.Areas.Identity.Data;
using STD.Domain.ViewModels;
using STD.Service.Interfaces;

namespace STD.Controllers
{
    public class TaskController : Controller
    {
        private readonly ITaskService _taskService;
        private UserManager<STDUser> _userManager;

        public TaskController(ITaskService taskService, UserManager<STDUser> userManager)
        {
            _taskService = taskService;
            _userManager = userManager;
        }

        IEnumerable<UserListViewModel> userList = new List<UserListViewModel>();

        //контроллер открытия формы создания задачи
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager}")]
        public async Task<IActionResult> CreateTask()
        {
            var users = await _userManager.GetUsersInRoleAsync("Designer");
            var userList = new List<UserListViewModel>();
            foreach (var user in users)
            {
                userList.Add(new UserListViewModel() { Id = user.Id, UserName = user.FirstName + " " + user.LastName});
            }
            ViewBag.UsersList = new MultiSelectList(userList, "Id", "UserName");

            return View();
        }

        //контроллер создания задачи на основе полученных данных
        [HttpPost]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager}")]
        public async Task<IActionResult> CreateTask(CreateTaskViewModel model)
        {
            var response = await _taskService.Create(model);
            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return Ok(new { description = response.Description });
            }
            return BadRequest(new { description = response.Description });
        }

        //контроллер получения списка задач для таблицы
        [HttpGet]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> GetTasks()
        {
            var response = await _taskService.GetTasks();
            if(response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return View(response.Data.ToList());
            }
            return RedirectToAction("Error");
        }

        //контроллер получения задач для архива
        [HttpGet]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> Library()
        {
            var response = await _taskService.GetTasks();
            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return View(response.Data.ToList());
            }
            return RedirectToAction("Error");
        }

        //контроллер получения информации о задаче для архива
        [HttpGet]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> GetLibraryTask(int id)
        {
            var response = await _taskService.GetTask(id);
            var creator = await _userManager.FindByIdAsync(response.Data.CreatorId);
            ViewBag.Creator = creator.FirstName + " " + creator.LastName;

            if (response.Data.AssignedTo != null)
            {
                var assignedTo = await _userManager.FindByIdAsync(response.Data.AssignedTo);
                ViewBag.AssignedTo = assignedTo.FirstName + " " + assignedTo.LastName;
            }
            else { ViewBag.AssignedTo = response.Data.AssignedTo; }

            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return View(response.Data);
            }
            return RedirectToAction("Error");
        }

        //контроллер получения информации о задаче
        [HttpGet]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var response = await _taskService.GetTask(id);
            var creator = await _userManager.FindByIdAsync(response.Data.CreatorId);
            ViewBag.Creator = creator.FirstName + " " + creator.LastName;

            if (response.Data.AssignedTo != null)
            {
                var assignedTo = await _userManager.FindByIdAsync(response.Data.AssignedTo);
                ViewBag.AssignedTo = assignedTo.FirstName + " " + assignedTo.LastName;
            }
            else { ViewBag.AssignedTo = response.Data.AssignedTo; }

            switch (response.Data.TaskStatus)
            {
                case "toDo":
                    ViewBag.TaskStatus = "To Do";
                    break;
                case "inProgress":
                    ViewBag.TaskStatus = "In Progress";
                    break;
                case "done":
                    ViewBag.TaskStatus = "Done";
                    break;
            }

            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return View(response.Data);
            }
            return RedirectToAction("Error");
        }

        //контроллер загрузки файла на сервер
        [HttpPost]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> UploadFile(int Id, IFormFile file)
        {
            var response = await _taskService.UploadFile(Id, file);
            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return Ok(new { description = response.Description });
            }
            return BadRequest(new { description = response.Description });
        }

        //контроллер получения списка файлов
        [HttpPost]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> FileHandler(int id)
        {
            var response = await _taskService.GetFiles(id);
            foreach(FileViewModel file in response.Data)
            {
                var uploader = await _userManager.FindByIdAsync(file.Uploader);
                string userName = uploader.FirstName + " " + uploader.LastName;
                file.Uploader = userName;
            }
            return Json(new { data = response.Data});
        }

        //контроллер удаления файла
        [HttpPost]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var response = await _taskService.DeleteFile(id);
            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return Ok(new { description = response.Description });
            }
            return BadRequest(new { description = response.Description });
        }

        //контроллер получения файла для всплывающего окна
        [HttpPost]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> GetFile(int id)
        {
            var response = await _taskService.GetFile(id);
            return Json( response.Data );
        }

        //контроллер выгрузки файла из сервера
        [HttpGet]
        [Route("/DownloadFile")]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var response = await _taskService.DownloadFile(id);
            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                var fs = new FileStream(response.Data.Path, FileMode.Open);
                return File(fs, "application/octet-stream", response.Data.Name);
            }
            return BadRequest(new { description = response.Description });
        }

        //контроллер удаления задачи
        [HttpPost]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var response = await _taskService.DeleteTask(id);
            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return Ok(new { description = response.Description });
            }
            return BadRequest(new { description = response.Description });
        }

        //контроллер изменения статуса задачи
        [HttpPost]
        [Authorize(Roles = $"{Core.Constants.Roles.Administrator},{Core.Constants.Roles.Manager},{Core.Constants.Roles.Designer}")]
        public async Task<IActionResult> ChangeTaskStatus(int id)
        {
            var response = await _taskService.ChangeTaskStatus(id);
            if (response.StatusCode == Domain.Enum.StatusCode.OK)
            {
                return Ok(new { description = response.Description });
            }
            return BadRequest(new { description = response.Description });
        }
    }
}
