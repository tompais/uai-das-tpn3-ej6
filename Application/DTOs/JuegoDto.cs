namespace UaiDasTpn3Ej6.Application.DTOs;

/// <summary>
/// DTO para transferir datos de Juego.
/// </summary>
public class JuegoDto
{
    public int CodJuego { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public int? CodJugador { get; set; }

    public string? NombreCreador { get; set; }

    public DateTime FechaCreacion { get; set; }

    public bool Activo { get; set; }

    public int CantidadJugadores { get; set; }
}

/// <summary>
/// DTO para crear/actualizar Juego.
/// </summary>
public class JuegoCreateUpdateDto
{
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public int? CodJugador { get; set; }

    public bool Activo { get; set; } = true;
}

/// <summary>
/// DTO para asociaciones de Juego-Jugador.
/// </summary>
public class JuegoJugadorDto
{
    public int CodJuego { get; set; }

    public string NombreJuego { get; set; } = string.Empty;

    public string? DescripcionJuego { get; set; }

    public int CodJugador { get; set; }

    public string NombreJugador { get; set; } = string.Empty;

    public string ApellidoJugador { get; set; } = string.Empty;

    public string NombreBando { get; set; } = string.Empty;

    public DateTime FechaIngreso { get; set; }

    public bool Activo { get; set; }

    public string NombreCompletoJugador => $"{NombreJugador} {ApellidoJugador}";
}
