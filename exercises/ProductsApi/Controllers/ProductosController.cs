using Microsoft.AspNetCore.Mvc;
using RetoProductos.Models;
using RetoProductos.Dtos;
using RetoProductos.Repositories;
namespace RetoProductos.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoRepository _repository;
    public ProductosController(IProductoRepository repository) { _repository = repository; }

    // GET /api/productos            -> todos
    // GET /api/productos?nombre=ra  -> filtrados por nombre
    [HttpGet]
    public async Task<ActionResult<List<Producto>>> GetAll([FromQuery] string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return Ok(await _repository.GetAllAsync());
        return Ok(await _repository.GetByNombreAsync(nombre));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Producto>> GetById(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Producto>> Create(ProductoInDto dto)
    {
        var item = new Producto { Nombre = dto.Nombre, Precio = dto.Precio, Stock = dto.Stock };
        item.Id = await _repository.AddAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductoInDto dto)
    {
        var item = new Producto { Id = id, Nombre = dto.Nombre, Precio = dto.Precio, Stock = dto.Stock };
        if (!await _repository.UpdateAsync(item)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _repository.DeleteAsync(id)) return NotFound();
        return NoContent();
    }
}
