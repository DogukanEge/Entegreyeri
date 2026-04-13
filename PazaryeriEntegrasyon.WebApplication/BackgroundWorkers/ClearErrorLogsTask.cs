using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.BackgroundWorkers
{
    public class ClearErrorLogsTask : IScheduledTask
    {
        private readonly ISQLErorrLogging _sqlErrorLoggingService;
        private readonly ITaskHistoryService _taskHistoryService;

        public ClearErrorLogsTask(ISQLErorrLogging sqlErrorLoggingService,
            ITaskHistoryService taskHistoryService)
        {
            _sqlErrorLoggingService = sqlErrorLoggingService;
            _taskHistoryService = taskHistoryService;
        }

        public Task Invoke()
        {
            var task = new TaskHistory();
            task.TaskType = Data.Constants.TaskType.CLEAR_ERROR_LOGS;
            task.Date = DateTime.Now;


            try
            {
                var lastMonthsAPIErrors = _sqlErrorLoggingService.GetApiErrors()
                          .Where(O => O.Date <= DateTime.Now.AddDays(-30));

                var lastMonthsKorgunExceptions = _sqlErrorLoggingService.GetKorgunExceptions()
                                                .Where(o => o.Date <= DateTime.Now.AddDays(-30));

                _sqlErrorLoggingService.DeleteAPIErrors(lastMonthsAPIErrors);
                _sqlErrorLoggingService.DeleteKorgunExceptions(lastMonthsKorgunExceptions);
                task.FinishedWithoutErrors = true;
            }
            catch(Exception ex)
            {
                task.ErrorMessage = ex.Message;
                task.ErrorStackTrace = ex.StackTrace;
                task.FinishedWithoutErrors = false;
            }

            _taskHistoryService.Insert(task);

            return Task.CompletedTask;
        }
    }
}
