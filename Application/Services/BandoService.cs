using UaiDasTpn3Ej6.Application.DTOs;
using UaiDasTpn3Ej6.Domain.Entities;
using UaiDasTpn3Ej6.Domain.Interfaces;

namespace UaiDasTpn3Ej6.Application.Services;

/// <summary>
/// Servicio de aplicación para gestionar las operaciones de Bandos
/// </summary>
public class BandoService
{
    private readonly IBandoRepository _bandoRepository;
    private readonly IJugadorRepository _jugadorRepository;

    public BandoService(IBandoRepository bandoRepository, IJugadorRepository jugadorRepository)
    {
        _bandoRepository = bandoRepository;
        _jugadorRepository = jugadorRepository;
    }

    /// <summary>
    /// Obtiene todos los bandos con información adicional
    /// </summary>
    public async Task<IEnumerable<BandoDto>> GetAllBandosAsync()
    {
        var bandos = await _bandoRepository.GetAllAsync();
        var bandosDto = new List<BandoDto>();

        foreach (var bando in bandos)
        {
            var jugadores = await _jugadorRepository.GetByBandoAsync(bando.CodBando);
            bandosDto.Add(new BandoDto
            {
                CodBando = bando.CodBando,
                Nombre = bando.Nombre,
                FechaCreacion = bando.FechaCreacion,
                Activo = bando.Activo,
                CantidadJugadores = jugadores.Count()
            });
        }

        return bandosDto;
    }

    /// <summary>
    /// Obtiene un bando por su ID
    /// </summary>
    public async Task<BandoDto?> GetBandoByIdAsync(int id)
    {
        var bando = await _bandoRepository.GetByIdAsync(id);
        if (bando == null) return null;

        var jugadores = await _jugadorRepository.GetByBandoAsync(bando.CodBando);
        
        return new BandoDto
        {
            CodBando = bando.CodBando,
            Nombre = bando.Nombre,
            FechaCreacion = bando.FechaCreacion,
            Activo = bando.Activo,
            CantidadJugadores = jugadores.Count()
        };
    }

    /// <summary>
    /// Crea un nuevo bando
    /// </summary>
    public async Task<int> CreateBandoAsync(BandoCreateUpdateDto bandoDto)
    {
        // Validar que el nombre no esté vacío
        if (string.IsNullOrWhiteSpace(bandoDto.Nombre))
            throw new ArgumentException("El nombre del bando es requerido");

        // Verificar que no exista un bando con el mismo nombre
        var bandosExistentes = await _bandoRepository.GetByNombreAsync(bandoDto.Nombre);
        if (bandosExistentes.Any(b => b.Nombre.Equals(bandoDto.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe un bando con ese nombre");

        var bando = new Bando
        {
            Nombre = bandoDto.Nombre.Trim(),
            FechaCreacion = DateTime.Now,
            Activo = bandoDto.Activo
        };

        return await _bandoRepository.CreateAsync(bando);
    }

    /// <summary>
    /// Actualiza un bando existente
    /// </summary>
    public async Task<bool> UpdateBandoAsync(int id, BandoCreateUpdateDto bandoDto)
    {
        var bandoExistente = await _bandoRepository.GetByIdAsync(id);
        if (bandoExistente == null)
            throw new ArgumentException("El bando no existe");

        if (string.IsNullOrWhiteSpace(bandoDto.Nombre))
            throw new ArgumentException("El nombre del bando es requerido");

        // Verificar que no exista otro bando con el mismo nombre
        var bandosExistentes = await _bandoRepository.GetByNombreAsync(bandoDto.Nombre);
        if (bandosExistentes.Any(b => b.CodBando != id && 
            b.Nombre.Equals(bandoDto.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe otro bando con ese nombre");

        bandoExistente.Nombre = bandoDto.Nombre.Trim();
        bandoExistente.Activo = bandoDto.Activo;

        return await _bandoRepository.UpdateAsync(bandoExistente);
    }

    /// <summary>
    /// Elimina un bando (marcado lógico)
    /// </summary>
    public async Task<bool> DeleteBandoAsync(int id)
    {
        // Verificar que el bando existe
        var bando = await _bandoRepository.GetByIdAsync(id);
        if (bando == null)
            throw new ArgumentException("El bando no existe");

        // Verificar que no tenga jugadores activos
        var jugadores = await _jugadorRepository.GetByBandoAsync(id);
        if (jugadores.Any(j => j.Activo))
            throw new InvalidOperationException("No se puede eliminar un bando que tiene jugadores activos");

        return await _bandoRepository.DeleteAsync(id);
    }

    /// <summary>
    /// Obtiene solo los bandos activos
    /// </summary>
    public async Task<IEnumerable<BandoDto>> GetBandosActivosAsync()
    {
        var bandos = await _bandoRepository.GetActivosAsync();
        
        return bandos.Select(b => new BandoDto
        {
            CodBando = b.CodBando,
            Nombre = b.Nombre,
            FechaCreacion = b.FechaCreacion,
            Activo = b.Activo,
            CantidadJugadores = 0 // Se puede optimizar si es necesario
        });
    }

    /// <summary>
    /// Busca bandos por nombre
    /// </summary>
    public async Task<IEnumerable<BandoDto>> BuscarBandosAsync(string termino)
    {
        if (string.IsNullOrWhiteSpace(termino))
            return await GetAllBandosAsync();

        var bandos = await _bandoRepository.GetByNombreAsync(termino);
        
        return bandos.Select(b => new BandoDto
        {
            CodBando = b.CodBando,
            Nombre = b.Nombre,
            FechaCreacion = b.FechaCreacion,
            Activo = b.Activo,
            CantidadJugadores = 0 // Se puede optimizar si es necesario
        });
    }
}
