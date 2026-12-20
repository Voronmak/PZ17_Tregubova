using PZ17_Tregubova.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Services
{
    public interface IExecutionService
    {
        Task<List<ExecutionDto>> GetAllAsync();

        Task<ExecutionDto?> GetByIdAsync(int id);

        Task<ExecutionDto?> CreateAsync(CreateExecutionDto dto);

        Task<ExecutionDto?> UpdateAsync(int id, UpdateExecutionDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
