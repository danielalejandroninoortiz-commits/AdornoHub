# Adorno Hub

Adorno Hub es una aplicación de escritorio para Windows que reúne proyectos, tareas, recordatorios, ideas y apuntes en un único espacio personal. El objetivo a largo plazo es incorporar un asistente de IA capaz de ayudar a organizar ese contenido y realizar acciones locales autorizadas.

Es un proyecto personal de aprendizaje y uso real, desarrollado en C# con WPF y una adopción progresiva del patrón MVVM. El Hub debe ser útil por sí solo, incluso sin conexión ni asistente.

## Estado actual

**En desarrollo.** La sección de Proyectos ya está conectada a la base de datos; las demás funcionalidades se incorporarán de forma incremental.

| Área | Estado |
|---|---|
| Ventana principal | Dos columnas: menú lateral plegable y contenido de la sección activa |
| Navegación | Inicio, Proyectos, Asistente, Configuración y Acerca de mediante MVVM |
| Diseño | Tema oscuro, recursos XAML globales, íconos vectoriales provisionales, botones con plantilla propia y animaciones |
| Proyectos | Creación, listado desde SQLite, orden por fecha de creación descendente, estado y prioridad visibles en español |
| Edición y eliminación | Métodos existentes en el servicio; todavía sin conexión a la interfaz. La actualización de prioridad está pendiente |
| Persistencia | EF Core Code First, SQLite local y migraciones al iniciar |
| Errores de datos | Manejo inicial de errores de arranque, carga y creación de proyectos |
| Asistente | Chat experimental con respuesta fija; sin IA ni historial persistente |
| Inicio, Configuración y Acerca de | Vistas preliminares; Inicio conserva una prueba de comandos y binding |

El menú plegado todavía oculta las opciones de navegación; falta permitir su uso mediante los íconos. El diseño de las tarjetas, formularios y paneles de herramientas continúa en desarrollo.

## Objetivos

- Organizar proyectos, tareas, ideas, recordatorios y apuntes Markdown sin depender de múltiples aplicaciones.
- Practicar desarrollo de escritorio, MVVM, bases de datos, Git y diseño UI/UX.
- Mantener una interfaz coherente, útil y con identidad visual propia.
- Incorporar un asistente como complemento del Hub, con límites explícitos de seguridad.
- Publicar una aplicación de escritorio que se pueda utilizar fuera de Visual Studio.

## Tecnologías

| Tecnología | Uso |
|---|---|
| C# / .NET 10 | Lenguaje y plataforma (`net10.0-windows`) |
| WPF / XAML | Interfaz de escritorio, bindings, estilos y plantillas |
| MVVM | Separación progresiva entre presentación, estado y lógica |
| EF Core 10 | Acceso a datos y migraciones Code First |
| SQLite | Almacenamiento local sin servidor |

JSON para configuración, Python para ciertas funciones del asistente y una interfaz web local son posibilidades futuras, no dependencias actuales.

## Estructura

```text
AdornoHub/
├── Commands/           # Implementaciones de ICommand
├── Converters/         # Conversión de valores para la interfaz
├── Data/               # AdornoDBContext
├── Docs/               # Documentación del proyecto
├── Migrations/         # Migraciones y snapshot de EF Core
├── Models/             # Entidades y enums del dominio
├── Resources/Styles/   # Colors, Typography, Buttons, Input e Icons
├── Services/           # Operaciones de persistencia (ProjectService)
├── ViewModels/         # Estado, comandos y navegación
├── Views/              # UserControls de cada sección
├── App.xaml            # Recursos globales
├── App.xaml.cs         # Arranque y migraciones
├── MainWindow.xaml     # Contenedor principal y DataTemplates
└── AdornoHub.csproj     # Configuración y paquetes
```

## Instalación y ejecución

### Requisitos de desarrollo

- Windows; el entorno objetivo es Windows 11.
- SDK de .NET 10.
- Visual Studio compatible con .NET 10 y la carga de trabajo **Desarrollo de escritorio de .NET** (opcional si se usa la terminal).
- Git para clonar el repositorio.

```powershell
git clone https://github.com/danielalejandroninoortiz-commits/AdornoHub.git
cd AdornoHub
dotnet restore
dotnet run
```

También se puede abrir `AdornoHub.csproj` en Visual Studio y ejecutar con F5.

En el arranque, la aplicación intenta crear o actualizar la base de datos mediante migraciones. El archivo se guarda en `%LocalAppData%\AdornoHub\adornohub.db`. No necesita un servidor MySQL.

## Documentación

| Documento | Contenido |
|---|---|
| [Guía de diseño](Docs/GUIA_DISENO.md) | Paleta, tipografía, componentes, layout y principios de UX |
| [Requisitos](Docs/REQUISITOS.md) | Alcance, requisitos funcionales y no funcionales e historias de usuario |
| [Arquitectura](Docs/ARQUITECTURA.md) | Responsabilidades, MVVM, navegación y flujo de datos |
| [Base de datos](Docs/BASE_DE_DATOS.md) | Esquema actual, migraciones, almacenamiento y modelo previsto |
| [Roadmap](Docs/ROADMAP.md) | Prioridades y etapas propuestas de desarrollo |
| [Convenciones](Docs/CONVENCIONES.md) | Nombres, orden y estilo del código, y mensajes de commit |
| [Errores y excepciones](Docs/EXCEPCIONES.md) | Códigos de error, causas, soluciones y excepciones del código |
| [Bitácora](Docs/BITACORA.md) | Qué se hizo en cada sesión, conceptos aprendidos y problemas resueltos |

## Futuro

Completar primero el Hub: CRUD de proyectos, tareas, apuntes Markdown, ideas, fechas límite, Inicio y configuración. Después, integrar IA, permisos de archivos, operaciones Git controladas, automatizaciones y un avatar interactivo. Las notificaciones de Windows, voz, arranque automático y cliente web local son ampliaciones opcionales.

El código y sus identificadores se escriben en inglés; la documentación y la interfaz de usuario, en español.
