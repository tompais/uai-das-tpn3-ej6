using UaiDasTpn3Ej6.Domain.Entities;

namespace UaiDasTpn3Ej6.Domain.Interfaces;

/// <summary>
/// Interfaz específica para el repositorio de Jugador
/// </summary>
public interface IJugadorRepository : IRepository<Jugador>
{
    /// <summary>
    /// Obtiene jugadores por bando
    /// </summary>
    /// <param name="codBando">Código del bando</param>
    /// <returns>Lista de jugadores del bando</returns>
    Task<IEnumerable<Jugador>> GetByBandoAsync(int codBando);

    /// <summary>
    /// Busca jugadores por nombre o apellido
    /// </summary>
    /// <param name="termino">Término de búsqueda</param>
    /// <returns>Lista de jugadores que coinciden</returns>
    Task<IEnumerable<Jugador>> BuscarAsync(string termino);

    /// <summary>
    /// Obtiene solo los jugadores activos
    /// </summary>
    /// <returns>Lista de jugadores activos</returns>
    Task<IEnumerable<Jugador>> GetActivosAsync();
}
