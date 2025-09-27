namespace UaiDasTpn3Ej6.Domain.Entities;

/// <summary>
/// Entidad intermedia que representa la relación muchos a muchos entre Juego y Jugador
/// </summary>
public class JuegoJugador
{
    /// <summary>
    /// Código del juego
    /// </summary>
    public int CodJuego { get; set; }

    /// <summary>
    /// Código del jugador
    /// </summary>
    public int CodJugador { get; set; }

    /// <summary>
    /// Fecha de ingreso del jugador al juego
    /// </summary>
    public DateTime FechaIngreso { get; set; }

    /// <summary>
    /// Indica si la relación está activa
    /// </summary>
    public bool Activo { get; set; } = true;

    /// <summary>
    /// Referencia al juego
    /// </summary>
    public Juego? Juego { get; set; }

    /// <summary>
    /// Referencia al jugador
    /// </summary>
    public Jugador? Jugador { get; set; }
}
