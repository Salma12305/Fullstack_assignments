using assignment5.Models;
using assignment5.Repos;


namespace assignment5.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepo _taskRepo;

        public TaskService(ITaskRepo taskRepo)
        {
            _taskRepo = taskRepo;
        }

        public Tasks CreateTask(Tasks task)
        {
            return _taskRepo.CreateTask(task);
        }

        public PagedResult<Tasks> GetAll(TaskFilterParams param)
        {

            IEnumerable<Tasks> tasks = _taskRepo.GetAll();

            if (!string.IsNullOrEmpty(param.Search))
            {
                tasks = tasks.Where(t => t.Title.Contains(param.Search, StringComparison.OrdinalIgnoreCase));
            }

            if (param.IsCompleted.HasValue)
            {
                tasks = tasks.Where(t => t.IsCompleted == param.IsCompleted);
            }

            if (param.CreatedAfter.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt >= param.CreatedAfter);
            }

            if (param.CreatedBefore.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt <= param.CreatedBefore);
            }

            var allowedSort =
                new Dictionary<string, Func<Tasks, object>>
                {
                    ["title"] = t => t.Title,
                    ["createdAt"] = t => t.CreatedAt,
                    ["isCompleted"] = t => t.IsCompleted
                };

            if (allowedSort.TryGetValue(
                    (param.SortBy ?? "createdAt").ToLower(), out var keySelector))
            {
                tasks = param.Order == "desc"
                    ? tasks.OrderByDescending(keySelector)
                    : tasks.OrderBy(keySelector);
            }
            else
            {
                tasks = tasks.OrderBy(allowedSort["createdAt"]);
            }

            
            var totalCount = tasks.Count();

            tasks = tasks.Skip((param.Page - 1) * param.PageSize).Take(param.PageSize).ToList();

            return new PagedResult<Tasks>
            {
                Data = tasks,
                Page = param.Page,
                PageSize = param.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
