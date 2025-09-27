using System.ComponentModel.DataAnnotations;

namespace UaiDasTpn3Ej6.Domain.Entities;

/// <summary>
/// Entidad que representa un jugador en el sistema
/// </summary>
public class Jugador
{
    /// <summary>
    /// Código único identificador del jugador
    /// </summary>
    public int CodJugador { get; set; }

    /// <summary>
    /// Nombre del jugador
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Apellido del jugador
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Apellido { get; set; } = string.Empty;

    /// <summary>
    /// Código del bando al que pertenece el jugador
    /// </summary>
    public int CodBando { get; set; }

    /// <summary>
    /// Fecha de registro del jugador en el sistema
    /// </summary>
    public DateTime FechaRegistro { get; set; }

    /// <summary>
    /// Indica si el jugador está activo en el sistema
    /// </summary>
    public bool Activo { get; set; } = true;

    /// <summary>
    /// Bando al que pertenece el jugador
    /// </summary>
    public Bando? Bando { get; set; }

    /// <summary>
    /// Lista de juegos creados por este jugador
    /// </summary>
    public ICollection<Juego> JuegosCreados { get; set; } = new List<Juego>();

    /// <summary>
    /// Lista de juegos en los que participa este jugador
    /// </summary>
    public ICollection<JuegoJugador> JuegoJugadores { get; set; } = new List<JuegoJugador>();

    /// <summary>
    /// Nombre completo del jugador
    /// </summary>
    public string NombreCompleto => $"{Nombre} {Apellido}";
}
