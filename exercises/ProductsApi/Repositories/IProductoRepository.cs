using RetoProductos.Models;

namespace RetoProductos.Repositories;
public interface IProductoRepository
{
    Task<List<Producto>> GetAllAsync();
    Task<Producto?> GetByIdAsync(int id);
    Task<int> AddAsync(Producto producto);
    Task<bool> UpdateAsync(Producto producto);
    Task<bool> DeleteAsync(int id);
    Task<List<Producto>> GetByNombreAsync(string nombre);
}
