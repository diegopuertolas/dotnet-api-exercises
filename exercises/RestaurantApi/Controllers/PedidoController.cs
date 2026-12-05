using Microsoft.AspNetCore.Mvc;
using Models;
using RestauranteAPI.Repositories;

namespace RestauranteAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        private static List<Pedido> pedidos = new List<Pedido>();

        private readonly IPedidoRepository _repository;

        public PedidoController(IPedidoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<List<Pedido>>> GetPedidos()
        {
            var pedidos = await _repository.GetAllAsync();
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _repository.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }
            return Ok(pedido);
        }

        [HttpPost]
        public async Task<ActionResult<Pedido>> CreatePedido(Pedido pedido)
        {
            await _repository.AddAsync(pedido);
            return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedido);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePedido(int id, Pedido updatedPedido)
        {
            var existingPedido = await _repository.GetByIdAsync(id);
            if (existingPedido == null)
            {
                return NotFound();
            }

            existingPedido.FechaPedido = updatedPedido.FechaPedido;
            existingPedido.Descuento = updatedPedido.Descuento;
            existingPedido.Impuesto = updatedPedido.Impuesto;
            existingPedido.Total = updatedPedido.Total;

            await _repository.UpdateAsync(existingPedido);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePedido(int id)
        {
            var pedido = await _repository.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }
            await _repository.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("inicializar")]
        public async Task<IActionResult> InicializarDatos()
        {
            await _repository.InicializarDatosAsync();
            return Ok("Datos inicializados correctamente.");
        }
    }
}
