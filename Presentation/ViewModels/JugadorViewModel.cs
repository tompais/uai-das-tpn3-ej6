using System.Collections.ObjectModel;
using System.Windows.Input;
using UaiDasTpn3Ej6.Application.DTOs;
using UaiDasTpn3Ej6.Application.Services;

namespace UaiDasTpn3Ej6.Presentation.ViewModels;

/// <summary>
/// ViewModel para la gestión de Jugadores (ABM)
/// </summary>
public class JugadorViewModel : BaseViewModel
{
    private readonly JugadorService _jugadorService;
    private readonly BandoService _bandoService;
    private JugadorDto? _selectedJugador;
    private BandoDto? _selectedBando;
    private string _searchText = string.Empty;
    private string _nombre = string.Empty;
    private string _apellido = string.Empty;
    private bool _activo = true;
    private bool _isEditing;
    private string _statusMessage = string.Empty;

    public JugadorViewModel(JugadorService jugadorService, BandoService bandoService)
    {
        _jugadorService = jugadorService;
        _bandoService = bandoService;
        Jugadores = new ObservableCollection<JugadorDto>();
        Bandos = new ObservableCollection<BandoDto>();
        
        // Inicializar comandos
        LoadJugadoresCommand = new RelayCommand(async () => await LoadJugadoresAsync());
        SearchCommand = new RelayCommand(async () => await SearchJugadoresAsync());
        CreateCommand = new RelayCommand(async () => await CreateJugadorAsync(), () => !IsEditing);
        UpdateCommand = new RelayCommand(async () => await UpdateJugadorAsync(), () => IsEditing && SelectedJugador != null);
        DeleteCommand = new RelayCommand(async () => await DeleteJugadorAsync(), () => SelectedJugador != null);
        CancelCommand = new RelayCommand(CancelEdit);
        NewCommand = new RelayCommand(PrepareNew);
        
        // Cargar datos iniciales
        LoadInitialDataAsync();
    }

    // Propiedades observables
    public ObservableCollection<JugadorDto> Jugadores { get; }
    public ObservableCollection<BandoDto> Bandos { get; }

    public JugadorDto? SelectedJugador
    {
        get => _selectedJugador;
        set
        {
            if (SetProperty(ref _selectedJugador, value))
            {
                LoadSelectedJugadorForEdit();
                UpdateCommandStates();
            }
        }
    }

    public BandoDto? SelectedBando
    {
        get => _selectedBando;
        set => SetProperty(ref _selectedBando, value);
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

    public string Apellido
    {
        get => _apellido;
        set => SetProperty(ref _apellido, value);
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

    public string FormTitle => IsEditing ? "Editar Jugador" : "Nuevo Jugador";

    // Comandos
    public ICommand LoadJugadoresCommand { get; }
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
        await LoadBandosAsync();
        await LoadJugadoresAsync();
    }

    /// <summary>
    /// Carga todos los bandos para el ComboBox
    /// </summary>
    private async Task LoadBandosAsync()
    {
        try
        {
            var bandos = await _bandoService.GetBandosActivosAsync();
            Bandos.Clear();
            foreach (var bando in bandos)
            {
                Bandos.Add(bando);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar bandos: {ex.Message}";
        }
    }

    /// <summary>
    /// Carga todos los jugadores
    /// </summary>
    private async Task LoadJugadoresAsync()
    {
        try
        {
            var jugadores = await _jugadorService.GetAllJugadoresAsync();
            Jugadores.Clear();
            foreach (var jugador in jugadores)
            {
                Jugadores.Add(jugador);
            }
            StatusMessage = $"Se cargaron {Jugadores.Count} jugadores";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar jugadores: {ex.Message}";
        }
    }

    /// <summary>
    /// Busca jugadores por nombre o apellido
    /// </summary>
    private async Task SearchJugadoresAsync()
    {
        try
        {
            var jugadores = string.IsNullOrWhiteSpace(SearchText) 
                ? await _jugadorService.GetAllJugadoresAsync()
                : await _jugadorService.BuscarJugadoresAsync(SearchText);
            
            Jugadores.Clear();
            foreach (var jugador in jugadores)
            {
                Jugadores.Add(jugador);
            }
            StatusMessage = $"Se encontraron {Jugadores.Count} jugadores";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al buscar jugadores: {ex.Message}";
        }
    }

    /// <summary>
    /// Crea un nuevo jugador
    /// </summary>
    private async Task CreateJugadorAsync()
    {
        if (SelectedBando == null)
        {
            StatusMessage = "Debe seleccionar un bando";
            return;
        }

        try
        {
            var jugadorDto = new JugadorCreateUpdateDto
            {
                Nombre = Nombre,
                Apellido = Apellido,
                CodBando = SelectedBando.CodBando,
                Activo = Activo
            };

            var id = await _jugadorService.CreateJugadorAsync(jugadorDto);
            StatusMessage = $"Jugador creado exitosamente con ID: {id}";
            
            await LoadJugadoresAsync();
            ClearForm();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al crear jugador: {ex.Message}";
        }
    }

    /// <summary>
    /// Actualiza un jugador existente
    /// </summary>
    private async Task UpdateJugadorAsync()
    {
        if (SelectedJugador == null || SelectedBando == null) return;

        try
        {
            var jugadorDto = new JugadorCreateUpdateDto
            {
                Nombre = Nombre,
                Apellido = Apellido,
                CodBando = SelectedBando.CodBando,
                Activo = Activo
            };

            var success = await _jugadorService.UpdateJugadorAsync(SelectedJugador.CodJugador, jugadorDto);
            StatusMessage = success ? "Jugador actualizado exitosamente" : "Error al actualizar jugador";
            
            if (success)
            {
                await LoadJugadoresAsync();
                CancelEdit();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al actualizar jugador: {ex.Message}";
        }
    }

    /// <summary>
    /// Elimina un jugador
    /// </summary>
    private async Task DeleteJugadorAsync()
    {
        if (SelectedJugador == null) return;

        try
        {
            var success = await _jugadorService.DeleteJugadorAsync(SelectedJugador.CodJugador);
            StatusMessage = success ? "Jugador eliminado exitosamente" : "Error al eliminar jugador";
            
            if (success)
            {
                await LoadJugadoresAsync();
                ClearForm();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al eliminar jugador: {ex.Message}";
        }
    }

    /// <summary>
    /// Cancela la edición actual
    /// </summary>
    private void CancelEdit()
    {
        IsEditing = false;
        SelectedJugador = null;
        ClearForm();
    }

    /// <summary>
    /// Prepara el formulario para crear un nuevo jugador
    /// </summary>
    private void PrepareNew()
    {
        IsEditing = false;
        SelectedJugador = null;
        ClearForm();
    }

    /// <summary>
    /// Carga los datos del jugador seleccionado para edición
    /// </summary>
    private void LoadSelectedJugadorForEdit()
    {
        if (SelectedJugador != null)
        {
            Nombre = SelectedJugador.Nombre;
            Apellido = SelectedJugador.Apellido;
            Activo = SelectedJugador.Activo;
            SelectedBando = Bandos.FirstOrDefault(b => b.CodBando == SelectedJugador.CodBando);
            IsEditing = true;
        }
    }

    /// <summary>
    /// Limpia el formulario
    /// </summary>
    private void ClearForm()
    {
        Nombre = string.Empty;
        Apellido = string.Empty;
        Activo = true;
        SelectedBando = null;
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
