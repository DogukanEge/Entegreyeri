using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.BackgroundWorkers
{
    public class ClearMarketplaceHistoryTask : IScheduledTask
    {
        private readonly IMarketplaceRequestHistoryService _marketplaceRequestHistoryService;
        private readonly ITaskHistoryService _taskHistoryService;

        public ClearMarketplaceHistoryTask(IMarketplaceRequestHistoryService marketplaceRequestHistoryService,
                                           ITaskHistoryService taskHistoryService)
        {
            _marketplaceRequestHistoryService = marketplaceRequestHistoryService;
            _taskHistoryService = taskHistoryService;
        }


        public Task Invoke()
        {
            var taskHistory = new TaskHistory();

            try
            {
                var requests = _marketplaceRequestHistoryService.GetMarketplaceRequestResults();

                requests = requests.Where(o => o.Status != Data.Constants.RequestStatus.IN_PROGRESS)
                                   .Where(o => o.LatsCheckDate <= DateTime.Now.AddDays(-14));


                _marketplaceRequestHistoryService.RemoveRequests(requests);
            }
            catch(Exception ex)
            {
                taskHistory.FinishedWithoutErrors = false;
                taskHistory.ErrorMessage = ex.Message;
                taskHistory.ErrorStackTrace = ex.StackTrace;
            }

            taskHistory.FinishedWithoutErrors = string.IsNullOrEmpty(taskHistory.ErrorMessage);
            taskHistory.Date = DateTime.Now;
            taskHistory.TaskType = Data.Constants.TaskType.CLEAR_MARKETPLACE_HISTORY;

            _taskHistoryService.Insert(taskHistory);

            return Task.CompletedTask;
        }
    }
}
