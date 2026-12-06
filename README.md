# EcoCycle – Plataforma web de reciclaje

Plataforma web que conecta a ciudadanos, recolectores y administradores para fomentar el reciclaje: los usuarios donan o solicitan la recogida de sus materiales reciclables, acumulan puntos según el material y su peso, y los canjean por recompensas.

Proyecto académico desarrollado en equipo de **mayo a agosto de 2026**.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?logo=microsoftsqlserver)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap)

---

## Descripción

EcoCycle busca facilitar y motivar el reciclaje. Los usuarios pueden llevar sus materiales a un punto de recolección o pedir que se los recojan en su domicilio; cada entrega aprobada les genera puntos que pueden canjear por recompensas. Los recolectores atienden las solicitudes de recogida y el administrador gestiona usuarios, materiales, tarifas, puntos de recolección y recompensas, además de consultar reportes.

## Roles y funcionalidades

### Usuario
- Registro e inicio de sesión, con validación de contraseña segura.
- **Donación de material** en un punto de recolección, eligiendo el material y el punto de destino.
- **Solicitud de recogida a domicilio** y seguimiento de su estado (pendiente, agendada, completada, cancelada).
- **Mapa interactivo** con la ubicación de los puntos de recolección.
- Consulta de **puntos acumulados** y **canje de recompensas**.
- Historial de donaciones y recogidas.
- **Perfil**: edición de datos, foto de perfil, cambio de contraseña y eliminación de cuenta.
- **Centro de notificaciones** y avisos por correo electrónico.

### Recolector
- Consulta y atención de las solicitudes de recogida a domicilio.

### Administrador
- **Dashboard** con indicadores generales y **reportes con gráficas**.
- Administración de usuarios y asignación de roles.
- Revisión y aprobación o rechazo de donaciones.
- Gestión de recompensas, materiales reciclables, tarifas, empresas recolectoras y puntos de recolección.
- Configuración general del sistema.

## Tecnologías

- **C# / .NET 8** con **Blazor Web App** (renderizado interactivo en servidor)
- **Entity Framework Core 9** con **SQL Server** y migraciones (Code First)
- **MailKit**: envío de correos por SMTP (bienvenida, notificaciones)
- **Leaflet** + **OpenStreetMap**: mapa de puntos de recolección
- **Chart.js**: gráficas en los reportes del administrador
- **Bootstrap 5** y **SweetAlert2**: interfaz y alertas
- Contraseñas almacenadas con hash **PBKDF2 (SHA-256) con salt**
- **Git y GitHub** con ramas por integrante y Pull Requests

## Arquitectura

```
ProyectoEcoCycle.slnx
├── ProyectoEcoCycle.Shared/       # Entidades de dominio y constantes (roles, estados)
│   └── Domain/                    # Usuario, Entrega, SolicitudRecogida, Recompensa, PuntoRecoleccion...
└── ProyectoEcoCycle/              # Aplicación Blazor
    ├── Components/
    │   ├── Data/                  # EcocycleDBContext
    │   ├── Layout/                # Menú lateral y superior
    │   └── Pages/                 # Páginas por rol (usuario, recolector, administrador)
    ├── Contracts/                 # Interfaces de repositorios y servicios
    ├── Repositories/              # Acceso a datos
    ├── Services/                  # Lógica de negocio, sesión, correo y contraseñas
    ├── Models/                    # Modelos de login/registro, cálculo de puntos
    ├── Migrations/                # Migraciones de EF Core
    └── wwwroot/                   # Estilos y scripts (mapa, reportes)
```

Se utilizó el **patrón Repositorio** con una **capa de servicios** e **inyección de dependencias**, separando la interfaz, la lógica de negocio y el acceso a datos.

## Cómo ejecutarlo

**Requisitos**
- Visual Studio 2022 o posterior con la carga de trabajo **ASP.NET y desarrollo web**
- SDK de .NET 8
- SQL Server o SQL Server LocalDB

**Pasos**
1. Clona el repositorio:
   ```bash
   git clone https://github.com/Aldairr07/ProyectoEcoCycle.git
   ```
2. Revisa la cadena de conexión `DefaultConnection` en `appsettings.Development.json` (por defecto usa LocalDB).
3. Crea la base de datos aplicando las migraciones, desde la Consola del Administrador de paquetes:
   ```powershell
   Update-Database
   ```
4. (Opcional) Para el envío de correos, configura tu propia cuenta SMTP con *User Secrets*:
   ```powershell
   dotnet user-secrets set "EmailSettings:Correo" "tu_correo@gmail.com"
   dotnet user-secrets set "EmailSettings:Password" "tu_contraseña_de_aplicación"
   ```
5. Ejecuta el proyecto (`F5`). Al iniciar se crea automáticamente un usuario administrador con los datos de la sección `DefaultAdmin` de la configuración.

## Capturas

| Inicio de sesión | Inicio del usuario |
|---|---|
| ![Inicio de sesión](https://github.com/user-attachments/assets/6532570c-ad5f-4406-a755-04df75426374) | ![Inicio del usuario](https://github.com/user-attachments/assets/defe8b49-0396-4051-9905-b55bce7d03b4) |

| Mapa de puntos de recolección | Recompensas |
|---|---|
| ![Mapa](https://github.com/user-attachments/assets/7074b310-a906-47b4-b378-5b4373eead5d) | ![Recompensas](https://github.com/user-attachments/assets/7d687553-c680-41ac-990c-a1a69e4bc527) |

| Dashboard del administrador | Reportes |
|---|---|
| ![Dashboard](https://github.com/user-attachments/assets/04b85799-bb96-47ae-a941-74f08fda7a35) | ![Reportes](https://github.com/user-attachments/assets/69e4d1f5-6d90-435a-884b-88052cb5be95) |

## Equipo

- **Aldair Roman Barrera**
- **Irving Adair Delgado López**
- **Jesús Alejandro Sarmiento Onofre**

### Mi participación (Aldair)
Participé en todo el proyecto y administré el repositorio (integración de ramas mediante Pull Requests). Entre lo que desarrollé:

- Roles y credenciales de usuario, y la administración de usuarios y roles.
- Mapa interactivo de los puntos de recolección.
- Módulo de perfil: edición, foto de perfil y eliminación de cuenta.
- Centro de notificaciones web y envío de correos electrónicos.
- Validaciones de contraseña y rediseño del inicio de sesión y registro.
- Módulo de recompensas en las vistas de usuario y administrador.
- Selección del punto de recolección en el formulario de donación.
- Reportes con gráficas y mejoras al dashboard del administrador.
- Rediseño de la página de inicio.
