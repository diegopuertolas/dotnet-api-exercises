using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RetoProductos.Models;

namespace RetoProductos.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly string _connectionString;

    public ProductoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Producto>> GetAllAsync()
    {
        var products = new List<Producto>();

        using var connection = new SqlConnection(_connectionString);

        await connection.OpenAsync();

        string query = "SELECT Id, Nombre, Precio, Stock FROM Productos";

        using var command = new SqlCommand(query, connection);
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var product = new Producto
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Precio = reader.GetDecimal(2),
                Stock = reader.GetInt32(3)
            };

            products.Add(product);
        }

        return products;
    }

    public async Task<Producto?> GetByIdAsync(int id)
    {
        Producto? product = null;

        using var connection = new SqlConnection(_connectionString);

        await connection.OpenAsync();

        string query = "SELECT Id, Nombre, Precio, Stock FROM Productos WHERE Id = @Id";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            product = new Producto
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Precio = reader.GetDecimal(2),
                Stock = reader.GetInt32(3)
            };
        }

        return product;
    }

    public async Task<int> AddAsync(Producto producto)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string query = @"
            INSERT INTO 
                Productos (Nombre, Precio, Stock) 
            OUTPUT
                INSERTED.Id
            VALUES
                (@Nombre, @Precio, @Stock)";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Nombre", producto.Nombre);
        command.Parameters.AddWithValue("@Precio", producto.Precio);
        command.Parameters.AddWithValue("@Stock", producto.Stock);

        var result = await command.ExecuteScalarAsync();
        // Uso este método para devolver el número de la fila afectada, como es un POST, la fila devuelta será igual al Id del nuevo producto.

        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(Producto producto)
    {
        using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        string query = "UPDATE Productos SET Nombre = @Nombre, Precio = @Precio, Stock = @Stock WHERE Id = @Id";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", producto.Id);
        command.Parameters.AddWithValue("@Nombre", producto.Nombre);
        command.Parameters.AddWithValue("@Precio", producto.Precio);
        command.Parameters.AddWithValue("@Stock", producto.Stock);

        var result = await command.ExecuteNonQueryAsync();
        if (result == 1) return true;
        return false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqlConnection(_connectionString);

        await connection.OpenAsync();

        string query = "DELETE FROM Productos WHERE Id = @Id";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        var result = await command.ExecuteNonQueryAsync();
        if (result == 1) return true;
        else return false;
    }

    public async Task<List<Producto>> GetByNombreAsync(string nombre)
    {
        var products = new List<Producto>();

        using var connection = new SqlConnection(_connectionString);

        await connection.OpenAsync();

        string query = "SELECT Id, Nombre, Precio, Stock FROM Productos WHERE Nombre LIKE '%' + @Nombre";

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Nombre", nombre);

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var product = new Producto
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Precio = reader.GetDecimal(2),
                Stock = reader.GetInt32(3)
            };

            products.Add(product);
        }

        return products;
    }
}