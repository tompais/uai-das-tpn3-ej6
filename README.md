# Sistema de Gestión de Juegos - TP3 Ejercicio 6

## 📋 Descripción

Sistema de gestión de juegos desarrollado con **Clean Architecture** y **ADO.NET** usando **.NET 8** y **Avalonia UI**. Este proyecto implementa un sistema ABM (Alta, Baja, Modificación) completo para gestionar juegos, jugadores, bandos y sus asociaciones.

## 🏗️ Arquitectura del Proyecto

El proyecto sigue los principios de **Clean Architecture** con las siguientes capas:

```
UaiDasTpn3Ej6/
├── Domain/                     # Capa de Dominio
│   ├── Entities/              # Entidades del negocio
│   │   ├── Bando.cs
│   │   ├── Jugador.cs
│   │   ├── Juego.cs
│   │   └── JuegoJugador.cs
│   └── Interfaces/            # Contratos de repositorios
│       ├── IRepository.cs
│       ├── IBandoRepository.cs
│       ├── IJugadorRepository.cs
│       ├── IJuegoRepository.cs
│       └── IJuegoJugadorRepository.cs
├── Infrastructure/            # Capa de Infraestructura
│   ├── Data/
│   │   └── DatabaseConnection.cs
│   └── Repositories/         # Implementaciones con ADO.NET
│       ├── BandoRepository.cs
│       ├── JugadorRepository.cs
│       ├── JuegoRepository.cs
│       └── JuegoJugadorRepository.cs
├── Application/              # Capa de Aplicación
│   ├── Services/            # Servicios de negocio
│   │   ├── BandoService.cs
│   │   ├── JugadorService.cs
│   │   └── JuegoService.cs
│   └── DTOs/               # Objetos de transferencia de datos
│       ├── BandoDto.cs
│       ├── JugadorDto.cs
│       └── JuegoDto.cs
├── Presentation/           # Capa de Presentación (UI)
│   ├── ViewModels/        # ViewModels MVVM
│   │   ├── BaseViewModel.cs
│   │   ├── MainWindowViewModel.cs
│   │   ├── BandoViewModel.cs
│   │   ├── JugadorViewModel.cs
│   │   ├── JuegoViewModel.cs
│   │   └── JuegoJugadorViewModel.cs
│   └── Views/            # Vistas Avalonia
│       ├── BandoView.axaml
│       ├── JugadorView.axaml
│       ├── JuegoView.axaml
│       └── JuegoJugadorView.axaml
└── Scripts/              # Scripts SQL
    └── CreateDatabase.sql
```

## 🗄️ Base de Datos

### Estructura de Tablas

1. **Bando**
   - `Cod_Bando` (PK, IDENTITY)
   - `Nombre` (NVARCHAR(100), UNIQUE)
   - `FechaCreacion` (DATETIME2)
   - `Activo` (BIT)

2. **Jugador**
   - `Cod_Jugador` (PK, IDENTITY)
   - `Nombre` (NVARCHAR(50))
   - `Apellido` (NVARCHAR(50))
   - `Cod_Bando` (FK)
   - `FechaRegistro` (DATETIME2)
   - `Activo` (BIT)

3. **Juego**
   - `Cod_Juego` (PK, IDENTITY)
   - `Nombre` (NVARCHAR(100))
   - `Descripcion` (NVARCHAR(500))
   - `Cod_Jugador` (FK, opcional)
   - `FechaCreacion` (DATETIME2)
   - `Activo` (BIT)

4. **Juego_Jugadores** (Tabla intermedia)
   - `Cod_Juego` (PK, FK)
   - `Cod_Jugador` (PK, FK)
   - `FechaIngreso` (DATETIME2)
   - `Activo` (BIT)

### Script de Base de Datos

El archivo `Scripts/CreateDatabase.sql` es **idempotente** y incluye:
- Creación de la base de datos `GameManagementDB`
- Creación de todas las tablas con sus relaciones
- Índices para optimizar consultas
- Datos de prueba iniciales

## 🔧 Configuración

### Variables de Entorno (Opcionales)

El sistema utiliza las siguientes variables de entorno para la conexión a la base de datos:

```bash
DB_SERVER=localhost,1433      # Por defecto
DB_DATABASE=GameManagementDB  # Por defecto  
DB_USER=                      # Vacío usa Windows Authentication
DB_PASSWORD=                  # Vacío usa Windows Authentication
```

Si no se configuran las variables, el sistema usa:
- **Servidor**: `localhost:1433`
- **Base de datos**: `GameManagementDB`
- **Autenticación**: Windows Authentication (Integrated Security)

### Requisitos del Sistema

- **.NET 8 SDK**
- **SQL Server** (LocalDB, Express, o completo)
- **Windows, macOS o Linux** (multiplataforma con Avalonia)

## 🚀 Instalación y Ejecución

### 1. Clonar y Restaurar Dependencias

