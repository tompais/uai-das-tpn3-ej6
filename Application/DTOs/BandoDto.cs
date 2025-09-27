namespace UaiDasTpn3Ej6.Application.DTOs;

/// <summary>
/// DTO para transferir datos de Bando.
/// </summary>
public class BandoDto
{
    public int CodBando { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaCreacion { get; set; }

    public bool Activo { get; set; }

    public int CantidadJugadores { get; set; }
}

/// <summary>
/// DTO para crear/actualizar Bando.
/// </summary>
public class BandoCreateUpdateDto
{
    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}
