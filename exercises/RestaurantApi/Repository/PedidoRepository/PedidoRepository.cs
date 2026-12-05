using Microsoft.Data.SqlClient;
using Models;

namespace RestauranteAPI.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly string _connectionString;

        public PedidoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Pedido>> GetAllAsync()
        {
            var pedidos = new List<Pedido>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, FechaPedido, Descuento, Impuesto, Total FROM Pedido";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var pedido = new Pedido
                            {
                                Id = reader.GetInt32(0),
                                FechaPedido = reader.GetDateTime(1),
                                Descuento = (double)reader.GetDecimal(2),
                                Impuesto = (double)reader.GetDecimal(3),
                                Total = (double)reader.GetDecimal(4)
                            };

                            pedidos.Add(pedido);
                        }
                    }
                }
            }
            return pedidos;
        }

        public async Task<Pedido?> GetByIdAsync(int id)
        {
            Pedido? pedido = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, FechaPedido, Descuento, Impuesto, Total FROM Pedido WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            pedido = new Pedido
                            {
                                Id = reader.GetInt32(0),
                                FechaPedido = reader.GetDateTime(1),
                                Descuento = (double)reader.GetDecimal(2),
                                Impuesto = (double)reader.GetDecimal(3),
                                Total = (double)reader.GetDecimal(4)
                            };
                        }
                    }
                }
            }
            return pedido;
        }

        public async Task AddAsync(Pedido pedido)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "INSERT INTO Pedido (FechaPedido, Descuento, Impuesto, Total) VALUES (@FechaPedido, @Descuento, @Impuesto, @Total)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FechaPedido", pedido.FechaPedido);
                    command.Parameters.AddWithValue("@Descuento", pedido.Descuento);
                    command.Parameters.AddWithValue("@Impuesto", pedido.Impuesto);
                    command.Parameters.AddWithValue("@Total", pedido.Total);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task UpdateAsync(Pedido pedido)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "UPDATE Pedido SET FechaPedido = @FechaPedido, Descuento = @Descuento, Impuesto = @Impuesto, Total = @Total WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", pedido.Id);
                    command.Parameters.AddWithValue("@FechaPedido", pedido.FechaPedido);
                    command.Parameters.AddWithValue("@Descuento", pedido.Descuento);
                    command.Parameters.AddWithValue("@Impuesto", pedido.Impuesto);
                    command.Parameters.AddWithValue("@Total", pedido.Total);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM Pedido WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task InicializarDatosAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var query = @"
                    INSERT INTO Pedido (FechaPedido, Descuento, Impuesto, Total)
                    VALUES 
                    (@FechaPedido1, @Descuento1, @Impuesto1, @Total1),
                    (@FechaPedido2, @Descuento2, @Impuesto2, @Total2)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FechaPedido1", DateTime.Now);
                    command.Parameters.AddWithValue("@Descuento1", 0.00);
                    command.Parameters.AddWithValue("@Impuesto1", 0.21);
                    command.Parameters.AddWithValue("@Total1", 22.99);

                    command.Parameters.AddWithValue("@FechaPedido2", DateTime.Now);
                    command.Parameters.AddWithValue("@Descuento2", 0.10);
                    command.Parameters.AddWithValue("@Impuesto2", 0.21);
                    command.Parameters.AddWithValue("@Total2", 16.34);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
