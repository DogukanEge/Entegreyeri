using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public interface ITaskHistoryService
    {
        void Insert(TaskHistory taskHistory);

        TaskHistory GetLastTaskHistoryForType(TaskType taskType);

        void Delete(IQueryable<TaskHistory> taskHistories);

        IQueryable<TaskHistory> GetTaskHistories();
    }
}
