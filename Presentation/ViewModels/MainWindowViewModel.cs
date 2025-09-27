using System.Diagnostics;
using UaiDasTpn3Ej6.Application.Services;
using UaiDasTpn3Ej6.Infrastructure.Data;
using UaiDasTpn3Ej6.Infrastructure.Repositories;

namespace UaiDasTpn3Ej6.Presentation.ViewModels;

/// <summary>
/// ViewModel principal que maneja la ventana MDI y la navegación entre formularios
/// </summary>
public class MainWindowViewModel : BaseViewModel
{
    private readonly DatabaseConnection _dbConnection;
    private readonly BandoService _bandoService;
    private readonly JugadorService _jugadorService;
    private readonly JuegoService _juegoService;
    private BaseViewModel? _currentView;

    public MainWindowViewModel()
    {
        // Inicializar conexión y servicios
        _dbConnection = DatabaseConnection.GetInstance();

        // Inicializar repositorios
        var bandoRepo = new BandoRepository(_dbConnection);
        var jugadorRepo = new JugadorRepository(_dbConnection);
        var juegoRepo = new JuegoRepository(_dbConnection);
        var juegoJugadorRepo = new JuegoJugadorRepository(_dbConnection);

        // Inicializar servicios
        _bandoService = new BandoService(bandoRepo, jugadorRepo);
        _jugadorService = new JugadorService(jugadorRepo, bandoRepo);
        _juegoService = new JuegoService(juegoRepo, jugadorRepo, juegoJugadorRepo);

        // Inicializar comandos
        ShowBandosCommand = new RelayCommand(ShowBandos);
        ShowJugadoresCommand = new RelayCommand(ShowJugadores);
        ShowJuegosCommand = new RelayCommand(ShowJuegos);
        ShowJuegoJugadoresCommand = new RelayCommand(ShowJuegoJugadores);
        TestConnectionCommand = new RelayCommand(TestConnection);

        // Inicializar con la vista de bandos
        ShowBandos();
    }

    /// <summary>
    /// Gets or sets vista actual mostrada en el área de contenido
    /// </summary>
    public BaseViewModel? CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    /// <summary>
    /// Gets el título de la ventana principal
    /// </summary>
    public string Title => "Sistema de Gestión de Juegos - UaiDasTpn3Ej6";

    /// <summary>
    /// Gets información de conexión a la base de datos
    /// </summary>
    public string ConnectionInfo => _dbConnection.GetConnectionInfo();

    // Comandos para navegación
    public ICommand ShowBandosCommand { get; }
    public ICommand ShowJugadoresCommand { get; }
    public ICommand ShowJuegosCommand { get; }
    public ICommand ShowJuegoJugadoresCommand { get; }
    public ICommand TestConnectionCommand { get; }

    /// <summary>
    /// Muestra la vista de gestión de Bandos
    /// </summary>
    private void ShowBandos()
    {
        CurrentView = new BandoViewModel(_bandoService);
    }

    /// <summary>
    /// Muestra la vista de gestión de Jugadores
    /// </summary>
    private void ShowJugadores()
    {
        CurrentView = new JugadorViewModel(_jugadorService, _bandoService);
    }

    /// <summary>
    /// Muestra la vista de gestión de Juegos
    /// </summary>
    private void ShowJuegos()
    {
        CurrentView = new JuegoViewModel(_juegoService, _jugadorService);
    }

    /// <summary>
    /// Muestra la vista de gestión de asociaciones Juego-Jugador
    /// </summary>
    private void ShowJuegoJugadores()
    {
        CurrentView = new JuegoJugadorViewModel(_juegoService);
    }

    /// <summary>
    /// Prueba la conexión a la base de datos
    /// </summary>
    private async void TestConnection()
    {
        try
        {
            var isConnected = await _dbConnection.TestConnectionAsync();
            var message = isConnected ? "✓ Conexión exitosa" : "✗ Error de conexión";
            // TODO: Mostrar mensaje al usuario
            Debug.WriteLine(message);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error de conexión: {ex.Message}");
        }
    }
}

/// <summary>
/// Implementación simple de ICommand para los comandos de navegación
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke() ?? true;
    }

    public void Execute(object? parameter)
    {
        _execute();
    }

    public void RaiseCanExecuteChanged()
    {
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
