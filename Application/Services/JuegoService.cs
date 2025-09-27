using UaiDasTpn3Ej6.Application.DTOs;
using UaiDasTpn3Ej6.Domain.Entities;
using UaiDasTpn3Ej6.Domain.Interfaces;

namespace UaiDasTpn3Ej6.Application.Services;

/// <summary>
/// Servicio de aplicación para gestionar las operaciones de Juegos
/// </summary>
public class JuegoService
{
    private readonly IJuegoRepository _juegoRepository;
    private readonly IJugadorRepository _jugadorRepository;
    private readonly IJuegoJugadorRepository _juegoJugadorRepository;

    public JuegoService(IJuegoRepository juegoRepository, IJugadorRepository jugadorRepository, 
                       IJuegoJugadorRepository juegoJugadorRepository)
    {
        _juegoRepository = juegoRepository;
        _jugadorRepository = jugadorRepository;
        _juegoJugadorRepository = juegoJugadorRepository;
    }

    /// <summary>
    /// Obtiene todos los juegos con información adicional
    /// </summary>
    public async Task<IEnumerable<JuegoDto>> GetAllJuegosAsync()
    {
        var juegos = await _juegoRepository.GetAllAsync();
        var juegosDto = new List<JuegoDto>();

        foreach (var juego in juegos)
        {
            var jugadores = await _juegoJugadorRepository.GetJugadoresByJuegoAsync(juego.CodJuego);
            juegosDto.Add(new JuegoDto
            {
                CodJuego = juego.CodJuego,
                Nombre = juego.Nombre,
                Descripcion = juego.Descripcion,
                CodJugador = juego.CodJugador,
                NombreCreador = juego.Creador?.NombreCompleto,
                FechaCreacion = juego.FechaCreacion,
                Activo = juego.Activo,
                CantidadJugadores = jugadores.Count()
            });
        }

        return juegosDto;
    }

    /// <summary>
    /// Obtiene un juego por su ID
    /// </summary>
    public async Task<JuegoDto?> GetJuegoByIdAsync(int id)
    {
        var juego = await _juegoRepository.GetByIdAsync(id);
        if (juego == null) return null;

        var jugadores = await _juegoJugadorRepository.GetJugadoresByJuegoAsync(juego.CodJuego);
        
        return new JuegoDto
        {
            CodJuego = juego.CodJuego,
            Nombre = juego.Nombre,
            Descripcion = juego.Descripcion,
            CodJugador = juego.CodJugador,
            NombreCreador = juego.Creador?.NombreCompleto,
            FechaCreacion = juego.FechaCreacion,
            Activo = juego.Activo,
            CantidadJugadores = jugadores.Count()
        };
    }

