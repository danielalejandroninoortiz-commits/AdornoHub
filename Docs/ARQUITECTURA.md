# Arquitectura — Adorno Hub

Documento vivo. Describe la estructura existente a 2026-12-30 y las reglas propuestas para evolucionarla.

## 1. Decisión principal

Aplicación de escritorio WPF en .NET 10, inicialmente monolítica y local, organizada por responsabilidades mediante MVVM (Model–View–ViewModel). No hay necesidad de una API HTTP, servidor MySQL, proceso Python o microservicios para el Hub actual.

```mermaid
flowchart TD
    V[View - XAML] <-->|Binding| VM[ViewModel]
    V -->|ICommand| VM
    VM --> S[Services]
    S --> D[AdornoDBContext]
    D --> DB[(SQLite)]
    S --> M[Models]
    VM --> M
```

## 2. Capas y carpetas

| Carpeta / archivo | Responsabilidad |
|---|---|
| `Views/` | UserControls, composición visual, binding y eventos exclusivamente visuales cuando corresponda. |
| `ViewModels/` | Estado de pantalla, comandos, validación de entrada y coordinación con servicios. `ViewModelBase` implementa `INotifyPropertyChanged`. También contiene tipos de estado de pantalla que no se guardan: `ProjectPanelMode` y `FilterOption<T>`. |
| `Models/` | Entidades y tipos del dominio; hoy `Project`, `ProjectStatus` y `ProjectPriority`. |
| `Services/` | Operaciones de datos y lógica que se reutiliza fuera de la vista. `ProjectService` concentra el CRUD. |
| `Data/` | Configuración y acceso a SQLite mediante `AdornoDBContext`. |
| `Migrations/` | Historial de cambios del esquema generado por EF Core. |
| `Commands/` | Implementaciones de `ICommand`, actualmente `RelayCommand`. |
| `Converters/` | Conversión de datos para presentarlos, por ejemplo estados, prioridades y contador en español. |
| `Resources/Styles/` | Colores, tipografía, plantillas, entradas e íconos reutilizables. |
| `App.xaml(.cs)` | Recursos globales e inicialización de la base de datos. |
| `MainWindow.xaml(.cs)` | Layout, contenedor de contenido y comportamiento visual del menú. |
| `Docs/` | Decisiones y especificaciones del proyecto. |

Regla de dependencia: la vista no debe ejecutar SQL ni coordinar persistencia; el servicio no debe conocer controles WPF. No es necesario eliminar todo el code-behind: una animación o un comportamiento visual local puede quedarse allí.

## 3. Navegación actual

- `MainWindow` asigna un `MainViewModel` a su `DataContext`.
- Los botones ejecutan `NavigateCommand`, un `RelayCommand` que recibe el identificador de sección.
- `MainViewModel.CurrentViewModel` cambia y notifica a la interfaz.
- El `ContentControl` muestra la View correspondiente mediante los `DataTemplate` definidos en `MainWindow.xaml`.
- Actualmente Inicio usa `TestViewModel`; Proyectos, Configuración y Acerca de instancian un ViewModel al navegar. Se conserva una instancia de `AssistantViewModel`, pero el historial del prototipo está en controles de la vista, por lo que esto no garantiza conservarlo.
- El plegado del menú sigue en el code-behind (`ToggleMenu_Click`): cambia el ancho de 220 a 56 DIP, oculta el título y guarda el estado en `MenuDock.Tag`. Los estilos del menú leen ese `Tag` con `DataTrigger`s para ocultar el texto, achicar los márgenes y mostrar un tooltip con el nombre de la sección.

## 4. Ejemplo real: crear un proyecto

```mermaid
sequenceDiagram
    actor U as Usuario
    participant V as ProjectsView
    participant VM as ProjectsViewModel
    participant S as ProjectService
    participant D as AdornoDBContext
    participant DB as SQLite
    U->>V: Nombre y descripcion
    V->>VM: SaveProjectCommand (modo Creating)
    VM->>S: CreateProject(project)
    S->>D: Add y SaveChanges
    D->>DB: INSERT
    alt Guardado correcto
        S-->>VM: Finaliza
        VM-->>V: Inserta al inicio y limpia formulario
    else Error
        S-->>VM: Excepcion
        VM-->>V: ErrorMessage y conserva formulario
    end
```

El servicio obtiene los datos ordenados por `CreatedAt` descendente. El contexto se crea y dispone por operación. Las operaciones actuales son síncronas; no se afirma que ya exista procesamiento asíncrono.

