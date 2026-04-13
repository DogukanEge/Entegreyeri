using PazaryeriEntegrasyon.WebApplication.Data.Constants;
using PazaryeriEntegrasyon.WebApplication.Models;
using PazaryeriEntegrasyon.WebApplication.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PazaryeriEntegrasyon.WebApplication.Services
{
    public class TaskHistoryService : ITaskHistoryService
    {
        private readonly IRepository<TaskHistory> _taskHistoryRepository;

        public TaskHistoryService(IRepository<TaskHistory> taskHistoryRepository)
        {
            _taskHistoryRepository = taskHistoryRepository;
        }

        public void Delete(IQueryable<TaskHistory> taskHistories)
        {
            _taskHistoryRepository.Delete(taskHistories);
        }

        public IQueryable<TaskHistory> GetTaskHistories()
        {
            return _taskHistoryRepository.Table;
        }

        public TaskHistory GetLastTaskHistoryForType(TaskType taskType)
        {
            return _taskHistoryRepository.TableNoTracking.Where(o => o.TaskType == taskType).LastOrDefault();
        }

        public void Insert(TaskHistory taskHistory)
        {
            _taskHistoryRepository.Insert(taskHistory);
        }
    }
}
