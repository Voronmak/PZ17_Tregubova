using Microsoft.AspNetCore.Mvc;
using PZ17_Tregubova.DTOs;
using PZ17_Tregubova.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _service;

        public RoomsController(IRoomService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<RoomDto>>> GetAll()
        {
            var rooms = await _service.GetAllAsync();

            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomDto>> GetById(int id)
        {
            var room = await _service.GetByIdAsync(id);

            if (room == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = $"Комната с ID {id} не найдена.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(room);
        }

        [HttpPost]
        public async Task<ActionResult<RoomDto>> Create(
            CreateRoomDto dto)
        {
            var room = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = room.Id },
                room);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RoomDto>> Update(
            int id,
            UpdateRoomDto dto)
        {
            var room = await _service.UpdateAsync(id, dto);

            if (room == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = $"Комната с ID {id} не найдена.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(room);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
