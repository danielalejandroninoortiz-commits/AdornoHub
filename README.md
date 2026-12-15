# Adorno Hub

## Descripción

Adorno Hub es una aplicación de escritorio para Windows que reúne en un solo lugar proyectos, tareas, recordatorios, ideas y apuntes. Más adelante va a incluir un asistente de IA integrado que podrá abrir archivos y crear contenido dentro de la app.

Es un proyecto personal desarrollado en C# con WPF, con una adopción progresiva del patrón MVVM.

## Objetivos del proyecto

- Tener un hub personal para organizar proyectos, tareas, recordatorios, ideas y apuntes sin depender de varias aplicaciones.
- Aprender y practicar desarrollo de escritorio con WPF y .NET.
- Aplicar el patrón MVVM y una separación clara de responsabilidades (Views, ViewModels, Models, Services).
- Practicar el diseño de interfaces con un sistema de estilos consistente (ver [Guía de diseño](Docs/GUIA_DISENO.md)).
- Integrar persistencia de datos con SQLite mediante EF Core (Code First); JSON se evaluará para configuración.
- Integrar un asistente de IA como última etapa del proyecto.

## Funcionalidades actuales

- Ventana principal con tema oscuro y layout de tres columnas: menú de navegación, contenido central y panel lateral derecho.
- Menú lateral izquierdo colapsable.
- Botones de navegación: Inicio, Configuración y Acerca de.
- Recursos visuales centralizados en diccionarios XAML.
- Prototipo de chat del asistente sin IA, con historial en memoria durante la navegación.
- Vista inicial y navegación mediante eventos.
- Base de datos SQLite con EF Core: las migraciones se aplican al iniciar la app y existe el CRUD de proyectos (`ProjectService`), todavía sin conectar a la interfaz.

## Funcionalidades planeadas

- [ ] Gestión de **Proyectos** e **Ideas**.
- [ ] Sección de **Tareas**: crear, editar, completar y eliminar tareas.
- [ ] Sección de **Recordatorios** con fecha y hora.
- [ ] Sección de **Apuntes** en Markdown.
- [ ] Navegación entre secciones con MVVM (`ContentControl` + `DataTemplate`).
- [ ] Comandos (`ICommand`) en lugar de eventos `Click` en el code-behind.
- [ ] Estilos propios para botones y controles (hover, estado activo, animaciones).
- [ ] Persistencia de proyectos, tareas, recordatorios, ideas y apuntes con **SQLite**.
- [ ] Configuración de la app (tema, preferencias) con almacenamiento por decidir (JSON es una opción).
- [ ] Barra de título personalizada.
- [ ] **Asistente de IA** integrado, capaz de gestionar archivos y contenido mediante acciones autorizadas.
- [ ] Automatizaciones locales y herramientas del sistema.
- [ ] Permisos por ubicación, validación de rutas y confirmación de acciones sensibles.
- [ ] Avatar flotante pixel art y voz opcional.

El Hub deberá funcionar sin conexión y sin depender del asistente. Python se evaluará al desarrollar la IA.

## Tecnologías utilizadas

| Tecnología | Uso |
|---|---|
| C# | Lenguaje principal |
| .NET 10.0 | Plataforma |
| WPF | Interfaz de usuario |
| XAML | Definición de Views y estilos |
| MVVM _(en adopción)_ | Patrón de arquitectura |
| EF Core 10 | Persistencia Code First, con migraciones |
| SQLite | Base de datos local, guardada en `%LocalAppData%\AdornoHub` |
| System.Text.Json _(opcional)_ | Archivo de configuración |

## Estructura del proyecto

```
AdornoHub/
├── Views/              # Vistas de cada sección (UserControl)
│   ├── InicioView
│   ├── ConfiguracionView
│   ├── AcercaDeView
│   └── AsistenteView
├── Models/             # Entidades del dominio (Project)
├── Services/           # Operaciones del Hub (ProjectService)
├── Data/               # DbContext de EF Core
├── Migrations/         # Migraciones de EF Core
├── Resources/
│   └── Styles/         # Diccionarios de recursos globales
│       ├── Colors.xaml
│       ├── Typography.xaml
│       ├── Buttons.xaml
│       └── Input.xaml
├── Docs/               # Documentación (guía de diseño)
├── ViewModels/         # (vacía) Un ViewModel por View, más el MainViewModel
├── Commands/           # (vacía) Implementación de ICommand (RelayCommand)
├── App.xaml            # Recursos globales y arranque (migraciones)
└── MainWindow.xaml     # Ventana principal
```

## Instalación y ejecución

### Requisitos

- Windows 10 u 11.
- [SDK de .NET](https://dotnet.microsoft.com/download) compatible con .NET 10 del proyecto.
- Visual Studio compatible con la versión de .NET del proyecto con la carga de trabajo **Desarrollo de escritorio de .NET** (opcional, también se puede ejecutar desde la terminal).

### Pasos

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/danielalejandroninoortiz-commits/AdornoHub.git
   ```
2. Abrir `AdornoHub.csproj` en Visual Studio y ejecutar con **F5**. La base de datos se crea sola la primera vez que se abre la app.

   O desde la terminal, en la carpeta del proyecto:
   ```bash
   dotnet run
   ```

## Estado del desarrollo

🚧 **En desarrollo — etapa inicial.**

Etapa actual: interfaz base refactorizada y preparación de los modelos y la persistencia.

| Etapa | Estado |
|---|---|
| Interfaz base y layout | En progreso |
| Sistema de estilos y guía de diseño | Implementado (base) |
| Navegación con MVVM y comandos | Pendiente |
| Secciones de proyectos, tareas, recordatorios, ideas y apuntes | Pendiente |
| Persistencia con EF Core y SQLite | En progreso |
| Prototipo de chat | Implementado |
| Asistente de IA y automatizaciones | Pendiente |

## Documentación

- [Guía de diseño](Docs/GUIA_DISENO.md): paleta de colores, tipografía, espaciado, componentes y convenciones de nombres de la interfaz.
