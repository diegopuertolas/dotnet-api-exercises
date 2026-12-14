using System.ComponentModel.DataAnnotations;

namespace RetoProductos.Dtos;

public class ProductoInDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = "";
    [Range(0.01, 100000)]
    public decimal Precio { get; set; }
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}
