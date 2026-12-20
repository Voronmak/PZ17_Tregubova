using PZ17_Tregubova.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Services
{
    public interface ITaskService
    {
        Task<List<TaskDto>> GetAllAsync();

        Task<TaskDto?> GetByIdAsync(int id);

        Task<TaskDto?> CreateAsync(CreateTaskDto dto);

        Task<TaskDto?> UpdateAsync(int id, UpdateTaskDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
