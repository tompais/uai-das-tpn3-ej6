using UaiDasTpn3Ej6.Domain.Entities;

namespace UaiDasTpn3Ej6.Domain.Interfaces;

/// <summary>
/// Interfaz específica para el repositorio de JuegoJugador
/// </summary>
public interface IJuegoJugadorRepository
{
    /// <summary>
    /// Obtiene todos los jugadores de un juego específico
    /// </summary>
    /// <param name="codJuego">Código del juego</param>
    /// <returns>Lista de relaciones juego-jugador</returns>
    Task<IEnumerable<JuegoJugador>> GetJugadoresByJuegoAsync(int codJuego);

    /// <summary>
    /// Obtiene todos los juegos de un jugador específico
    /// </summary>
    /// <param name="codJugador">Código del jugador</param>
    /// <returns>Lista de relaciones juego-jugador</returns>
    Task<IEnumerable<JuegoJugador>> GetJuegosByJugadorAsync(int codJugador);

    /// <summary>
    /// Asocia un jugador a un juego
    /// </summary>
    /// <param name="codJuego">Código del juego</param>
    /// <param name="codJugador">Código del jugador</param>
    /// <returns>True si se asoció correctamente</returns>
    Task<bool> AsociarJugadorAsync(int codJuego, int codJugador);

    /// <summary>
    /// Desasocia un jugador de un juego
    /// </summary>
    /// <param name="codJuego">Código del juego</param>
    /// <param name="codJugador">Código del jugador</param>
    /// <returns>True si se desasocio correctamente</returns>
    Task<bool> DesasociarJugadorAsync(int codJuego, int codJugador);

    /// <summary>
    /// Verifica si un jugador está asociado a un juego
    /// </summary>
    /// <param name="codJuego">Código del juego</param>
    /// <param name="codJugador">Código del jugador</param>
    /// <returns>True si está asociado</returns>
    Task<bool> ExisteAsociacionAsync(int codJuego, int codJugador);
}
