using System.ComponentModel.DataAnnotations;

namespace UaiDasTpn3Ej6.Domain.Entities;

/// <summary>
/// Entidad que representa un bando en el sistema de juegos
/// </summary>
public class Bando
{
    /// <summary>
    /// Código único identificador del bando
    /// </summary>
    public int CodBando { get; set; }

    /// <summary>
    /// Nombre del bando
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de creación del bando
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Indica si el bando está activo en el sistema
    /// </summary>
    public bool Activo { get; set; } = true;

    /// <summary>
    /// Lista de jugadores que pertenecen a este bando
    /// </summary>
    public ICollection<Jugador> Jugadores { get; set; } = new List<Jugador>();
}
