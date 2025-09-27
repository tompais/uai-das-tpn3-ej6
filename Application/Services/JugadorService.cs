using UaiDasTpn3Ej6.Application.DTOs;
using UaiDasTpn3Ej6.Domain.Entities;
using UaiDasTpn3Ej6.Domain.Interfaces;

namespace UaiDasTpn3Ej6.Application.Services;

/// <summary>
/// Servicio de aplicación para gestionar las operaciones de Jugadores
/// </summary>
public class JugadorService
{
    private readonly IJugadorRepository _jugadorRepository;
    private readonly IBandoRepository _bandoRepository;

    public JugadorService(IJugadorRepository jugadorRepository, IBandoRepository bandoRepository)
    {
        _jugadorRepository = jugadorRepository;
        _bandoRepository = bandoRepository;
    }

    /// <summary>
    /// Obtiene todos los jugadores
    /// </summary>
    public async Task<IEnumerable<JugadorDto>> GetAllJugadoresAsync()
    {
        var jugadores = await _jugadorRepository.GetAllAsync();
        
        return jugadores.Select(j => new JugadorDto
        {
            CodJugador = j.CodJugador,
            Nombre = j.Nombre,
            Apellido = j.Apellido,
            CodBando = j.CodBando,
            NombreBando = j.Bando?.Nombre ?? "Sin bando",
            FechaRegistro = j.FechaRegistro,
            Activo = j.Activo
        });
    }

    /// <summary>
    /// Obtiene un jugador por su ID
    /// </summary>
    public async Task<JugadorDto?> GetJugadorByIdAsync(int id)
    {
        var jugador = await _jugadorRepository.GetByIdAsync(id);
        if (jugador == null) return null;

        return new JugadorDto
        {
            CodJugador = jugador.CodJugador,
            Nombre = jugador.Nombre,
            Apellido = jugador.Apellido,
            CodBando = jugador.CodBando,
            NombreBando = jugador.Bando?.Nombre ?? "Sin bando",
            FechaRegistro = jugador.FechaRegistro,
            Activo = jugador.Activo
        };
    }

    /// <summary>
    /// Crea un nuevo jugador
    /// </summary>
    public async Task<int> CreateJugadorAsync(JugadorCreateUpdateDto jugadorDto)
    {
        // Validaciones
        if (string.IsNullOrWhiteSpace(jugadorDto.Nombre))
            throw new ArgumentException("El nombre del jugador es requerido");
        
        if (string.IsNullOrWhiteSpace(jugadorDto.Apellido))
            throw new ArgumentException("El apellido del jugador es requerido");

        // Verificar que el bando existe y está activo
        var bando = await _bandoRepository.GetByIdAsync(jugadorDto.CodBando);
        if (bando == null || !bando.Activo)
            throw new ArgumentException("El bando seleccionado no existe o no está activo");

        var jugador = new Jugador
        {
            Nombre = jugadorDto.Nombre.Trim(),
            Apellido = jugadorDto.Apellido.Trim(),
            CodBando = jugadorDto.CodBando,
            FechaRegistro = DateTime.Now,
            Activo = jugadorDto.Activo
        };

        return await _jugadorRepository.CreateAsync(jugador);
    }

    /// <summary>
    /// Actualiza un jugador existente
    /// </summary>
    public async Task<bool> UpdateJugadorAsync(int id, JugadorCreateUpdateDto jugadorDto)
    {
        var jugadorExistente = await _jugadorRepository.GetByIdAsync(id);
        if (jugadorExistente == null)
            throw new ArgumentException("El jugador no existe");

        if (string.IsNullOrWhiteSpace(jugadorDto.Nombre))
            throw new ArgumentException("El nombre del jugador es requerido");
        
        if (string.IsNullOrWhiteSpace(jugadorDto.Apellido))
            throw new ArgumentException("El apellido del jugador es requerido");

        // Verificar que el bando existe y está activo
        var bando = await _bandoRepository.GetByIdAsync(jugadorDto.CodBando);
        if (bando == null || !bando.Activo)
            throw new ArgumentException("El bando seleccionado no existe o no está activo");

        jugadorExistente.Nombre = jugadorDto.Nombre.Trim();
        jugadorExistente.Apellido = jugadorDto.Apellido.Trim();
        jugadorExistente.CodBando = jugadorDto.CodBando;
        jugadorExistente.Activo = jugadorDto.Activo;

        return await _jugadorRepository.UpdateAsync(jugadorExistente);
    }

    /// <summary>
    /// Elimina un jugador (marcado lógico)
    /// </summary>
    public async Task<bool> DeleteJugadorAsync(int id)
    {
        var jugador = await _jugadorRepository.GetByIdAsync(id);
        if (jugador == null)
            throw new ArgumentException("El jugador no existe");

        return await _jugadorRepository.DeleteAsync(id);
    }

    /// <summary>
    /// Obtiene jugadores por bando
    /// </summary>
    public async Task<IEnumerable<JugadorDto>> GetJugadoresByBandoAsync(int codBando)
    {
        var jugadores = await _jugadorRepository.GetByBandoAsync(codBando);
        
        return jugadores.Select(j => new JugadorDto
        {
            CodJugador = j.CodJugador,
            Nombre = j.Nombre,
            Apellido = j.Apellido,
            CodBando = j.CodBando,
            NombreBando = j.Bando?.Nombre ?? "Sin bando",
            FechaRegistro = j.FechaRegistro,
            Activo = j.Activo
        });
    }

    /// <summary>
    /// Busca jugadores por nombre o apellido
    /// </summary>
    public async Task<IEnumerable<JugadorDto>> BuscarJugadoresAsync(string termino)
    {
        if (string.IsNullOrWhiteSpace(termino))
            return await GetAllJugadoresAsync();

        var jugadores = await _jugadorRepository.BuscarAsync(termino);
        
        return jugadores.Select(j => new JugadorDto
        {
            CodJugador = j.CodJugador,
            Nombre = j.Nombre,
            Apellido = j.Apellido,
            CodBando = j.CodBando,
            NombreBando = j.Bando?.Nombre ?? "Sin bando",
            FechaRegistro = j.FechaRegistro,
            Activo = j.Activo
        });
    }

    /// <summary>
    /// Obtiene solo los jugadores activos
    /// </summary>
    public async Task<IEnumerable<JugadorDto>> GetJugadoresActivosAsync()
    {
        var jugadores = await _jugadorRepository.GetActivosAsync();
        
        return jugadores.Select(j => new JugadorDto
        {
            CodJugador = j.CodJugador,
            Nombre = j.Nombre,
            Apellido = j.Apellido,
            CodBando = j.CodBando,
            NombreBando = j.Bando?.Nombre ?? "Sin bando",
            FechaRegistro = j.FechaRegistro,
            Activo = j.Activo
        });
    }
}
