using Microsoft.Data.SqlClient;
using UaiDasTpn3Ej6.Domain.Entities;
using UaiDasTpn3Ej6.Domain.Interfaces;
using UaiDasTpn3Ej6.Infrastructure.Data;

namespace UaiDasTpn3Ej6.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para la entidad Jugador usando ADO.NET
/// </summary>
public class JugadorRepository(DatabaseConnection dbConnection) : IJugadorRepository
{
    /// <summary>
    /// Obtiene todos los jugadores con información del bando
    /// </summary>
    public async Task<IEnumerable<Jugador>> GetAllAsync()
    {
        var jugadores = new List<Jugador>();
        const string query = """

                                         SELECT j.Cod_Jugador, j.Nombre, j.Apellido, j.Cod_Bando,
                                                j.FechaRegistro, j.Activo, b.Nombre as BandoNombre
                                         FROM Jugador j
                                         INNER JOIN Bando b ON j.Cod_Bando = b.Cod_Bando
                                         ORDER BY j.Apellido, j.Nombre
                             """;

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            jugadores.Add(MapFromReader(reader));
        }

        return jugadores;
    }

    /// <summary>
    /// Obtiene un jugador por su ID con información del bando
    /// </summary>
    public async Task<Jugador?> GetByIdAsync(int id)
    {
        const string query = @"
            SELECT j.Cod_Jugador, j.Nombre, j.Apellido, j.Cod_Bando,
                   j.FechaRegistro, j.Activo, b.Nombre as BandoNombre
            FROM Jugador j
            INNER JOIN Bando b ON j.Cod_Bando = b.Cod_Bando
            WHERE j.Cod_Jugador = @CodJugador";

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJugador", id);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    /// <summary>
    /// Crea un nuevo jugador
    /// </summary>
    public async Task<int> CreateAsync(Jugador entity)
    {
        const string query = @"
            INSERT INTO Jugador (Nombre, Apellido, Cod_Bando, FechaRegistro, Activo)
            VALUES (@Nombre, @Apellido, @CodBando, @FechaRegistro, @Activo);
            SELECT SCOPE_IDENTITY();";

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Apellido", entity.Apellido);
        command.Parameters.AddWithValue("@CodBando", entity.CodBando);
        command.Parameters.AddWithValue("@FechaRegistro", entity.FechaRegistro == default ? DateTime.Now : entity.FechaRegistro);
        command.Parameters.AddWithValue("@Activo", entity.Activo);

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    /// <summary>
    /// Actualiza un jugador existente
    /// </summary>
    public async Task<bool> UpdateAsync(Jugador entity)
    {
        const string query = @"
            UPDATE Jugador
            SET Nombre = @Nombre, Apellido = @Apellido,
                Cod_Bando = @CodBando, Activo = @Activo
            WHERE Cod_Jugador = @CodJugador";

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@CodJugador", entity.CodJugador);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Apellido", entity.Apellido);
        command.Parameters.AddWithValue("@CodBando", entity.CodBando);
        command.Parameters.AddWithValue("@Activo", entity.Activo);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    /// <summary>
    /// Elimina un jugador (marcado lógico)
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        const string query = @"
            UPDATE Jugador
            SET Activo = 0
            WHERE Cod_Jugador = @CodJugador";

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJugador", id);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    /// <summary>
    /// Obtiene jugadores por bando
    /// </summary>
    public async Task<IEnumerable<Jugador>> GetByBandoAsync(int codBando)
    {
        var jugadores = new List<Jugador>();
        const string query = @"
            SELECT j.Cod_Jugador, j.Nombre, j.Apellido, j.Cod_Bando,
                   j.FechaRegistro, j.Activo, b.Nombre as BandoNombre
            FROM Jugador j
            INNER JOIN Bando b ON j.Cod_Bando = b.Cod_Bando
            WHERE j.Cod_Bando = @CodBando
            ORDER BY j.Apellido, j.Nombre";

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodBando", codBando);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            jugadores.Add(MapFromReader(reader));
        }

        return jugadores;
    }

    /// <summary>
    /// Busca jugadores por nombre o apellido
    /// </summary>
    public async Task<IEnumerable<Jugador>> BuscarAsync(string termino)
    {
        var jugadores = new List<Jugador>();
        const string query = @"
            SELECT j.Cod_Jugador, j.Nombre, j.Apellido, j.Cod_Bando,
                   j.FechaRegistro, j.Activo, b.Nombre as BandoNombre
            FROM Jugador j
            INNER JOIN Bando b ON j.Cod_Bando = b.Cod_Bando
            WHERE j.Nombre LIKE @Termino OR j.Apellido LIKE @Termino
            ORDER BY j.Apellido, j.Nombre";

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Termino", $"%{termino}%");

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            jugadores.Add(MapFromReader(reader));
        }

        return jugadores;
    }

    /// <summary>
    /// Obtiene solo los jugadores activos
    /// </summary>
    public async Task<IEnumerable<Jugador>> GetActivosAsync()
    {
        var jugadores = new List<Jugador>();
        const string query = @"
            SELECT j.Cod_Jugador, j.Nombre, j.Apellido, j.Cod_Bando,
                   j.FechaRegistro, j.Activo, b.Nombre as BandoNombre
            FROM Jugador j
            INNER JOIN Bando b ON j.Cod_Bando = b.Cod_Bando
            WHERE j.Activo = 1
            ORDER BY j.Apellido, j.Nombre";

        using var connection = dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            jugadores.Add(MapFromReader(reader));
        }

        return jugadores;
    }

    /// <summary>
    /// Mapea los datos del SqlDataReader a un objeto Jugador
    /// </summary>
    private static Jugador MapFromReader(SqlDataReader reader)
    {
        return new Jugador
        {
            CodJugador = reader.GetInt32("Cod_Jugador"),
            Nombre = reader.GetString("Nombre"),
            Apellido = reader.GetString("Apellido"),
            CodBando = reader.GetInt32("Cod_Bando"),
            FechaRegistro = reader.GetDateTime("FechaRegistro"),
            Activo = reader.GetBoolean("Activo"),
            Bando = new Bando
            {
                CodBando = reader.GetInt32("Cod_Bando"),
                Nombre = reader.GetString("BandoNombre")
            }
        };
    }
}
