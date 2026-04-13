using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.BackgroundWorkers
{
    public class ClearTaskHistoryTask : IScheduledTask
    {
        private readonly ITaskHistoryService _taskHistoryService;


        public ClearTaskHistoryTask(ITaskHistoryService taskHistoryService)
        {
            _taskHistoryService = taskHistoryService;
        }


        public Task Invoke()
        {
            var task = new TaskHistory();
            task.TaskType = Data.Constants.TaskType.CLEAR_TASK_HISTORY;

            try
            {
                var taskHistories = _taskHistoryService.GetTaskHistories();

                taskHistories = taskHistories.Where(o => o.Date <= DateTime.Now.AddDays(-14));

                _taskHistoryService.Delete(taskHistories);
            }
            catch(Exception ex)
            {
                task.FinishedWithoutErrors = false;
                task.ErrorStackTrace = ex.StackTrace;
                task.ErrorMessage = ex.Message;
            }

            task.FinishedWithoutErrors = string.IsNullOrEmpty(task.ErrorMessage);
            task.Date = DateTime.Now;

            _taskHistoryService.Insert(task);

            return Task.CompletedTask;
        }
    }
}
