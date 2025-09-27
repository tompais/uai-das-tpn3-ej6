using System.Collections.ObjectModel;
using System.Windows.Input;
using UaiDasTpn3Ej6.Application.DTOs;
using UaiDasTpn3Ej6.Application.Services;

namespace UaiDasTpn3Ej6.Presentation.ViewModels;

/// <summary>
/// ViewModel para la gestión de asociaciones Juego-Jugador
/// </summary>
public class JuegoJugadorViewModel : BaseViewModel
{
    private readonly JuegoService _juegoService;
    private readonly JugadorService _jugadorService;
    private JuegoDto? _selectedJuego;
    private JugadorDto? _selectedJugadorDisponible;
    private JuegoJugadorDto? _selectedAsociacion;
    private string _statusMessage = string.Empty;

    public JuegoJugadorViewModel(JuegoService juegoService)
    {
        _juegoService = juegoService;
        // Obtener JugadorService desde el JuegoService (necesitamos acceso para cargar jugadores disponibles)
        _jugadorService = new JugadorService(
            new Infrastructure.Repositories.JugadorRepository(Infrastructure.Data.DatabaseConnection.GetInstance()),
            new Infrastructure.Repositories.BandoRepository(Infrastructure.Data.DatabaseConnection.GetInstance()));

        Juegos = new ObservableCollection<JuegoDto>();
        JugadoresDisponibles = new ObservableCollection<JugadorDto>();
        JugadoresAsociados = new ObservableCollection<JuegoJugadorDto>();

        // Inicializar comandos
        LoadJuegosCommand = new RelayCommand(async () => await LoadJuegosAsync());
        CargarJugadoresCommand = new RelayCommand(async () => await CargarJugadoresDisponiblesAsync());
        AsociarJugadorCommand = new RelayCommand(async () => await AsociarJugadorAsync(),
            () => SelectedJuego != null && SelectedJugadorDisponible != null);
        DesasociarJugadorCommand = new RelayCommand(async () => await DesasociarJugadorAsync(),
            () => SelectedAsociacion != null);

        // Cargar datos iniciales
        LoadJuegosCommand.Execute(null);
    }

    // Propiedades observables
    public ObservableCollection<JuegoDto> Juegos { get; }
    public ObservableCollection<JugadorDto> JugadoresDisponibles { get; }
    public ObservableCollection<JuegoJugadorDto> JugadoresAsociados { get; }

    public JuegoDto? SelectedJuego
    {
        get => _selectedJuego;
        set
        {
            if (SetProperty(ref _selectedJuego, value))
            {
                _ = CargarJugadoresDelJuegoAsync();
                _ = CargarJugadoresDisponiblesAsync();
                UpdateCommandStates();
            }
        }
    }

    public JugadorDto? SelectedJugadorDisponible
    {
        get => _selectedJugadorDisponible;
        set
        {
            if (SetProperty(ref _selectedJugadorDisponible, value))
            {
                UpdateCommandStates();
            }
        }
    }

    public JuegoJugadorDto? SelectedAsociacion
    {
        get => _selectedAsociacion;
        set
        {
            if (SetProperty(ref _selectedAsociacion, value))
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

    public string JuegoInfo => SelectedJuego != null
        ? $"Juego: {SelectedJuego.Nombre} - Jugadores asociados: {JugadoresAsociados.Count}"
        : "Seleccione un juego para ver sus jugadores";

    // Comandos
    public ICommand LoadJuegosCommand { get; }
    public ICommand CargarJugadoresCommand { get; }
    public ICommand AsociarJugadorCommand { get; }
    public ICommand DesasociarJugadorCommand { get; }

    /// <summary>
    /// Carga todos los juegos activos
    /// </summary>
    private async Task LoadJuegosAsync()
    {
        try
        {
            var juegos = await _juegoService.GetJuegosActivosAsync();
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
    /// Carga los jugadores ya asociados al juego seleccionado
    /// </summary>
    private async Task CargarJugadoresDelJuegoAsync()
    {
        if (SelectedJuego == null) return;

        try
        {
            var jugadores = await _juegoService.GetJugadoresByJuegoAsync(SelectedJuego.CodJuego);
            JugadoresAsociados.Clear();
            foreach (var jugador in jugadores)
            {
                JugadoresAsociados.Add(jugador);
            }
            OnPropertyChanged(nameof(JuegoInfo));
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar jugadores del juego: {ex.Message}";
        }
    }

    /// <summary>
    /// Carga los jugadores disponibles para asociar (que no están ya en el juego)
    /// </summary>
    private async Task CargarJugadoresDisponiblesAsync()
    {
        if (SelectedJuego == null) return;

        try
        {
            // Obtener todos los jugadores activos
            var todosJugadores = await _jugadorService.GetJugadoresActivosAsync();

            // Obtener jugadores ya asociados al juego
            var jugadoresAsociados = await _juegoService.GetJugadoresByJuegoAsync(SelectedJuego.CodJuego);
            var codigosAsociados = jugadoresAsociados.Select(j => j.CodJugador).ToHashSet();

            // Filtrar jugadores disponibles
            var jugadoresDisponibles = todosJugadores
                .Where(j => !codigosAsociados.Contains(j.CodJugador))
                .ToList();

            JugadoresDisponibles.Clear();
            foreach (var jugador in jugadoresDisponibles)
            {
                JugadoresDisponibles.Add(jugador);
            }

            StatusMessage = $"Jugadores disponibles para asociar: {JugadoresDisponibles.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar jugadores disponibles: {ex.Message}";
        }
    }

    /// <summary>
    /// Asocia un jugador al juego seleccionado
    /// </summary>
    private async Task AsociarJugadorAsync()
    {
        if (SelectedJuego == null || SelectedJugadorDisponible == null) return;

        try
        {
            var success = await _juegoService.AsociarJugadorAsync(
                SelectedJuego.CodJuego,
                SelectedJugadorDisponible.CodJugador);

            if (success)
            {
                StatusMessage = $"Jugador {SelectedJugadorDisponible.NombreCompleto} asociado exitosamente";
                await CargarJugadoresDelJuegoAsync();
                await CargarJugadoresDisponiblesAsync();
                SelectedJugadorDisponible = null;
            }
            else
            {
                StatusMessage = "Error al asociar jugador";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al asociar jugador: {ex.Message}";
        }
    }

    /// <summary>
    /// Desasocia un jugador del juego seleccionado
    /// </summary>
    private async Task DesasociarJugadorAsync()
    {
        if (SelectedAsociacion == null) return;

        try
        {
            var success = await _juegoService.DesasociarJugadorAsync(
                SelectedAsociacion.CodJuego,
                SelectedAsociacion.CodJugador);

            if (success)
            {
                StatusMessage = $"Jugador {SelectedAsociacion.NombreCompletoJugador} desasociado exitosamente";
                await CargarJugadoresDelJuegoAsync();
                await CargarJugadoresDisponiblesAsync();
                SelectedAsociacion = null;
            }
            else
            {
                StatusMessage = "Error al desasociar jugador";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al desasociar jugador: {ex.Message}";
        }
    }

    /// <summary>
    /// Actualiza el estado de los comandos
    /// </summary>
    private void UpdateCommandStates()
    {
        (AsociarJugadorCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (DesasociarJugadorCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }
}
