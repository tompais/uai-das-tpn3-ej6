using UaiDasTpn3Ej6.Domain.Entities;

namespace UaiDasTpn3Ej6.Domain.Interfaces;

/// <summary>
/// Interfaz específica para el repositorio de Bando
/// </summary>
public interface IBandoRepository : IRepository<Bando>
{
    /// <summary>
    /// Busca bandos por nombre
    /// </summary>
    /// <param name="nombre">Nombre a buscar</param>
    /// <returns>Lista de bandos que coinciden</returns>
    Task<IEnumerable<Bando>> GetByNombreAsync(string nombre);

    /// <summary>
    /// Obtiene solo los bandos activos
    /// </summary>
    /// <returns>Lista de bandos activos</returns>
    Task<IEnumerable<Bando>> GetActivosAsync();
}
