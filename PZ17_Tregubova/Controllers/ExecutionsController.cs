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
    public class ExecutionsController : ControllerBase
    {
        private readonly IExecutionService _service;

        public ExecutionsController(IExecutionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<ExecutionDto>>> GetAll()
        {
            var executions = await _service.GetAllAsync();

            return Ok(executions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExecutionDto>> GetById(int id)
        {
            var execution = await _service.GetByIdAsync(id);

            if (execution == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = $"Выполнение с ID {id} не найдено.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(execution);
        }

        [HttpPost]
        public async Task<ActionResult<ExecutionDto>> Create(
            CreateExecutionDto dto)
        {
            var execution = await _service.CreateAsync(dto);

            if (execution == null)
                return BadRequest(new ProblemDetails
                {
                    Title = "Bad Request",
                    Status = 400,
                    Detail = "Указанная задача или член семьи не найдены.",
                    Instance = HttpContext.Request.Path
                });

            return CreatedAtAction(
                nameof(GetById),
                new { id = execution.Id },
                execution);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ExecutionDto>> Update(
            int id,
            UpdateExecutionDto dto)
        {
            var execution = await _service.UpdateAsync(id, dto);

            if (execution == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = "Выполнение, задача или член семьи не найдены.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(execution);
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
