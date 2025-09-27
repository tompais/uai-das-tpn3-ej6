using Microsoft.Data.SqlClient;
using UaiDasTpn3Ej6.Domain.Entities;
using UaiDasTpn3Ej6.Domain.Interfaces;
using UaiDasTpn3Ej6.Infrastructure.Data;

namespace UaiDasTpn3Ej6.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para la entidad JuegoJugador usando ADO.NET.
/// </summary>
public class JuegoJugadorRepository : IJuegoJugadorRepository
{
    private readonly DatabaseConnection _dbConnection;

    public JuegoJugadorRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    /// Obtiene todos los jugadores de un juego específico.
    /// </summary>
    public async Task<IEnumerable<JuegoJugador>> GetJugadoresByJuegoAsync(int codJuego)
    {
        var relaciones = new List<JuegoJugador>();
        const string query = """

                                         SELECT jj.Cod_Juego, jj.Cod_Jugador, jj.FechaIngreso, jj.Activo,
                                                j.Nombre as JuegoNombre, j.Descripcion as JuegoDescripcion,
                                                jug.Nombre as JugadorNombre, jug.Apellido as JugadorApellido,
                                                b.Nombre as BandoNombre
                                         FROM Juego_Jugadores jj
                                         INNER JOIN Juego j ON jj.Cod_Juego = j.Cod_Juego
                                         INNER JOIN Jugador jug ON jj.Cod_Jugador = jug.Cod_Jugador
                                         INNER JOIN Bando b ON jug.Cod_Bando = b.Cod_Bando
                                         WHERE jj.Cod_Juego = @CodJuego AND jj.Activo = 1
                                         ORDER BY jug.Apellido, jug.Nombre
                             """;

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJuego", codJuego);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            relaciones.Add(MapFromReader(reader));
        }

        return relaciones;
    }

    /// <summary>
    /// Obtiene todos los juegos de un jugador específico
    /// </summary>
    public async Task<IEnumerable<JuegoJugador>> GetJuegosByJugadorAsync(int codJugador)
    {
        var relaciones = new List<JuegoJugador>();
        const string query = @"
            SELECT jj.Cod_Juego, jj.Cod_Jugador, jj.FechaIngreso, jj.Activo,
                   j.Nombre as JuegoNombre, j.Descripcion as JuegoDescripcion,
                   jug.Nombre as JugadorNombre, jug.Apellido as JugadorApellido,
                   b.Nombre as BandoNombre
            FROM Juego_Jugadores jj
            INNER JOIN Juego j ON jj.Cod_Juego = j.Cod_Juego
            INNER JOIN Jugador jug ON jj.Cod_Jugador = jug.Cod_Jugador
            INNER JOIN Bando b ON jug.Cod_Bando = b.Cod_Bando
            WHERE jj.Cod_Jugador = @CodJugador AND jj.Activo = 1
            ORDER BY j.Nombre";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJugador", codJugador);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            relaciones.Add(MapFromReader(reader));
        }

        return relaciones;
    }

    /// <summary>
    /// Asocia un jugador a un juego.
    /// </summary>
    public async Task<bool> AsociarJugadorAsync(int codJuego, int codJugador)
    {
        // Verificar si ya existe la asociación
        if (await ExisteAsociacionAsync(codJuego, codJugador))
        {
            // Si existe pero está inactiva, la reactivamos
            const string updateQuery = """

                                                       UPDATE Juego_Jugadores
                                                       SET Activo = 1, FechaIngreso = GETDATE()
                                                       WHERE Cod_Juego = @CodJuego AND Cod_Jugador = @CodJugador
                                       """;

            using var connection = _dbConnection.CreateConnection();
            using var command = new SqlCommand(updateQuery, connection);
            command.Parameters.AddWithValue("@CodJuego", codJuego);
            command.Parameters.AddWithValue("@CodJugador", codJugador);

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
        else
        {
            // Crear nueva asociación
            const string insertQuery = @"
                INSERT INTO Juego_Jugadores (Cod_Juego, Cod_Jugador, FechaIngreso, Activo)
                VALUES (@CodJuego, @CodJugador, GETDATE(), 1)";

            using var connection = _dbConnection.CreateConnection();
            using var command = new SqlCommand(insertQuery, connection);
            command.Parameters.AddWithValue("@CodJuego", codJuego);
            command.Parameters.AddWithValue("@CodJugador", codJugador);

            await connection.OpenAsync();
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
    }

    /// <summary>
    /// Desasocia un jugador de un juego (marcado lógico)
    /// </summary>
    public async Task<bool> DesasociarJugadorAsync(int codJuego, int codJugador)
    {
        const string query = @"
            UPDATE Juego_Jugadores
            SET Activo = 0
            WHERE Cod_Juego = @CodJuego AND Cod_Jugador = @CodJugador";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJuego", codJuego);
        command.Parameters.AddWithValue("@CodJugador", codJugador);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    /// <summary>
    /// Verifica si existe una asociación activa entre un jugador y un juego
    /// </summary>
    public async Task<bool> ExisteAsociacionAsync(int codJuego, int codJugador)
    {
        const string query = @"
            SELECT COUNT(*)
            FROM Juego_Jugadores
            WHERE Cod_Juego = @CodJuego AND Cod_Jugador = @CodJugador";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodJuego", codJuego);
        command.Parameters.AddWithValue("@CodJugador", codJugador);

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result) > 0;
    }

    /// <summary>
    /// Mapea los datos del SqlDataReader a un objeto JuegoJugador
    /// </summary>
    private static JuegoJugador MapFromReader(SqlDataReader reader)
    {
        return new JuegoJugador
        {
            CodJuego = reader.GetInt32("Cod_Juego"),
            CodJugador = reader.GetInt32("Cod_Jugador"),
            FechaIngreso = reader.GetDateTime("FechaIngreso"),
            Activo = reader.GetBoolean("Activo"),
            Juego = new Juego
            {
                CodJuego = reader.GetInt32("Cod_Juego"),
                Nombre = reader.GetString("JuegoNombre"),
                Descripcion = reader.IsDBNull("JuegoDescripcion") ? null : reader.GetString("JuegoDescripcion")
            },
            Jugador = new Jugador
            {
                CodJugador = reader.GetInt32("Cod_Jugador"),
                Nombre = reader.GetString("JugadorNombre"),
                Apellido = reader.GetString("JugadorApellido"),
                Bando = new Bando
                {
                    Nombre = reader.GetString("BandoNombre")
                }
            }
        };
    }
}
