using Microsoft.AspNetCore.Mvc;
using Mottu.PatioAPI.Models;
using Mottu.PatioAPI.Interfaces;
using System.Threading.Tasks;

namespace Mottu.PatioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimentacaoController : ControllerBase
    {
        private readonly IMovimentacaoService _service;
        public MovimentacaoController(IMovimentacaoService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movimentacao>>> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Movimentacao>> GetById(int id)
        {
            var mov = await _service.GetByIdAsync(id);
            if (mov == null) return NotFound();
            return Ok(mov);
        }

        [HttpPost]
        public async Task<ActionResult<Movimentacao>> Create(Movimentacao mov)
        {
            await _service.CreateAsync(mov);
            return CreatedAtAction(nameof(GetById), new { id = mov.Id }, mov);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Movimentacao mov)
        {
            if (id != mov.Id) return BadRequest();
            await _service.UpdateAsync(mov);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
