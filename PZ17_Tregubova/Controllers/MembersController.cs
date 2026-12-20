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
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _service;

        public MembersController(IMemberService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<MemberDto>>> GetAll()
        {
            var members = await _service.GetAllAsync();

            return Ok(members);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemberDto>> GetById(int id)
        {
            var member = await _service.GetByIdAsync(id);

            if (member == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = $"Член семьи с ID {id} не найден.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(member);
        }

        [HttpPost]
        public async Task<ActionResult<MemberDto>> Create(
            CreateMemberDto dto)
        {
            var member = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = member.Id },
                member);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MemberDto>> Update(
            int id,
            UpdateMemberDto dto)
        {
            var member = await _service.UpdateAsync(id, dto);

            if (member == null)
                return NotFound(new ProblemDetails
                {
                    Title = "Not Found",
                    Status = 404,
                    Detail = $"Член семьи с ID {id} не найден.",
                    Instance = HttpContext.Request.Path
                });

            return Ok(member);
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
