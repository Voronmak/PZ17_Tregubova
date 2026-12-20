using PZ17_Tregubova.DTOs;
using PZ17_Tregubova.Mappings;
using PZ17_Tregubova.Models;
using PZ17_Tregubova.Repositories;
using TaskEntity = PZ17_Tregubova.Models.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Services
{
    public class TaskService : ITaskService
    {
        private readonly IRepository<TaskEntity> _taskRepository;
        private readonly IRepository<Room> _roomRepository;

        public TaskService(
            IRepository<TaskEntity> taskRepository,
            IRepository<Room> roomRepository)
        {
            _taskRepository = taskRepository;
            _roomRepository = roomRepository;
        }

        public async Task<List<TaskDto>> GetAllAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();

            return tasks.Select(t => t.ToDto()).ToList();
        }

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            return task?.ToDto();
        }

        public async Task<TaskDto?> CreateAsync(CreateTaskDto dto)
        {
            var room = await _roomRepository.GetByIdAsync(dto.RoomId);

            if (room == null)
                return null;

            var task = dto.ToModel();

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();

            return task.ToDto();
        }

        public async Task<TaskDto?> UpdateAsync(
            int id,
            UpdateTaskDto dto)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                return null;

            var room = await _roomRepository.GetByIdAsync(dto.RoomId);

            if (room == null)
                return null;

            task.UpdateModel(dto);

            _taskRepository.Update(task);
            await _taskRepository.SaveChangesAsync();

            return task.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                return false;

            _taskRepository.Delete(task);
            await _taskRepository.SaveChangesAsync();

            return true;
        }
    }
}
