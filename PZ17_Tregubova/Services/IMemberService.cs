using PZ17_Tregubova.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Services
{
    public interface IMemberService
    {
        Task<List<MemberDto>> GetAllAsync();

        Task<MemberDto?> GetByIdAsync(int id);

        Task<MemberDto> CreateAsync(CreateMemberDto dto);

        Task<MemberDto?> UpdateAsync(int id, UpdateMemberDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
