using PZ17_Tregubova.DTOs;
using PZ17_Tregubova.Mappings;
using PZ17_Tregubova.Models;
using PZ17_Tregubova.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Services
{
    public class MemberService : IMemberService
    {
        private readonly IRepository<Member> _repository;

        public MemberService(IRepository<Member> repository)
        {
            _repository = repository;
        }

        public async Task<List<MemberDto>> GetAllAsync()
        {
            var members = await _repository.GetAllAsync();

            return members.Select(m => m.ToDto()).ToList();
        }

        public async Task<MemberDto?> GetByIdAsync(int id)
        {
            var member = await _repository.GetByIdAsync(id);

            return member?.ToDto();
        }

        public async Task<MemberDto> CreateAsync(CreateMemberDto dto)
        {
            var member = dto.ToModel();

            await _repository.AddAsync(member);
            await _repository.SaveChangesAsync();

            return member.ToDto();
        }

        public async Task<MemberDto?> UpdateAsync(
            int id,
            UpdateMemberDto dto)
        {
            var member = await _repository.GetByIdAsync(id);

            if (member == null)
                return null;

            member.UpdateModel(dto);

            _repository.Update(member);
            await _repository.SaveChangesAsync();

            return member.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _repository.GetByIdAsync(id);

            if (member == null)
                return false;

            _repository.Delete(member);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}
