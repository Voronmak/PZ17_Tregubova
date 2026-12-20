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
    public class RoomService : IRoomService
    {
        private readonly IRepository<Room> _repository;

        public RoomService(IRepository<Room> repository)
        {
            _repository = repository;
        }

        public async Task<List<RoomDto>> GetAllAsync()
        {
            var rooms = await _repository.GetAllAsync();

            return rooms.Select(r => r.ToDto()).ToList();
        }

        public async Task<RoomDto?> GetByIdAsync(int id)
        {
            var room = await _repository.GetByIdAsync(id);

            return room?.ToDto();
        }

        public async Task<RoomDto> CreateAsync(CreateRoomDto dto)
        {
            var room = dto.ToModel();

            await _repository.AddAsync(room);
            await _repository.SaveChangesAsync();

            return room.ToDto();
        }

        public async Task<RoomDto?> UpdateAsync(
            int id,
            UpdateRoomDto dto)
        {
            var room = await _repository.GetByIdAsync(id);

            if (room == null)
                return null;

            room.UpdateModel(dto);

            _repository.Update(room);
            await _repository.SaveChangesAsync();

            return room.ToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var room = await _repository.GetByIdAsync(id);

            if (room == null)
                return false;

            _repository.Delete(room);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}
