using Microsoft.Data.SqlClient;
using System.Data;

namespace UaiDasTpn3Ej6.Infrastructure.Data;

/// <summary>
/// Clase responsable de la conexión a la base de datos SQL Server
/// Implementa el patrón Singleton para gestionar la conexión de manera eficiente.
/// </summary>
public class DatabaseConnection
{
    private static readonly object _lock = new();
    private static DatabaseConnection? _instance;
    private readonly string _connectionString;

    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseConnection"/> class.
    /// Constructor privado para implementar Singleton.
    /// </summary>
    /// <param name="connectionString">Cadena de conexión a la base de datos.</param>
    private DatabaseConnection(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Obtiene la instancia única de DatabaseConnection.
    /// </summary>
    /// <returns>Instancia de DatabaseConnection.</returns>
    public static DatabaseConnection GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                _instance ??= new DatabaseConnection(BuildConnectionString());
            }
        }

        return _instance;
    }

    /// <summary>
    /// Crea una nueva conexión a la base de datos.
    /// </summary>
    /// <returns>Conexión SQL Server.</returns>
    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    /// <summary>
    /// Prueba la conectividad con la base de datos.
    /// </summary>
    /// <returns>True si la conexión es exitosa.</returns>
    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var connection = CreateConnection();
            await connection.OpenAsync();
            return connection.State == ConnectionState.Open;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Obtiene la cadena de conexión actual (sin credenciales sensibles).
    /// </summary>
    /// <returns>Información de conexión para logs.</returns>
    public string GetConnectionInfo()
    {
        var builder = new SqlConnectionStringBuilder(_connectionString);
        return $"Server: {builder.DataSource}, Database: {builder.InitialCatalog}, IntegratedSecurity: {builder.IntegratedSecurity}";
    }

    /// <summary>
    /// Construye la cadena de conexión utilizando variables de entorno o valores por defecto.
    /// </summary>
    /// <returns>Cadena de conexión a SQL Server.</returns>
    private static string BuildConnectionString()
    {
        var server = Environment.GetEnvironmentVariable("DB_SERVER") ?? "localhost,1433";
        var database = Environment.GetEnvironmentVariable("DB_DATABASE") ?? "GameManagementDB";
        var userId = Environment.GetEnvironmentVariable("DB_USER");
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD");

        var builder = new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            IntegratedSecurity = string.IsNullOrEmpty(userId),
            TrustServerCertificate = true,
            ConnectTimeout = 30,
            CommandTimeout = 30
        };

        // Si se proporcionan credenciales específicas, las usamos
        if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(password))
        {
            builder.UserID = userId;
            builder.Password = password;
            builder.IntegratedSecurity = false;
        }

        return builder.ConnectionString;
    }
}
