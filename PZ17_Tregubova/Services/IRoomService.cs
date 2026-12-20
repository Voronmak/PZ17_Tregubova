using PZ17_Tregubova.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Services
{
    public interface IRoomService
    {
        Task<List<RoomDto>> GetAllAsync();

        Task<RoomDto?> GetByIdAsync(int id);

        Task<RoomDto> CreateAsync(CreateRoomDto dto);

        Task<RoomDto?> UpdateAsync(int id, UpdateRoomDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