```bash
# Restaurar paquetes NuGet
dotnet restore

# Compilar el proyecto
dotnet build
```

### 2. Configurar Base de Datos

```bash
# Ejecutar el script SQL en SQL Server Management Studio o:
sqlcmd -S localhost -d master -i Scripts/CreateDatabase.sql
```

### 3. Ejecutar la Aplicación

```bash
dotnet run
```

## 💻 Funcionalidades

### Sistema MDI (Multiple Document Interface)

La aplicación presenta un sistema MDI con navegación por menús:

- **Gestión → Bandos**: ABM de bandos
- **Gestión → Jugadores**: ABM de jugadores
- **Gestión → Juegos**: ABM de juegos  
- **Gestión → Asociaciones Juego-Jugador**: Gestión de relaciones

### Módulo de Bandos

- ✅ Crear, editar, eliminar bandos
- ✅ Búsqueda por nombre
- ✅ Validación de nombres únicos
- ✅ Control de bandos con jugadores asociados

### Módulo de Jugadores

- ✅ Crear, editar, eliminar jugadores
- ✅ Asignación de bando obligatoria
- ✅ Búsqueda por nombre o apellido
- ✅ Validación de datos

### Módulo de Juegos

- ✅ Crear, editar, eliminar juegos
- ✅ Asignación opcional de jugador creador
- ✅ Búsqueda por nombre
- ✅ Gestión de descripciones

### Módulo de Asociaciones Juego-Jugador

- ✅ Asociar jugadores a juegos
- ✅ Desasociar jugadores de juegos
- ✅ Vista de jugadores por juego
- ✅ Control de duplicados
- ✅ Registro de fechas de ingreso

## 🛠️ Tecnologías Utilizadas

- **Framework**: .NET 8
- **UI Framework**: Avalonia UI 11.3.6
- **Base de Datos**: SQL Server
- **ORM**: ADO.NET (sin Entity Framework)
- **Arquitectura**: Clean Architecture
- **Patrón**: MVVM (Model-View-ViewModel)
- **Linting**: Microsoft.CodeAnalysis.NetAnalyzers

## 📋 Principios Aplicados

### Clean Code

- ✅ Nombres descriptivos y significativos
- ✅ Métodos pequeños y cohesivos
- ✅ Comentarios explicativos en métodos complejos
- ✅ Separación de responsabilidades
- ✅ Principio DRY (Don't Repeat Yourself)

### Clean Architecture

- ✅ Separación en capas bien definidas
- ✅ Dependencias hacia el interior
- ✅ Interfaces para abstraer implementaciones
- ✅ Inversión de dependencias
- ✅ Independencia de frameworks externos

### Buenas Prácticas

- ✅ Manejo de excepciones
- ✅ Validaciones de entrada
- ✅ Operaciones asíncronas (async/await)
- ✅ Patrón Repository
- ✅ Singleton para conexión DB
- ✅ Eliminación lógica de registros

## 🔍 Linting y Calidad de Código

El proyecto incluye analizadores de código que verifican:

- **Microsoft.CodeAnalysis.NetAnalyzers**: Reglas de calidad .NET
- **TreatWarningsAsErrors**: Convierte warnings en errores
- Cumplimiento de convenciones de naming
- Detección de código no utilizado
- Sugerencias de mejora de rendimiento

## 🧪 Datos de Prueba

El script inicial incluye datos de ejemplo:

### Bandos
- Aliados
- Axis  
- Neutrales
- Rebeldes

### Jugadores
- Juan Pérez (Aliados)
- María González (Aliados)
- Carlos López (Axis)
- Ana Martínez (Axis)
- Luis Rodríguez (Neutrales)
- Carmen Fernández (Rebeldes)

### Juegos
- Guerra Mundial II
- Batalla Espacial
- Reino Fantasy

## 🐛 Solución de Problemas

### Error de Conexión a Base de Datos

1. Verificar que SQL Server esté ejecutándose
2. Confirmar la cadena de conexión
3. Usar el menú "Base de Datos → Probar Conexión"

### Error de Compilación

1. Verificar versión de .NET 8 SDK
2. Restaurar dependencias: `dotnet restore`
3. Limpiar y recompilar: `dotnet clean && dotnet build`

## 👨‍💻 Desarrollo

### Estructura de Commits

El proyecto sigue buenas prácticas de versionado y está documentado para facilitar el mantenimiento y la extensión de funcionalidades.

### Extensibilidad

La arquitectura permite fácilmente:
- Agregar nuevas entidades
- Implementar nuevos repositorios
- Crear nuevas vistas
- Cambiar proveedores de base de datos

---

**Desarrollado por**: Tom Pais  
**Asignatura**: Desarrollo y Arquitectura de Software  
**TP**: 3 - Ejercicio 6  
**Framework**: .NET 8 + Avalonia UI + ADO.NET
