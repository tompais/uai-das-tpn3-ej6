namespace UaiDasTpn3Ej6.Application.DTOs;

/// <summary>
/// DTO para transferir datos de Jugador.
/// </summary>
public class JugadorDto
{
    public int CodJugador { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public int CodBando { get; set; }

    public string NombreBando { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; }

    public bool Activo { get; set; }

    public string NombreCompleto => $"{Nombre} {Apellido}";
}

/// <summary>
/// DTO para crear/actualizar Jugador.
/// </summary>
public class JugadorCreateUpdateDto
{
    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public int CodBando { get; set; }

    public bool Activo { get; set; } = true;
}
