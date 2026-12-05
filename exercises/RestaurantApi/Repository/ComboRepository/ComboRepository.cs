using Microsoft.Data.SqlClient;

namespace RestauranteAPI.Repositories
{
    public class ComboRepository : IComboRepository
    {
        private readonly string _connectionString;

        public ComboRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Combo>> GetAllAsync()
        {
            var combos = new List<Combo>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, Nombre, Precio, PlatoPrincipalId, BebidaId, PostreId, Descuento FROM Combo";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var combo = new Combo
                            {
                                Id = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Precio = (double)reader.GetDecimal(2),
                                PlatoPrincipalId = reader.GetInt32(3),
                                BebidaId = reader.GetInt32(4),
                                PostreId = reader.GetInt32(5),
                                Descuento = (double)reader.GetDecimal(6)
                            };

                            combos.Add(combo);
                        }
                    }
                }
            }
            return combos;
        }

        public async Task<Combo?> GetByIdAsync(int id)
        {
            Combo? combo = null;

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "SELECT Id, Nombre, Precio, PlatoPrincipalId, BebidaId, PostreId, Descuento FROM Combo WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            combo = new Combo
                            {
                                Id = reader.GetInt32(0),
                                Nombre = reader.GetString(1),
                                Precio = (double)reader.GetDecimal(2),
                                PlatoPrincipalId = reader.GetInt32(3),
                                BebidaId = reader.GetInt32(4),
                                PostreId = reader.GetInt32(5),
                                Descuento = (double)reader.GetDecimal(6)
                            };
                        }
                    }
                }
            }
            return combo;
        }

        public async Task AddAsync(Combo combo)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "INSERT INTO Combo (Nombre, Precio, PlatoPrincipalId, BebidaId, PostreId, Descuento) VALUES (@Nombre, @Precio, @PlatoPrincipalId, @BebidaId, @PostreId, @Descuento)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nombre", combo.Nombre);
                    command.Parameters.AddWithValue("@Precio", combo.Precio);
                    command.Parameters.AddWithValue("@PlatoPrincipalId", combo.PlatoPrincipalId);
                    command.Parameters.AddWithValue("@BebidaId", combo.BebidaId);
                    command.Parameters.AddWithValue("@PostreId", combo.PostreId);
                    command.Parameters.AddWithValue("@Descuento", combo.Descuento);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task UpdateAsync(Combo combo)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "UPDATE Combo SET Nombre = @Nombre, Precio = @Precio, PlatoPrincipalId = @PlatoPrincipalId, BebidaId = @BebidaId, PostreId = @PostreId, Descuento = @Descuento WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", combo.Id);
                    command.Parameters.AddWithValue("@Nombre", combo.Nombre);
                    command.Parameters.AddWithValue("@Precio", combo.Precio);
                    command.Parameters.AddWithValue("@PlatoPrincipalId", combo.PlatoPrincipalId);
                    command.Parameters.AddWithValue("@BebidaId", combo.BebidaId);
                    command.Parameters.AddWithValue("@PostreId", combo.PostreId);
                    command.Parameters.AddWithValue("@Descuento", combo.Descuento);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM Combo WHERE Id = @Id";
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
                    INSERT INTO Combo (Nombre, Precio, PlatoPrincipalId, BebidaId, PostreId, Descuento)
                    VALUES 
                    (@Nombre1, @Precio1, @PlatoPrincipalId1, @BebidaId1, @PostreId1, @Descuento1),
                    (@Nombre2, @Precio2, @PlatoPrincipalId2, @BebidaId2, @PostreId2, @Descuento2)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nombre1", "Combo clásico");
                    command.Parameters.AddWithValue("@Precio1", 17.10);
                    command.Parameters.AddWithValue("@PlatoPrincipalId1", 1);
                    command.Parameters.AddWithValue("@BebidaId1", 1);
                    command.Parameters.AddWithValue("@PostreId1", 1);
                    command.Parameters.AddWithValue("@Descuento1", 0.10);

                    command.Parameters.AddWithValue("@Nombre2", "Combo vegetariano");
                    command.Parameters.AddWithValue("@Precio2", 12.60);
                    command.Parameters.AddWithValue("@PlatoPrincipalId2", 2);
                    command.Parameters.AddWithValue("@BebidaId2", 2);
                    command.Parameters.AddWithValue("@PostreId2", 2);
                    command.Parameters.AddWithValue("@Descuento2", 0.15);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}