    /// <summary>
    /// Crea un nuevo juego
    /// </summary>
    public async Task<int> CreateJuegoAsync(JuegoCreateUpdateDto juegoDto)
    {
        // Validaciones
        if (string.IsNullOrWhiteSpace(juegoDto.Nombre))
            throw new ArgumentException("El nombre del juego es requerido");

        // Verificar que el jugador creador existe si se especifica
        if (juegoDto.CodJugador.HasValue)
        {
            var jugador = await _jugadorRepository.GetByIdAsync(juegoDto.CodJugador.Value);
            if (jugador == null || !jugador.Activo)
                throw new ArgumentException("El jugador creador no existe o no está activo");
        }

        // Verificar que no exista un juego con el mismo nombre
        var juegosExistentes = await _juegoRepository.GetByNombreAsync(juegoDto.Nombre);
        if (juegosExistentes.Any(j => j.Nombre.Equals(juegoDto.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe un juego con ese nombre");

        var juego = new Juego
        {
            Nombre = juegoDto.Nombre.Trim(),
            Descripcion = juegoDto.Descripcion?.Trim(),
            CodJugador = juegoDto.CodJugador,
            FechaCreacion = DateTime.Now,
            Activo = juegoDto.Activo
        };

        return await _juegoRepository.CreateAsync(juego);
    }

    /// <summary>
    /// Actualiza un juego existente
    /// </summary>
    public async Task<bool> UpdateJuegoAsync(int id, JuegoCreateUpdateDto juegoDto)
    {
        var juegoExistente = await _juegoRepository.GetByIdAsync(id);
        if (juegoExistente == null)
            throw new ArgumentException("El juego no existe");

        if (string.IsNullOrWhiteSpace(juegoDto.Nombre))
            throw new ArgumentException("El nombre del juego es requerido");

        // Verificar que el jugador creador existe si se especifica
        if (juegoDto.CodJugador.HasValue)
        {
            var jugador = await _jugadorRepository.GetByIdAsync(juegoDto.CodJugador.Value);
            if (jugador == null || !jugador.Activo)
                throw new ArgumentException("El jugador creador no existe o no está activo");
        }

        // Verificar que no exista otro juego con el mismo nombre
        var juegosExistentes = await _juegoRepository.GetByNombreAsync(juegoDto.Nombre);
        if (juegosExistentes.Any(j => j.CodJuego != id && 
            j.Nombre.Equals(juegoDto.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe otro juego con ese nombre");

        juegoExistente.Nombre = juegoDto.Nombre.Trim();
        juegoExistente.Descripcion = juegoDto.Descripcion?.Trim();
        juegoExistente.CodJugador = juegoDto.CodJugador;
        juegoExistente.Activo = juegoDto.Activo;

        return await _juegoRepository.UpdateAsync(juegoExistente);
    }

    /// <summary>
    /// Elimina un juego (marcado lógico)
    /// </summary>
    public async Task<bool> DeleteJuegoAsync(int id)
    {
        var juego = await _juegoRepository.GetByIdAsync(id);
        if (juego == null)
            throw new ArgumentException("El juego no existe");

        return await _juegoRepository.DeleteAsync(id);
    }

    /// <summary>
    /// Obtiene juegos creados por un jugador específico
    /// </summary>
    public async Task<IEnumerable<JuegoDto>> GetJuegosByCreadoPorAsync(int codJugador)
    {
        var juegos = await _juegoRepository.GetByCreadoPorAsync(codJugador);
        
        return juegos.Select(j => new JuegoDto
        {
            CodJuego = j.CodJuego,
            Nombre = j.Nombre,
            Descripcion = j.Descripcion,
            CodJugador = j.CodJugador,
            NombreCreador = j.Creador?.NombreCompleto,
            FechaCreacion = j.FechaCreacion,
            Activo = j.Activo,
            CantidadJugadores = 0 // Se puede optimizar si es necesario
        });
    }

    /// <summary>
    /// Busca juegos por nombre
    /// </summary>
    public async Task<IEnumerable<JuegoDto>> BuscarJuegosAsync(string termino)
    {
        if (string.IsNullOrWhiteSpace(termino))
            return await GetAllJuegosAsync();

        var juegos = await _juegoRepository.GetByNombreAsync(termino);
        
        return juegos.Select(j => new JuegoDto
        {
            CodJuego = j.CodJuego,
            Nombre = j.Nombre,
            Descripcion = j.Descripcion,
            CodJugador = j.CodJugador,
            NombreCreador = j.Creador?.NombreCompleto,
            FechaCreacion = j.FechaCreacion,
            Activo = j.Activo,
            CantidadJugadores = 0 // Se puede optimizar si es necesario
        });
    }

    /// <summary>
    /// Obtiene solo los juegos activos
    /// </summary>
    public async Task<IEnumerable<JuegoDto>> GetJuegosActivosAsync()
    {
        var juegos = await _juegoRepository.GetActivosAsync();
        
        return juegos.Select(j => new JuegoDto
        {
            CodJuego = j.CodJuego,
            Nombre = j.Nombre,
            Descripcion = j.Descripcion,
            CodJugador = j.CodJugador,
            NombreCreador = j.Creador?.NombreCompleto,
            FechaCreacion = j.FechaCreacion,
            Activo = j.Activo,
            CantidadJugadores = 0 // Se puede optimizar si es necesario
        });
    }

    /// <summary>
    /// Asocia un jugador a un juego
    /// </summary>
    public async Task<bool> AsociarJugadorAsync(int codJuego, int codJugador)
    {
        // Validar que el juego existe y está activo
        var juego = await _juegoRepository.GetByIdAsync(codJuego);
        if (juego == null || !juego.Activo)
            throw new ArgumentException("El juego no existe o no está activo");

        // Validar que el jugador existe y está activo
        var jugador = await _jugadorRepository.GetByIdAsync(codJugador);
        if (jugador == null || !jugador.Activo)
            throw new ArgumentException("El jugador no existe o no está activo");

        // Verificar que no esté ya asociado
        if (await _juegoJugadorRepository.ExisteAsociacionAsync(codJuego, codJugador))
            throw new InvalidOperationException("El jugador ya está asociado al juego");

        return await _juegoJugadorRepository.AsociarJugadorAsync(codJuego, codJugador);
    }

    /// <summary>
    /// Desasocia un jugador de un juego
    /// </summary>
    public async Task<bool> DesasociarJugadorAsync(int codJuego, int codJugador)
    {
        return await _juegoJugadorRepository.DesasociarJugadorAsync(codJuego, codJugador);
    }

    /// <summary>
    /// Obtiene todos los jugadores asociados a un juego
    /// </summary>
    public async Task<IEnumerable<JuegoJugadorDto>> GetJugadoresByJuegoAsync(int codJuego)
    {
        var relaciones = await _juegoJugadorRepository.GetJugadoresByJuegoAsync(codJuego);
        
        return relaciones.Select(r => new JuegoJugadorDto
        {
            CodJuego = r.CodJuego,
            NombreJuego = r.Juego?.Nombre ?? "",
            DescripcionJuego = r.Juego?.Descripcion,
            CodJugador = r.CodJugador,
            NombreJugador = r.Jugador?.Nombre ?? "",
            ApellidoJugador = r.Jugador?.Apellido ?? "",
            NombreBando = r.Jugador?.Bando?.Nombre ?? "",
            FechaIngreso = r.FechaIngreso,
            Activo = r.Activo
        });
    }

    /// <summary>
    /// Obtiene todos los juegos de un jugador
    /// </summary>
    public async Task<IEnumerable<JuegoJugadorDto>> GetJuegosByJugadorAsync(int codJugador)
    {
        var relaciones = await _juegoJugadorRepository.GetJuegosByJugadorAsync(codJugador);
        
        return relaciones.Select(r => new JuegoJugadorDto
        {
            CodJuego = r.CodJuego,
            NombreJuego = r.Juego?.Nombre ?? "",
            DescripcionJuego = r.Juego?.Descripcion,
            CodJugador = r.CodJugador,
            NombreJugador = r.Jugador?.Nombre ?? "",
            ApellidoJugador = r.Jugador?.Apellido ?? "",
            NombreBando = r.Jugador?.Bando?.Nombre ?? "",
            FechaIngreso = r.FechaIngreso,
            Activo = r.Activo
        });
    }
}
