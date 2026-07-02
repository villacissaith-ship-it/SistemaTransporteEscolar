# Sistema de Control de Transporte Escolar

Aplicación de escritorio (Windows Forms) en C# con Entity Framework Core (SQLite) para gestionar
rutas y estudiantes de transporte escolar.

## Tablas / Entidades

- **Conductores**: Nombre, Licencia, Teléfono.
- **Vehículos**: Placa, Modelo, Capacidad, Conductor asignado (FK a Conductores).
- **Rutas**: Nombre, Descripción, Vehículo asignado (FK a Vehículos).
- **Estudiantes**: Nombre, Grado, Dirección, Ruta asignada (FK a Rutas).

### Relaciones
Conductor (1) → (N) Vehículos → (1) Ruta (1) → (N) Estudiantes

## Funcionalidades

- CRUD completo (Crear, Leer, Actualizar, Eliminar) para las 4 tablas, cada una en su propio
  formulario, accesible desde el menú del formulario principal (MDI).
- Combos con las relaciones (un vehículo se asigna a un conductor, una ruta se asigna a un
  vehículo, un estudiante se asigna a una ruta).
- **Reporte de Estudiantes por Ruta**: muestra en un árbol cada ruta con su vehículo, su
  conductor y el listado de estudiantes asignados, incluyendo el conteo total.
- Base de datos SQLite local (`TransporteEscolar.db`), se crea automáticamente al ejecutar
  la aplicación por primera vez, con datos de ejemplo (seed).

## Cómo ejecutar el proyecto

### Requisitos
- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (con la carga de trabajo "Desarrollo de escritorio de .NET")

### Pasos

1. Abrir la carpeta del proyecto en Visual Studio (`SistemaTransporteEscolar.csproj`), o desde
   consola:
   ```
   cd SistemaTransporteEscolar
   dotnet restore
   dotnet run
   ```
2. Al iniciar, la aplicación crea automáticamente el archivo `TransporteEscolar.db` (SQLite)
   junto al ejecutable, con dos conductores, dos vehículos, dos rutas y tres estudiantes de
   ejemplo.
3. Use el menú superior para navegar entre **Estudiantes**, **Rutas**, **Conductores**,
   **Vehículos** y el **Reporte**.

## Subir el proyecto a un versionador de código (Git)

Desde la carpeta raíz del proyecto:

```bash
git init
git add .
git commit -m "Sistema de Control de Transporte Escolar - CRUD con EF Core"
git branch -M main
git remote add origin <URL_DE_TU_REPOSITORIO>
git push -u origin main
```

## Estructura del proyecto

```
SistemaTransporteEscolar/
├── Models/
│   ├── Estudiante.cs
│   ├── Ruta.cs
│   ├── Conductor.cs
│   └── Vehiculo.cs
├── Data/
│   ├── AppDbContext.cs
│   └── DbInitializer.cs
├── Forms/
│   ├── FormPrincipal.cs
│   ├── FormEstudiantes.cs
│   ├── FormRutas.cs
│   ├── FormConductores.cs
│   ├── FormVehiculos.cs
│   └── FormReporte.cs
├── Program.cs
└── SistemaTransporteEscolar.csproj
```
