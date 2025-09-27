using System.ComponentModel.DataAnnotations;

namespace UaiDasTpn3Ej6.Domain.Entities;

/// <summary>
/// Entidad que representa un juego en el sistema
/// </summary>
public class Juego
{
    /// <summary>
    /// Código único identificador del juego
    /// </summary>
    public int CodJuego { get; set; }

    /// <summary>
    /// Nombre del juego
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción del juego
    /// </summary>
    [StringLength(500)]
    public string? Descripcion { get; set; }

    /// <summary>
    /// Código del jugador creador/administrador del juego
    /// </summary>
    public int? CodJugador { get; set; }

    /// <summary>
    /// Fecha de creación del juego
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Indica si el juego está activo en el sistema
    /// </summary>
    public bool Activo { get; set; } = true;

    /// <summary>
    /// Jugador creador/administrador del juego
    /// </summary>
    public Jugador? Creador { get; set; }

    /// <summary>
    /// Lista de jugadores que participan en este juego
    /// </summary>
    public ICollection<JuegoJugador> JuegoJugadores { get; set; } = new List<JuegoJugador>();
}
