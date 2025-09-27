using Microsoft.Data.SqlClient;
using System.Data;
using UaiDasTpn3Ej6.Domain.Entities;
using UaiDasTpn3Ej6.Domain.Interfaces;
using UaiDasTpn3Ej6.Infrastructure.Data;

namespace UaiDasTpn3Ej6.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio para la entidad Bando usando ADO.NET.
/// </summary>
public class BandoRepository : IBandoRepository
{
    private readonly DatabaseConnection _dbConnection;

    /// <summary>
    /// Initializes a new instance of the <see cref="BandoRepository"/> class.
    /// Constructor que recibe la conexión a la base de datos.
    /// </summary>
    /// <param name="dbConnection">Conexión a la base de datos.</param>
    public BandoRepository(DatabaseConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    /// <summary>
    /// Obtiene todos los bandos de la base de datos.
    /// </summary>
    public async Task<IEnumerable<Bando>> GetAllAsync()
    {
        var bandos = new List<Bando>();
        const string query = @"
            SELECT Cod_Bando, Nombre, FechaCreacion, Activo
            FROM Bando
            ORDER BY Nombre";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            bandos.Add(MapFromReader(reader));
        }

        return bandos;
    }

    /// <summary>
    /// Obtiene un bando por su ID.
    /// </summary>
    public async Task<Bando?> GetByIdAsync(int id)
    {
        const string query = @"
            SELECT Cod_Bando, Nombre, FechaCreacion, Activo
            FROM Bando
            WHERE Cod_Bando = @CodBando";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodBando", id);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapFromReader(reader) : null;
    }

    /// <summary>
    /// Crea un nuevo bando en la base de datos.
    /// </summary>
    public async Task<int> CreateAsync(Bando entity)
    {
        const string query = @"
            INSERT INTO Bando (Nombre, FechaCreacion, Activo)
            VALUES (@Nombre, @FechaCreacion, @Activo);
            SELECT SCOPE_IDENTITY();";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@FechaCreacion", entity.FechaCreacion == default ? DateTime.Now : entity.FechaCreacion);
        command.Parameters.AddWithValue("@Activo", entity.Activo);

        await connection.OpenAsync();
        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);
    }

    /// <summary>
    /// Actualiza un bando existente.
    /// </summary>
    public async Task<bool> UpdateAsync(Bando entity)
    {
        const string query = @"
            UPDATE Bando
            SET Nombre = @Nombre, Activo = @Activo
            WHERE Cod_Bando = @CodBando";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@CodBando", entity.CodBando);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Activo", entity.Activo);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    /// <summary>
    /// Elimina un bando (marcado lógico).
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        const string query = @"
            UPDATE Bando
            SET Activo = 0
            WHERE Cod_Bando = @CodBando";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@CodBando", id);

        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    /// <summary>
    /// Busca bandos por nombre.
    /// </summary>
    public async Task<IEnumerable<Bando>> GetByNombreAsync(string nombre)
    {
        var bandos = new List<Bando>();
        const string query = @"
            SELECT Cod_Bando, Nombre, FechaCreacion, Activo
            FROM Bando
            WHERE Nombre LIKE @Nombre
            ORDER BY Nombre";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Nombre", $"%{nombre}%");

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            bandos.Add(MapFromReader(reader));
        }

        return bandos;
    }

    /// <summary>
    /// Obtiene solo los bandos activos.
    /// </summary>
    public async Task<IEnumerable<Bando>> GetActivosAsync()
    {
        var bandos = new List<Bando>();
        const string query = @"
            SELECT Cod_Bando, Nombre, FechaCreacion, Activo
            FROM Bando
            WHERE Activo = 1
            ORDER BY Nombre";

        using var connection = _dbConnection.CreateConnection();
        using var command = new SqlCommand(query, connection);

        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            bandos.Add(MapFromReader(reader));
        }

        return bandos;
    }

    /// <summary>
    /// Mapea los datos del SqlDataReader a un objeto Bando.
    /// </summary>
    private static Bando MapFromReader(SqlDataReader reader)
    {
        return new Bando
        {
            CodBando = reader.GetInt32("Cod_Bando"),
            Nombre = reader.GetString("Nombre"),
            FechaCreacion = reader.GetDateTime("FechaCreacion"),
            Activo = reader.GetBoolean("Activo")
        };
    }
}
