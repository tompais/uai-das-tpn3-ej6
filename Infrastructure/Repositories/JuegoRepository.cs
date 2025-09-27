using Microsoft.Data.SqlClient;
using UaiDasTpn3Ej6.Domain.Entities;
using UaiDasTpn3Ej6.Domain.Interfaces;
using UaiDasTpn3Ej6.Infrastructure.Data;

namespace UaiDasTpn3Ej6.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para la entidad Juego usando ADO.NET
/// </summary>
public class JuegoRepository : IJuegoRepository
{
    private readonly DatabaseConnection _dbConnection;

    public JuegoRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    /// Obtiene todos los juegos con información del jugador creador
    /// </summary>
    public async Task<IEnumerable<Juego>> GetAllAsync()
    {
        var juegos = new List<Juego>();
        const string query = @"
            SELECT j.Cod_Juego, j.Nombre, j.Descripcion, j.Cod_Jugador,
                   j.FechaCreacion, j.Activo,
                   jug.Nombre as CreadorNombre, jug.Apellido as CreadorApellido
            FROM Juego j
            LEFT JOIN Jugador jug ON j.Cod_Jugador = jug.Cod_Jugador
            ORDER BY j.FechaCreacion DESC";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            juegos.Add(MapFromReader(reader));
        }

        return juegos;
    }

    /// <summary>
    /// Obtiene un juego por su ID
    /// </summary>
    public async Task<Juego?> GetByIdAsync(int id)
    {
        const string query = @"
            SELECT j.Cod_Juego, j.Nombre, j.Descripcion, j.Cod_Jugador,
                   j.FechaCreacion, j.Activo,
                   jug.Nombre as CreadorNombre, jug.Apellido as CreadorApellido
            FROM Juego j
            LEFT JOIN Jugador jug ON j.Cod_Jugador = jug.Cod_Jugador
            WHERE j.Cod_Juego = @CodJuego";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJuego", id);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    /// <summary>
    /// Crea un nuevo juego
    /// </summary>
    public async Task<int> CreateAsync(Juego entity)
    {
        const string query = """

                                         INSERT INTO Juego (Nombre, Descripcion, Cod_Jugador, FechaCreacion, Activo)
                                         VALUES (@Nombre, @Descripcion, @CodJugador, @FechaCreacion, @Activo);
                                         SELECT SCOPE_IDENTITY();
                             """;

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Descripcion", entity.Descripcion ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@CodJugador", entity.CodJugador ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@FechaCreacion", entity.FechaCreacion == default ? DateTime.Now : entity.FechaCreacion);
        command.Parameters.AddWithValue("@Activo", entity.Activo);

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    /// <summary>
    /// Actualiza un juego existente
    /// </summary>
    public async Task<bool> UpdateAsync(Juego entity)
    {
        const string query = """

                                         UPDATE Juego
                                         SET Nombre = @Nombre, Descripcion = @Descripcion,
                                             Cod_Jugador = @CodJugador, Activo = @Activo
                                         WHERE Cod_Juego = @CodJuego
                             """;

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@CodJuego", entity.CodJuego);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Descripcion", entity.Descripcion ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@CodJugador", entity.CodJugador ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@Activo", entity.Activo);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    /// <summary>
    /// Elimina un juego (marcado lógico)
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        const string query = @"
            UPDATE Juego
            SET Activo = 0
            WHERE Cod_Juego = @CodJuego";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJuego", id);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    /// <summary>
    /// Obtiene juegos creados por un jugador específico
    /// </summary>
    public async Task<IEnumerable<Juego>> GetByCreadoPorAsync(int codJugador)
    {
        var juegos = new List<Juego>();
        const string query = @"
            SELECT j.Cod_Juego, j.Nombre, j.Descripcion, j.Cod_Jugador,
                   j.FechaCreacion, j.Activo,
                   jug.Nombre as CreadorNombre, jug.Apellido as CreadorApellido
            FROM Juego j
            LEFT JOIN Jugador jug ON j.Cod_Jugador = jug.Cod_Jugador
            WHERE j.Cod_Jugador = @CodJugador
            ORDER BY j.FechaCreacion DESC";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJugador", codJugador);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            juegos.Add(MapFromReader(reader));
        }

        return juegos;
    }

    /// <summary>
    /// Busca juegos por nombre
    /// </summary>
    public async Task<IEnumerable<Juego>> GetByNombreAsync(string nombre)
    {
        var juegos = new List<Juego>();
        const string query = @"
            SELECT j.Cod_Juego, j.Nombre, j.Descripcion, j.Cod_Jugador,
                   j.FechaCreacion, j.Activo,
                   jug.Nombre as CreadorNombre, jug.Apellido as CreadorApellido
            FROM Juego j
            LEFT JOIN Jugador jug ON j.Cod_Jugador = jug.Cod_Jugador
            WHERE j.Nombre LIKE @Nombre
            ORDER BY j.Nombre";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Nombre", $"%{nombre}%");

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            juegos.Add(MapFromReader(reader));
        }

        return juegos;
    }

    /// <summary>
    /// Obtiene solo los juegos activos
    /// </summary>
    public async Task<IEnumerable<Juego>> GetActivosAsync()
    {
        var juegos = new List<Juego>();
        const string query = @"
            SELECT j.Cod_Juego, j.Nombre, j.Descripcion, j.Cod_Jugador,
                   j.FechaCreacion, j.Activo,
                   jug.Nombre as CreadorNombre, jug.Apellido as CreadorApellido
            FROM Juego j
            LEFT JOIN Jugador jug ON j.Cod_Jugador = jug.Cod_Jugador
            WHERE j.Activo = 1
            ORDER BY j.FechaCreacion DESC";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            juegos.Add(MapFromReader(reader));
        }

        return juegos;
    }

    /// <summary>
    /// Mapea los datos del SqlDataReader a un objeto Juego
    /// </summary>
    private static Juego MapFromReader(SqlDataReader reader)
    {
        return new Juego
        {
            CodJuego = reader.GetInt32("Cod_Juego"),
            Nombre = reader.GetString("Nombre"),
            Descripcion = reader.IsDBNull("Descripcion") ? null : reader.GetString("Descripcion"),
            CodJugador = reader.IsDBNull("Cod_Jugador") ? null : reader.GetInt32("Cod_Jugador"),
            FechaCreacion = reader.GetDateTime("FechaCreacion"),
            Activo = reader.GetBoolean("Activo"),
            Creador = reader.IsDBNull("CreadorNombre") ? null : new Jugador
            {
                CodJugador = reader.GetInt32("Cod_Jugador"),
                Nombre = reader.GetString("CreadorNombre"),
                Apellido = reader.GetString("CreadorApellido")
            }
        };
    }
}
