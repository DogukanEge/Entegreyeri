using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using X.PagedList;

namespace PazaryeriEntegrasyon.WebApplication.Areas.Admin.Controllers
{
    public class TasksController : BaseController
    {
        private readonly ITaskHistoryService _taskHistoryService;

        public TasksController(ITaskHistoryService taskHistoryService)
        {
            _taskHistoryService = taskHistoryService;
        }


        public IActionResult Index()
        {
            var taskHistories = new List<TaskHistory>();
            taskHistories.Add(_taskHistoryService.GetLastTaskHistoryForType(Data.Constants.TaskType.CLEAR_INTEGRATION_INFO));
            taskHistories.Add(_taskHistoryService.GetLastTaskHistoryForType(Data.Constants.TaskType.CLEAR_MARKETPLACE_HISTORY));
            taskHistories.Add(_taskHistoryService.GetLastTaskHistoryForType(Data.Constants.TaskType.CLEAR_TASK_HISTORY));
            taskHistories.Add(_taskHistoryService.GetLastTaskHistoryForType(Data.Constants.TaskType.CLEAR_ERROR_LOGS));

            return View(taskHistories);
        }

        public IActionResult List(int pageSize = 25, int pageNumber = 1)
        {
            var data = _taskHistoryService.GetTaskHistories();
            return View(data.ToPagedList(pageNumber, pageSize));
        }
    }
}
