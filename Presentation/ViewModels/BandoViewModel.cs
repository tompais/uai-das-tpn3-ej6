using System.Collections.ObjectModel;
using System.Windows.Input;
using UaiDasTpn3Ej6.Application.DTOs;
using UaiDasTpn3Ej6.Application.Services;

namespace UaiDasTpn3Ej6.Presentation.ViewModels;

/// <summary>
/// ViewModel para la gestión de Bandos (ABM)
/// </summary>
public class BandoViewModel : BaseViewModel
{
    private readonly BandoService _bandoService;
    private BandoDto? _selectedBando;
    private string _searchText = string.Empty;
    private string _nombre = string.Empty;
    private bool _activo = true;
    private bool _isEditing;
    private string _statusMessage = string.Empty;

    public BandoViewModel(BandoService bandoService)
    {
        _bandoService = bandoService;
        Bandos = new ObservableCollection<BandoDto>();
        
        // Inicializar comandos
        LoadBandosCommand = new RelayCommand(async () => await LoadBandosAsync());
        SearchCommand = new RelayCommand(async () => await SearchBandosAsync());
        CreateCommand = new RelayCommand(async () => await CreateBandoAsync(), () => !IsEditing);
        UpdateCommand = new RelayCommand(async () => await UpdateBandoAsync(), () => IsEditing && SelectedBando != null);
        DeleteCommand = new RelayCommand(async () => await DeleteBandoAsync(), () => SelectedBando != null);
        CancelCommand = new RelayCommand(CancelEdit);
        NewCommand = new RelayCommand(PrepareNew);
        
        // Cargar datos iniciales
        LoadBandosCommand.Execute(null);
    }

    // Propiedades observables
    public ObservableCollection<BandoDto> Bandos { get; }

    public BandoDto? SelectedBando
    {
        get => _selectedBando;
        set
        {
            if (SetProperty(ref _selectedBando, value))
            {
                LoadSelectedBandoForEdit();
                UpdateCommandStates();
            }
        }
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

    public string FormTitle => IsEditing ? "Editar Bando" : "Nuevo Bando";

    // Comandos
    public ICommand LoadBandosCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand CreateCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand NewCommand { get; }

    /// <summary>
    /// Carga todos los bandos
    /// </summary>
    private async Task LoadBandosAsync()
    {
        try
        {
            var bandos = await _bandoService.GetAllBandosAsync();
            Bandos.Clear();
            foreach (var bando in bandos)
            {
                Bandos.Add(bando);
            }
            StatusMessage = $"Se cargaron {Bandos.Count} bandos";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar bandos: {ex.Message}";
        }
    }

    /// <summary>
    /// Busca bandos por nombre
    /// </summary>
    private async Task SearchBandosAsync()
    {
        try
        {
            var bandos = string.IsNullOrWhiteSpace(SearchText) 
                ? await _bandoService.GetAllBandosAsync()
                : await _bandoService.BuscarBandosAsync(SearchText);
            
            Bandos.Clear();
            foreach (var bando in bandos)
            {
                Bandos.Add(bando);
            }
            StatusMessage = $"Se encontraron {Bandos.Count} bandos";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al buscar bandos: {ex.Message}";
        }
    }

    /// <summary>
    /// Crea un nuevo bando
    /// </summary>
    private async Task CreateBandoAsync()
    {
        try
        {
            var bandoDto = new BandoCreateUpdateDto
            {
                Nombre = Nombre,
                Activo = Activo
            };

            var id = await _bandoService.CreateBandoAsync(bandoDto);
            StatusMessage = $"Bando creado exitosamente con ID: {id}";
            
            await LoadBandosAsync();
            ClearForm();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al crear bando: {ex.Message}";
        }
    }

    /// <summary>
    /// Actualiza un bando existente
    /// </summary>
    private async Task UpdateBandoAsync()
    {
        if (SelectedBando == null) return;

        try
        {
            var bandoDto = new BandoCreateUpdateDto
            {
                Nombre = Nombre,
                Activo = Activo
            };

            var success = await _bandoService.UpdateBandoAsync(SelectedBando.CodBando, bandoDto);
            StatusMessage = success ? "Bando actualizado exitosamente" : "Error al actualizar bando";
            
            if (success)
            {
                await LoadBandosAsync();
                CancelEdit();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al actualizar bando: {ex.Message}";
        }
    }

    /// <summary>
    /// Elimina un bando
    /// </summary>
    private async Task DeleteBandoAsync()
    {
        if (SelectedBando == null) return;

        try
        {
            var success = await _bandoService.DeleteBandoAsync(SelectedBando.CodBando);
            StatusMessage = success ? "Bando eliminado exitosamente" : "Error al eliminar bando";
            
            if (success)
            {
                await LoadBandosAsync();
                ClearForm();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al eliminar bando: {ex.Message}";
        }
    }

    /// <summary>
    /// Cancela la edición actual
    /// </summary>
    private void CancelEdit()
    {
        IsEditing = false;
        SelectedBando = null;
        ClearForm();
    }

    /// <summary>
    /// Prepara el formulario para crear un nuevo bando
    /// </summary>
    private void PrepareNew()
    {
        IsEditing = false;
        SelectedBando = null;
        ClearForm();
    }

    /// <summary>
    /// Carga los datos del bando seleccionado para edición
    /// </summary>
    private void LoadSelectedBandoForEdit()
    {
        if (SelectedBando != null)
        {
            Nombre = SelectedBando.Nombre;
            Activo = SelectedBando.Activo;
            IsEditing = true;
        }
    }

    /// <summary>
    /// Limpia el formulario
    /// </summary>
    private void ClearForm()
    {
        Nombre = string.Empty;
        Activo = true;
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
