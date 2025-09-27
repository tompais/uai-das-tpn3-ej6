using UaiDasTpn3Ej6.Domain.Entities;

namespace UaiDasTpn3Ej6.Domain.Interfaces;

/// <summary>
/// Interfaz específica para el repositorio de Juego
/// </summary>
public interface IJuegoRepository : IRepository<Juego>
{
    /// <summary>
    /// Obtiene juegos creados por un jugador específico
    /// </summary>
    /// <param name="codJugador">Código del jugador creador</param>
    /// <returns>Lista de juegos creados por el jugador</returns>
    Task<IEnumerable<Juego>> GetByCreadoPorAsync(int codJugador);

    /// <summary>
    /// Busca juegos por nombre
    /// </summary>
    /// <param name="nombre">Nombre a buscar</param>
    /// <returns>Lista de juegos que coinciden</returns>
    Task<IEnumerable<Juego>> GetByNombreAsync(string nombre);

    /// <summary>
    /// Obtiene solo los juegos activos
    /// </summary>
    /// <returns>Lista de juegos activos</returns>
    Task<IEnumerable<Juego>> GetActivosAsync();
}