## 5. La sección de Proyectos

### Lista y filtros

- `_allProjects` (`List<Project>`) tiene **todos** los proyectos y nunca se filtra.
- `Projects` (`ObservableCollection<Project>`) es lo que muestra la pantalla. Solo se arma en `ApplyFilter()`, a partir de `_allProjects`.
- Los filtros guardan los valores elegidos en `_selectedStatuses` y `_selectedPriorities`. Una lista vacía significa "Todos". `ApplyFilter()` combina los dos con `&&`.
- Cada píldora de filtro es un `FilterOption<T>` (`Value` en `null` = "Todos", `Label`, `IsSelected`). `UpdateStatusOptions()` y `UpdatePriorityOptions()` sincronizan `IsSelected` con las listas después de cada cambio.
- Regla: cualquier cambio (crear, editar, eliminar) se aplica a `_allProjects` y después se llama a `ApplyFilter()`.

### Panel de la derecha

`PanelMode` (`ProjectPanelMode`) decide qué muestra el panel. Hay un solo modo a la vez:

| Modo | Muestra | Se llega con |
|---|---|---|
| `Tools` | "Nuevo proyecto" y los filtros | Al abrir, al volver, al crear o al eliminar |
| `Creating` | El formulario vacío | "Nuevo proyecto" |
| `Details` | El proyecto elegido (`SelectedProject`) con "Editar" y "Eliminar" | Tocar una tarjeta, o guardar o cancelar una edición |
| `Editing` | El formulario con los datos del proyecto, más estado y prioridad | "Editar" |

Las propiedades calculadas `IsToolsMode`, `IsCreating`, `IsDetailsMode`, `IsEditing` e `IsFormMode` se avisan desde el `set` de `PanelMode` y se usan en el XAML con `BoolToVisibility`. Crear y editar comparten el formulario: `SaveProject` solo decide si llamar a `CreateNewProject` o a `UpdateSelectedProject`.

La confirmación de eliminar es un `bool` aparte (`IsConfirmingDelete`) dentro del modo `Details`. Se apaga cada vez que cambia lo que muestra el panel, para no eliminar un proyecto distinto del que se confirmó.

### Orden al guardar

Primero la base y después la memoria: `DeleteProject` borra en la base y, solo si funcionó, saca el proyecto de `_allProjects`. `Project` no implementa `INotifyPropertyChanged`, así que después de editar, las tarjetas se redibujan con `ApplyFilter()` y el panel de detalle se actualiza con `OnPropertyChanged(nameof(SelectedProject))`.

## 6. Estado y deuda técnica

- La edición modifica `SelectedProject` antes de guardarlo: si guardar falla, la pantalla puede mostrar valores que no están en la base hasta reiniciar.
- Los textos de estado y prioridad están repetidos en los converters y en las opciones de los filtros y del formulario.
- La plantilla de `FilterButtonStyle` es una copia de la de `BaseButtonStyle`, porque el `CornerRadius` de la base está fijo.
- La versión de desarrollo y una versión publicada usarían la misma base de datos.
- Sustituir la prueba de Inicio por un ViewModel con información real.
- Trasladar el estado e historial del chat a modelos y ViewModels, evitando guardar mensajes únicamente como controles WPF.
- Mantener separados el estado de carga fallida y el estado de creación; evitar confundir un error de lectura con una lista vacía válida.
- Incorporar operaciones asíncronas cuando sea necesario y evaluar inyección de dependencias para facilitar pruebas, sin introducir abstracciones sin una necesidad real.

## 7. Evolución prevista

El asistente deberá ser un módulo adicional que use servicios del Hub y un adaptador al proveedor de IA. Las acciones sobre archivos, aplicaciones o repositorios pasarán por una capa de autorización y validación propia, independiente del modelo de IA; no se dará acceso directo a la terminal ni al sistema de archivos.

Si se necesita Python, se definirá una interfaz explícita (contrato de datos, errores, permisos y ciclo de vida) entre procesos antes de añadirlo. El cliente web local, si llega a hacerse, deberá acceder a operaciones compartidas a través de una API con acceso local controlado, no manipular directamente el archivo SQLite desde JavaScript. No forman parte de la arquitectura implementada hoy.

Ver [Requisitos](REQUISITOS.md), [Base de datos](BASE_DE_DATOS.md) y [Roadmap](ROADMAP.md).
