using Microsoft.AspNetCore.Mvc;
using Mottu.PatioAPI.Interfaces;
using Mottu.PatioAPI.Models;
using System.Threading.Tasks;

namespace Mottu.PatioAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoaController : ControllerBase
    {
        private readonly IPessoaService _service;
        public PessoaController(IPessoaService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pessoa>>> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Pessoa>> GetById(int id)
        {
            var pessoa = await _service.GetByIdAsync(id);
            if (pessoa == null) return NotFound();
            return Ok(pessoa);
        }

        [HttpPost]
        public async Task<ActionResult<Pessoa>> Create(Pessoa pessoa)
        {
            await _service.CreateAsync(pessoa);
            return CreatedAtAction(nameof(GetById), new { id = pessoa.Id }, pessoa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Pessoa pessoa)
        {
            if (id != pessoa.Id) return BadRequest();
            await _service.UpdateAsync(pessoa);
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
