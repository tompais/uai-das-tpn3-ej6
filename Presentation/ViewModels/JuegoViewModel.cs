using System.Collections.ObjectModel;
using System.Windows.Input;
using UaiDasTpn3Ej6.Application.DTOs;
using UaiDasTpn3Ej6.Application.Services;

namespace UaiDasTpn3Ej6.Presentation.ViewModels;

/// <summary>
/// ViewModel para la gestión de Juegos (ABM)
/// </summary>
public class JuegoViewModel : BaseViewModel
{
    private readonly JuegoService _juegoService;
    private readonly JugadorService _jugadorService;
    private JuegoDto? _selectedJuego;
    private JugadorDto? _selectedCreador;
    private string _searchText = string.Empty;
    private string _nombre = string.Empty;
    private string _descripcion = string.Empty;
    private bool _activo = true;
    private bool _isEditing;
    private string _statusMessage = string.Empty;

    public JuegoViewModel(JuegoService juegoService, JugadorService jugadorService)
    {
        _juegoService = juegoService;
        _jugadorService = jugadorService;
        Juegos = new ObservableCollection<JuegoDto>();
        Jugadores = new ObservableCollection<JugadorDto>();
        
        // Inicializar comandos
        LoadJuegosCommand = new RelayCommand(async () => await LoadJuegosAsync());
        SearchCommand = new RelayCommand(async () => await SearchJuegosAsync());
        CreateCommand = new RelayCommand(async () => await CreateJuegoAsync(), () => !IsEditing);
        UpdateCommand = new RelayCommand(async () => await UpdateJuegoAsync(), () => IsEditing && SelectedJuego != null);
        DeleteCommand = new RelayCommand(async () => await DeleteJuegoAsync(), () => SelectedJuego != null);
        CancelCommand = new RelayCommand(CancelEdit);
        NewCommand = new RelayCommand(PrepareNew);
        
        // Cargar datos iniciales
        LoadInitialDataAsync();
    }

    // Propiedades observables
    public ObservableCollection<JuegoDto> Juegos { get; }
    public ObservableCollection<JugadorDto> Jugadores { get; }

    public JuegoDto? SelectedJuego
    {
        get => _selectedJuego;
        set
        {
            if (SetProperty(ref _selectedJuego, value))
            {
                LoadSelectedJuegoForEdit();
                UpdateCommandStates();
            }
        }
    }

