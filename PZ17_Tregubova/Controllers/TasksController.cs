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
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;

        public TasksController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskDto>>> GetAll()
        {
            var tasks = await _service.GetAllAsync();

            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetById(int id)
        {
            var task = await _service.GetByIdAsync(id);

            if (task == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = $"Задача с ID {id} не найдена.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> Create(
            CreateTaskDto dto)
        {
            var task = await _service.CreateAsync(dto);

            if (task == null)
                return BadRequest(new ProblemDetails
                {
                    Title = "Bad Request",
                    Status = 400,
                    Detail = $"Комната с ID {dto.RoomId} не найдена.",
                    Instance = HttpContext.Request.Path
                });

            return CreatedAtAction(
                nameof(GetById),
                new { id = task.Id },
                task);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDto>> Update(
            int id,
            UpdateTaskDto dto)
        {
            var task = await _service.UpdateAsync(id, dto);

            if (task == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = "Задача или указанная комната не найдены.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(task);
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
