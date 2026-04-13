using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.BackgroundWorkers
{
    public class ClearIntegrationInfoTask : IScheduledTask
    {
        private readonly IIntegrationInfoService _integrationInfoService;
        private readonly ITaskHistoryService _taskHistoryService;

        public ClearIntegrationInfoTask(IIntegrationInfoService integrationInfoService,
                                    ITaskHistoryService taskHistoryService)
        {
            _integrationInfoService = integrationInfoService;
            _taskHistoryService = taskHistoryService;
        }

        public Task Invoke()
        {
            var task = new TaskHistory();
            task.TaskType = Data.Constants.TaskType.CLEAR_INTEGRATION_INFO;
            try
            {
                var infos = _integrationInfoService.GetIntegrationInfos();

                infos = infos.Where(o => o.EndDate <= DateTime.Now.AddDays(-14));

                _integrationInfoService.Delete(infos);
            }
            catch(Exception ex)
            {
                task.ErrorMessage = ex.Message;
                task.ErrorStackTrace = ex.StackTrace;
                task.FinishedWithoutErrors = false;
            }


            task.FinishedWithoutErrors = string.IsNullOrEmpty(task.ErrorMessage);
            task.Date = DateTime.Now;

            _taskHistoryService.Insert(task);

            return Task.CompletedTask;
        }
    }
}