    public JugadorDto? SelectedCreador
    {
        get => _selectedCreador;
        set => SetProperty(ref _selectedCreador, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    public string Descripcion
    {
        get => _descripcion;
        set => SetProperty(ref _descripcion, value);
    }

    public bool Activo
    {
        get => _activo;
        set => SetProperty(ref _activo, value);
    }

    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            if (SetProperty(ref _isEditing, value))
            {
                UpdateCommandStates();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string FormTitle => IsEditing ? "Editar Juego" : "Nuevo Juego";

    // Comandos
    public ICommand LoadJuegosCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand CreateCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand NewCommand { get; }

    /// <summary>
    /// Carga datos iniciales
    /// </summary>
    private async void LoadInitialDataAsync()
    {
        await LoadJugadoresAsync();
        await LoadJuegosAsync();
    }

    /// <summary>
    /// Carga todos los jugadores para el ComboBox de creador
    /// </summary>
    private async Task LoadJugadoresAsync()
    {
        try
        {
            var jugadores = await _jugadorService.GetJugadoresActivosAsync();
            Jugadores.Clear();
            // Agregar opción vacía para creador opcional
            Jugadores.Add(new JugadorDto { CodJugador = 0, Nombre = "-- Sin creador --", Apellido = "" });
            foreach (var jugador in jugadores)
            {
                Jugadores.Add(jugador);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar jugadores: {ex.Message}";
        }
    }

    /// <summary>
    /// Carga todos los juegos
    /// </summary>
    private async Task LoadJuegosAsync()
    {
        try
        {
            var juegos = await _juegoService.GetAllJuegosAsync();
            Juegos.Clear();
            foreach (var juego in juegos)
            {
                Juegos.Add(juego);
            }
            StatusMessage = $"Se cargaron {Juegos.Count} juegos";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar juegos: {ex.Message}";
        }
    }

    /// <summary>
    /// Busca juegos por nombre
    /// </summary>
    private async Task SearchJuegosAsync()
    {
        try
        {
            var juegos = string.IsNullOrWhiteSpace(SearchText) 
                ? await _juegoService.GetAllJuegosAsync()
                : await _juegoService.BuscarJuegosAsync(SearchText);
            
            Juegos.Clear();
            foreach (var juego in juegos)
            {
                Juegos.Add(juego);
            }
            StatusMessage = $"Se encontraron {Juegos.Count} juegos";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al buscar juegos: {ex.Message}";
        }
    }

    /// <summary>
    /// Crea un nuevo juego
    /// </summary>
    private async Task CreateJuegoAsync()
    {
        try
        {
            var juegoDto = new JuegoCreateUpdateDto
            {
                Nombre = Nombre,
                Descripcion = string.IsNullOrWhiteSpace(Descripcion) ? null : Descripcion,
                CodJugador = SelectedCreador?.CodJugador == 0 ? null : SelectedCreador?.CodJugador,
                Activo = Activo
            };

            var id = await _juegoService.CreateJuegoAsync(juegoDto);
            StatusMessage = $"Juego creado exitosamente con ID: {id}";
            
            await LoadJuegosAsync();
            ClearForm();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al crear juego: {ex.Message}";
        }
    }

    /// <summary>
    /// Actualiza un juego existente
    /// </summary>
    private async Task UpdateJuegoAsync()
    {
        if (SelectedJuego == null) return;

        try
        {
            var juegoDto = new JuegoCreateUpdateDto
            {
                Nombre = Nombre,
                Descripcion = string.IsNullOrWhiteSpace(Descripcion) ? null : Descripcion,
                CodJugador = SelectedCreador?.CodJugador == 0 ? null : SelectedCreador?.CodJugador,
                Activo = Activo
            };

            var success = await _juegoService.UpdateJuegoAsync(SelectedJuego.CodJuego, juegoDto);
            StatusMessage = success ? "Juego actualizado exitosamente" : "Error al actualizar juego";
            
            if (success)
            {
                await LoadJuegosAsync();
                CancelEdit();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al actualizar juego: {ex.Message}";
        }
    }

    /// <summary>
    /// Elimina un juego
    /// </summary>
    private async Task DeleteJuegoAsync()
    {
        if (SelectedJuego == null) return;

        try
        {
            var success = await _juegoService.DeleteJuegoAsync(SelectedJuego.CodJuego);
            StatusMessage = success ? "Juego eliminado exitosamente" : "Error al eliminar juego";
            
            if (success)
            {
                await LoadJuegosAsync();
                ClearForm();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al eliminar juego: {ex.Message}";
        }
    }

    /// <summary>
    /// Cancela la edición actual
    /// </summary>
    private void CancelEdit()
    {
        IsEditing = false;
        SelectedJuego = null;
        ClearForm();
    }

    /// <summary>
    /// Prepara el formulario para crear un nuevo juego
    /// </summary>
    private void PrepareNew()
    {
        IsEditing = false;
        SelectedJuego = null;
        ClearForm();
    }

    /// <summary>
    /// Carga los datos del juego seleccionado para edición
    /// </summary>
    private void LoadSelectedJuegoForEdit()
    {
        if (SelectedJuego != null)
        {
            Nombre = SelectedJuego.Nombre;
            Descripcion = SelectedJuego.Descripcion ?? string.Empty;
            Activo = SelectedJuego.Activo;
            SelectedCreador = Jugadores.FirstOrDefault(j => j.CodJugador == (SelectedJuego.CodJugador ?? 0));
            IsEditing = true;
        }
    }

    /// <summary>
    /// Limpia el formulario
    /// </summary>
    private void ClearForm()
    {
        Nombre = string.Empty;
        Descripcion = string.Empty;
        Activo = true;
        SelectedCreador = Jugadores.FirstOrDefault();
    }

    /// <summary>
    /// Actualiza el estado de los comandos
    /// </summary>
    private void UpdateCommandStates()
    {
        (CreateCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (UpdateCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }
}
