using UaiDasTpn3Ej6.Domain.Entities;

namespace UaiDasTpn3Ej6.Domain.Interfaces;

/// <summary>
/// Interfaz genérica para operaciones CRUD básicas
/// </summary>
/// <typeparam name="T">Tipo de entidad</typeparam>
public interface IRepository<T>
    where T : class
{
    /// <summary>
    /// Obtiene todas las entidades
    /// </summary>
    /// <returns>Lista de entidades</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Obtiene una entidad por su ID
    /// </summary>
    /// <param name="id">ID de la entidad</param>
    /// <returns>Entidad encontrada o null</returns>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Crea una nueva entidad
    /// </summary>
    /// <param name="entity">Entidad a crear</param>
    /// <returns>ID de la entidad creada</returns>
    Task<int> CreateAsync(T entity);

    /// <summary>
    /// Actualiza una entidad existente
    /// </summary>
    /// <param name="entity">Entidad a actualizar</param>
    /// <returns>True si se actualizó correctamente</returns>
    Task<bool> UpdateAsync(T entity);

    /// <summary>
    /// Elimina una entidad por su ID
    /// </summary>
    /// <param name="id">ID de la entidad a eliminar</param>
    /// <returns>True si se eliminó correctamente</returns>
    Task<bool> DeleteAsync(int id);
}
