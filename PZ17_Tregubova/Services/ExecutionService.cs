using PZ17_Tregubova.DTOs;
using PZ17_Tregubova.Models;
using PZ17_Tregubova.Repositories;
using TaskEntity = PZ17_Tregubova.Models.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PZ17_Tregubova.Mappings;

namespace PZ17_Tregubova.Services
{
    public class ExecutionService : IExecutionService
    {
        private readonly IRepository<Execution> _repository;
        private readonly IRepository<TaskEntity> _taskRepository;
        private readonly IRepository<Member> _memberRepository;

        public ExecutionService(
            IRepository<Execution> repository,
            IRepository<TaskEntity> taskRepository,
            IRepository<Member> memberRepository)
        {
            _repository = repository;
            _taskRepository = taskRepository;
            _memberRepository = memberRepository;
        }

        public async Task<List<ExecutionDto>> GetAllAsync()
        {
            var executions = await _repository.GetAllAsync();

            return executions.Select(e => e.ToDto()).ToList();
        }

        public async Task<ExecutionDto?> GetByIdAsync(int id)
        {
            var execution = await _repository.GetByIdAsync(id);

            return execution?.ToDto();
        }

        public async Task<ExecutionDto?> CreateAsync(
            CreateExecutionDto dto)
        {
            var task = await _taskRepository.GetByIdAsync(dto.TaskId);
            var member = await _memberRepository.GetByIdAsync(dto.MemberId);

            if (task == null || member == null)
                return null;

            var execution = dto.ToModel();

            await _repository.AddAsync(execution);
            await _repository.SaveChangesAsync();

            return execution.ToDto();
        }

        public async Task<ExecutionDto?> UpdateAsync(
            int id,
            UpdateExecutionDto dto)
        {
            var execution = await _repository.GetByIdAsync(id);

            if (execution == null)
                return null;

            var task = await _taskRepository.GetByIdAsync(dto.TaskId);
            var member = await _memberRepository.GetByIdAsync(dto.MemberId);

            if (task == null || member == null)
                return null;

            execution.UpdateModel(dto);

            _repository.Update(execution);
            await _repository.SaveChangesAsync();

            return execution.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var execution = await _repository.GetByIdAsync(id);

            if (execution == null)
                return false;

            _repository.Delete(execution);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}
