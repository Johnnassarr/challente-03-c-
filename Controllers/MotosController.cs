using Microsoft.AspNetCore.Mvc;
using Mottu.PatioAPI.Interfaces;
using Mottu.PatioAPI.Models;

namespace Mottu.PatioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MotoController : ControllerBase
{
    private readonly IMotoService _motoService;

    public MotoController(IMotoService motoService)
    {
        _motoService = motoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Moto>>> GetAll()
    {
        var motos = await _motoService.GetAllAsync();
        return Ok(motos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Moto>> GetById(int id)
    {
        var moto = await _motoService.GetByIdAsync(id);
        if (moto == null) return NotFound();
        return Ok(moto);
    }

    [HttpPost]
    public async Task<ActionResult<Moto>> Create(Moto moto)
    {
        var created = await _motoService.CreateAsync(moto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Moto>> Update(int id, Moto moto)
    {
        if (id != moto.Id) return BadRequest();
        var updated = await _motoService.UpdateAsync(moto);
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _motoService.DeleteAsync(id);
        return NoContent();
    }
}