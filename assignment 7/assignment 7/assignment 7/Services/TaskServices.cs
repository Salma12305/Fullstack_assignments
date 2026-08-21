using AutoMapper;
using assignment_7.DTOs;
using assignment_7.Models;
using assignment_7.Repositories;

namespace assignment_7.Services
{
    public class TaskServices : ITaskServices
    {
        private readonly ITaskRepo _repo;
        private readonly IMapper _mapper;

        public TaskServices(ITaskRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<TaskItemDto> CreateTask(CreateTaskRequest request)
        {
            var entity = _mapper.Map<TaskItem>(request);
            var created = await _repo.CreateAsync(entity);
            return _mapper.Map<TaskItemDto>(created);
        }

        public async Task<TaskItemDto?> GetTaskById(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<TaskItemDto>(entity);
        }

        public async Task<PagedResult<TaskItemDto>> GetAll(TaskFilterParams filter)
        {
            var result = await _repo.GetAllAsync(filter);
            return _mapper.Map<PagedResult<TaskItemDto>>(result);
        }

        public async Task<TaskItemDto?> UpdateTask(int id, UpdateTaskRequest request)
        {
            var entity = _mapper.Map<TaskItem>(request);
            entity.Id = id;

            var updated = await _repo.UpdateAsync(entity);
            return updated == null ? null : _mapper.Map<TaskItemDto>(updated);
        }

        public async Task<bool> DeleteTask(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}