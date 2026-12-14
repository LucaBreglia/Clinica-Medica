# Sistema de Gestión de Clínica Médica

Aplicación web desarrollada en **C# / ASP.NET Web Forms** y **Microsoft SQL Server** bajo una **arquitectura en 3 capas** (`Datos`, `Negocio`, `Vistas`), realizada como Trabajo Práctico Integrador para la Tecnicatura Universitaria en Programación (UTN FRGP).

## Arquitectura y Diseño Técnico

* **Arquitectura en 3 Capas + Entidades:** Separación estricta de responsabilidades entre la interfaz web (`Vistas`), las validaciones y reglas de dominio (`Negocio`), el acceso a base de datos (`Datos`) y los modelos de datos (`Entidades`).
* **Acceso a Datos con ADO.NET:**
  * Modelo desconectado (`SqlDataAdapter` + `DataTable`) para consultas y llenado de controles.
  * Ejecución transaccional (`SqlTransaction` con `Commit` / `Rollback` y verificación explícita de filas afectadas) para operaciones multi-tabla atómicas (`Persona`, `Usuarios`, `Medicos` y `HorariosMedicos`).
* **Seguridad e Integridad de Datos:**
  * Consultas parametrizadas (`SqlCommand`) para prevenir inyección SQL.
  * Control de acceso y navegación por roles mediante variables de `Session` (`administrador` / `medico`).
  * Bajas lógicas (`estado = 0`) para preservar la integridad referencial del historial de turnos y horarios.

## Funcionalidades Principales

### Rol Administrador
* **ABM de Médicos y Pacientes:** Alta, modificación, baja lógica, búsqueda y filtrado combinado (por texto, especialidad, estado y día de atención), con selección en cascada de Provincia/Localidad y asignación de días y franjas horarias (`TimeSpan`).
* **Asignación de Turnos:** Selección guiada por especialidad, médico activo, fecha válida según agenda del profesional y horarios disponibles en tiempo real.
* **Informes Estadísticos:** Reportes filtrados por rango de fechas con cálculo de porcentajes de asistencia (`Presente` / `Ausente`) y distribución de turnos por especialidad.

### Rol Médico
* **Mis Turnos:** Consulta de agenda personal filtrada por el profesional autenticado, con búsqueda por paciente y estado.
* **Atender Turno:** Registro de asistencia (`Presente` / `Ausente`) y observaciones médicas sobre la consulta.

## Capturas de Pantalla

### Inicio de Sesión y Gestión de Médicos (Administrador)
![Pantalla de Login](docs/login.png)
![ABM de Médicos](docs/abmMed1.png)
![ABM de Médicos](docs/abmMed2.png)

### Asignación de Turnos e Informes Estadísticos
![Asignación de Turnos](docs/AsignarTurno.png)
![Informes Estadísticos](docs/informes.png)

## Requisitos Previos

* **Visual Studio 2019 / 2022** con soporte para desarrollo web ASP.NET (.NET Framework 4.7.2).
* **Microsoft SQL Server** (Express o Developer) y **SQL Server Management Studio (SSMS)**.

## Instalación y Puesta en Marcha

### 1. Clonar el repositorio
```bash
git clone [https://github.com/TU_USUARIO/TU_REPOSITORIO.git](https://github.com/TU_USUARIO/TU_REPOSITORIO.git)
```

### 2. Crear y poblar la base de datos
1. Abrí **SQL Server Management Studio (SSMS)** y conectate a tu instancia local (por defecto `localhost\SQLEXPRESS`).
2. Abrí el archivo `Database/script_clinica.sql` ubicado en la carpeta `/Database` del repositorio.
3. Ejecutalo (`F5`): el script crea la base de datos **`ClinicaMedica`**, sus tablas, claves foráneas, restricciones y carga los datos iniciales de prueba.

### 3. Verificar la cadena de conexión
El proyecto apunta por defecto a la instancia local mediante autenticación de Windows (`localhost\SQLEXPRESS`). Si tu instancia de SQL Server tiene otro nombre, actualizá la cadena de conexión en la clase `AccesoDatos.cs` dentro de la capa `Datos`:
```csharp
Data Source=localhost\SQLEXPRESS;Initial Catalog=ClinicaMedica;Integrated Security=True
```

### 4. Ejecutar la aplicación
1. Abrí el archivo de solución (`.sln`) en **Visual Studio**.
2. Establecé el proyecto **`Vistas`** como proyecto de inicio (*Set as Startup Project*) y `Login.aspx` como página inicial.
3. Presioná **`F5`** para compilar y ejecutar en el navegador.

## Usuarios de Prueba

El script inicial incluye cuentas listas para probar ambos perfiles del sistema:

| Rol | Usuario | Contraseña | Acceso |
| :--- | :--- | :--- | :--- |
| **Administrador** | `Luca` | `1234` | ABM de Médicos/Pacientes, Asignación de Turnos e Informes |
| **Administrador** | `Fran` | `4321` | ABM de Médicos/Pacientes, Asignación de Turnos e Informes |
| **Médico** | `Lucamed` | `1234` | Agenda personal (`Mis Turnos`) y registro de atención |
| **Médico** | `amedina` | `1234` | Agenda personal (`Mis Turnos`) y registro de atención |

## Tecnologías Utilizadas

* **Lenguaje:** C# (.NET Framework 4.7.2)
* **Frontend:** ASP.NET Web Forms, HTML5, CSS3
* **Base de Datos:** Microsoft SQL Server, T-SQL, ADO.NET