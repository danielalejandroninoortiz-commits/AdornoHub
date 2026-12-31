# Bitácora — Adorno Hub

Registro de lo que se hizo en cada sesión, los conceptos nuevos que aparecieron y los problemas que hubo que resolver. La entrada más reciente va primero.

Para qué sirve: cuando no recuerdes cómo se hacía algo, busca el concepto en el índice, ve a su día y abre el archivo donde ya lo usaste.

Los primeros pasos con WPF (antes del 9 de diciembre, con GPT) no están registrados acá.

---

## Índice de conceptos

| Concepto | Para qué sirve | Día | Dónde está en el proyecto |
|---|---|---|---|
| `Style`, `Setter`, `BasedOn` | No repetir propiedades visuales | 09-dic | `Resources/Styles/*.xaml` |
| `ResourceDictionary` y `MergedDictionaries` | Separar estilos en archivos y cargarlos en toda la app | 09-dic | `App.xaml` |
| `StaticResource` | Usar un recurso por su `x:Key` | 09-dic | En casi todos los `.xaml` |
| Contraste de color (4.5:1) | Que el texto se lea | 10-dic | `Docs/GUIA_DISENO.md` |
| EF Core, `DbContext`, migraciones | Guardar datos en SQLite con clases de C# | 12-dic | `Data/AdornoDBContext.cs`, `Migrations/` |
| `override OnStartup` | Ejecutar algo al arrancar la app | 12-dic | `App.xaml.cs` |
| Dependencia transitiva | Un paquete que llega porque otro lo pide | 12-dic | `AdornoHub.csproj` (SQLitePCLRaw) |
| `e.Handled` y `Keyboard.Modifiers` | Controlar teclas (Enter y Shift+Enter) | 12-dic | `Views/AssistantView.xaml.cs` |
| Extraer método | No repetir lógica en dos lugares | 12-dic | `SendMessage` en `AssistantView.xaml.cs` |
| Guard clause | Validar al principio y salir | 12-dic | `SendMessage`, `Project.Name` |
| Ramas y pull requests | Trabajar cada cambio por separado | 12-dic | GitHub |
| `ICommand` y `RelayCommand` | Botones que ejecutan métodos del ViewModel | 14-dic / 15-dic | `Commands/RelayCommand.cs` |
| Delegados (`Action`, `Func`) | Guardar un método en una variable | 14-dic | `Commands/RelayCommand.cs` |
| Evento con `add`/`remove` | Pasar suscripciones a otro evento | 15-dic | `CanExecuteChanged` en `RelayCommand.cs` |
| `?.` y `??` | Llamar solo si no es `null` y valor por si es `null` | 15-dic | `CanExecute` en `RelayCommand.cs` |
| Parámetro con valor por defecto (`= null`) | Poder omitir un argumento | 15-dic | Constructor de `RelayCommand` |
| `INotifyPropertyChanged` | Avisar a la pantalla que una propiedad cambió | 15-dic | `ViewModels/ViewModelBase.cs` |
| `DataContext` y su herencia | De dónde leen los bindings | 15-dic | `MainWindow.xaml.cs` |
| Navegación con `DataTemplate` + `DataType` | Mostrar la View de cada ViewModel | 15-dic | `MainWindow.xaml` (`Window.Resources`) |
| Pattern matching (`is string name`) | Comprobar el tipo y convertir en una línea | 15-dic | `Navigate` en `MainViewModel.cs` |
| Fail fast | Fallar de inmediato ante un error de programación | 15-dic | `default` del `switch` en `MainViewModel.cs` |
| `ImplicitUsings` | `using` que ya vienen incluidos | 15-dic | `AdornoHub.csproj` |
| `ControlTemplate` y `TemplateBinding` | Redibujar un control desde cero | 16-dic | `BaseButtonStyle` en `Buttons.xaml` |
| `ControlTemplate.Triggers` | Estados visuales (hover, presionado, deshabilitado) | 16-dic | `Buttons.xaml` |
| `Storyboard`, `ColorAnimation` | Animar un cambio de color | 16-dic | Hover en `Buttons.xaml` |
| Recursos de tipo `Color` | Lo que se anima es un `Color`, no un `Brush` | 16-dic | `Colors.xaml` |
| `ScaleTransform`, `RenderTransformOrigin` | Achicar algo desde su centro | 16-dic | Presionado en `Buttons.xaml` |
| `RadioButton` y `GroupName` | Un solo elemento activo a la vez | 17-dic | Menú en `MainWindow.xaml` |
| `ButtonBase` como `TargetType` | Un estilo base para `Button` y `RadioButton` | 17-dic | `BaseButtonStyle` |
| `Style.Triggers` | Cambiar propiedades del control según su estado | 17-dic | `MenuButtonStyle` |
| `Add-Migration` | Cambiar la tabla cuando cambia el Model | 17-dic | `Migrations/..._AddPriorityToProject.cs` |
| Números explícitos en enums | Que reordenar el enum no cambie los datos | 17-dic | `Models/ProjectStatus.cs`, `ProjectPriority.cs` |
| `ObservableCollection` | Una lista que avisa a la pantalla | 18-dic | `Projects` en `ProjectsViewModel.cs` |
| `ItemsControl`, `ItemTemplate`, `ItemsPanel` | Dibujar cada elemento de una lista | 18-dic | `ProjectsView.xaml` |
| `typeof()` en SQLite | Ver cómo está guardado un valor | 18-dic | DB Browser, Ejecutar SQL |
| `UpdateSourceTrigger=PropertyChanged` | Actualizar la propiedad con cada tecla | 19-dic | Formulario en `ProjectsView.xaml` |
| Filas de `Grid` (`Auto` y `*`) | Que un `ScrollViewer` sepa cuánto mide | 19-dic | `ProjectsView.xaml` |
| `OverrideMetadata` de `Language` | Fechas y números en español | 19-dic | `OnStartup` en `App.xaml.cs` |
| Formatos de fecha (`d MMM`) | Mostrar una fecha a tu gusto | 19-dic | Tarjeta en `ProjectsView.xaml` |
| `ToLocalTime`, `[NotMapped]` | Mostrar la hora local sin cambiar la base | 19-dic | `CreatedAtLocal` en `Models/Project.cs` |
| `IValueConverter` | Transformar un valor antes de mostrarlo | 19-dic | `Converters/` |
| Expresión switch y patrones relacionales | `switch` corto que devuelve un valor | 19-dic | `Converters/ProjectCountToTextConverter.cs` |
| `try`/`catch` | Que un error no cierre la app | 19-dic / 20-dic | `App.xaml.cs`, `ProjectsViewModel.cs` |
| `BooleanToVisibilityConverter` | Mostrar u ocultar según un `bool` | 20-dic | `App.xaml`, aviso de error |
| Principios de UX | Decidir con argumentos y no por gusto | 20-dic | `Docs/GUIA_DISENO.md`, sección 8 |
| `Geometry` y `Viewbox` + `Canvas` | Íconos vectoriales del mismo tamaño | 20-dic | `Resources/Styles/Icons.xaml` |
| `DockPanel` | Pegar elementos a un borde | 20-dic | Menú en `MainWindow.xaml` |
| `Tag` | Guardar un dato libre en un elemento | 20-dic | Íconos del menú, barritas de prioridad |
| `RelativeSource` (`AncestorType`, `TemplatedParent`) | Leer de otro elemento en vez del `DataContext` | 20-dic | `Buttons.xaml`, tarjetas |
| `ContentTemplate` y `{Binding}` | Plantilla solo para el contenido de un control | 20-dic | `IconButtonContentTemplate` en `Buttons.xaml` |
| Transparencia en hex (`#00RRGGBB`) | Un transparente que no anime por blanco | 20-dic | `GhostColor` en `Colors.xaml` |
| `OpacityMask` y `LinearGradientBrush` | Desvanecer el borde de un área | 22-dic | `ScrollViewer` de `ProjectsView.xaml` |
| Operador ternario (`? :`) | Un `if` corto que elige entre dos valores | 22-dic | `InverseBoolToVisibilityConverter.cs` |
| Sintaxis de elemento de propiedad | Escribir un estilo adentro de un elemento | 22-dic | Pastilla y barritas en `ProjectsView.xaml` |
| `DataTrigger` con `x:Static` | Comparar con un valor de enum | 22-dic | Pastilla de estado |
| `Rectangle` | Dibujar formas simples | 22-dic | Barritas de prioridad |
| `Setter` con un binding como valor | Que un trigger asigne algo enlazado | 22-dic | Barritas 2 y 3 |
| LINQ (`Where`, `OrderBy`) | Filtrar y ordenar listas | 22-dic | `GetAllProjects` en `Services/ProjectService.cs` |
| `IEnumerable<T>` y `string.Join` | Recorrer cualquier lista y juntar texto | 22-dic / 24-dic | Reto de consola |
| Extraer un método con parámetros | No repetir un bloque que solo cambia en un dato | 24-dic | Reto de consola (`Mostrar`) |
| Genéricos (`<T>`) | Un método que sirve para cualquier tipo | 24-dic | Reto de consola (`Mostrar<T>`) |
| Reutilizar una consulta LINQ | Encadenar sobre un resultado que ya existe | 24-dic | Reto de consola (`pares.OrderByDescending`) |
| Dos listas: completa y visible | Filtrar sin perder datos | 25-dic | `_allProjects` y `Projects` en `ProjectsViewModel.cs` |
| `ProjectStatus?` (enum que acepta `null`) | `null` = sin filtro | 25-dic | `FilterOption<T>.Value` |
| `CommandParameter` con `x:Static` | Pasarle un valor de enum a un comando | 25-dic | Filtros (antes del `ItemsControl`) |
| `is` y `as` | Comprobar o convertir un tipo | 25-dic | `ToggleStatusFilter` |
| `WrapPanel` | Elementos en fila que bajan de renglón | 25-dic | Píldoras en `ProjectsView.xaml` |
| Reemplazar la plantilla en un estilo derivado | Cambiar algo fijo de la plantilla base | 25-dic | `FilterButtonStyle` en `Buttons.xaml` |
| `Contains` y el `bool` de `Remove` | Preguntar si algo está en una lista | 25-dic | `ToggleStatusFilter` |
| Constructor con parámetros | Asignar propiedades de solo `get` | 25-dic | `ViewModels/FilterOption.cs` |
| Clase por opción de pantalla | Que cada píldora tenga su `IsSelected` | 25-dic | `ViewModels/FilterOption.cs` |
| Comando del ViewModel desde un `ItemTemplate` | Subir con `RelativeSource` al `DataContext` del `ItemsControl` | 25-dic | Píldoras en `ProjectsView.xaml` |
| `ToggleButton` | Marcar y desmarcar sin grupo | 25-dic | `FilterButtonStyle` |
| Clase genérica con `where T : struct` | Una clase para varios tipos, con `T?` | 25-dic | `ViewModels/FilterOption.cs` |
| `&&` con paréntesis | Combinar dos filtros | 25-dic | `ApplyFilter` |
| `Tag` escrito desde el code-behind | Que la plantilla sepa si el menú está plegado | 25-dic | `MenuDock` en `MainWindow.xaml`, `Buttons.xaml` |
| `RelativeSource Self` y `ToolTip` | Usar una propiedad del mismo elemento | 25-dic | `MenuButtonStyle` |
| Botón cuyo contenido es una tarjeta | Que algo grande se pueda tocar | 29-dic | `CardButtonStyle` en `Buttons.xaml` |
| `CommandParameter="{Binding}"` | Pasarle al comando el elemento entero | 29-dic | Tarjetas en `ProjectsView.xaml` |
| Enum para el modo de la pantalla | Un solo modo a la vez, sin combinaciones imposibles | 29-dic | `ViewModels/ProjectPanelMode.cs` |
| Binding a una propiedad de otro objeto (`SelectedProject.Name`) | Mostrar los datos del elemento elegido | 29-dic | Panel de detalle en `ProjectsView.xaml` |
| `%d` en un formato de fecha | Que una `d` sola sea el día y no la fecha corta | 29-dic | Fecha de las tarjetas y del panel |
| Un formulario para dos modos | Crear y editar con los mismos campos | 30-dic | `FormTitle`, `FormSubmitText`, `SaveProject` |
| Objeto que no avisa cuando cambia | Avisar a mano con `OnPropertyChanged` desde afuera del `set` | 30-dic | `UpdateSelectedProject` |
| `RadioButton` con un estilo de `ToggleButton` | Elegir uno solo con el mismo aspecto | 30-dic | Estado y prioridad en el formulario |
| Confirmación dentro del panel | Evitar borrar por error sin bloquear la app | 30-dic | `IsConfirmingDelete` |
| Orden: primero la base, después la memoria | Que la pantalla no muestre algo que no se guardó | 30-dic | `UpdateSelectedProject`, `DeleteProject` |

---

## 2026-12-30 — Editar y eliminar: CRUD completo

### Qué se hizo
- **Editar:** el botón "Editar" abre el mismo formulario de crear, con los datos cargados; "Cancelar" vuelve al proyecto o a las herramientas según el modo. Se guardan el nombre, la descripción, el estado y la prioridad.
- **Eliminar:** botón "Eliminar" en rojo y sin fondo, confirmación dentro del panel, y borrado en la base y en la lista.
- **Con esto, los proyectos tienen el CRUD completo.** En el roadmap quedan marcadas la eliminación, el formulario y la prueba del CRUD.
- **La IA de Visual Studio** generó dos veces código sin revisar: una versión del guardado con conceptos nuevos que no conocías (PR #29), y el estado de la edición en el orden equivocado y sin la prioridad (PR #30).

### Conceptos nuevos
- **Un formulario para dos modos:** el valor `Editing` en el enum, `IsFormMode`, y textos que dependen del modo (`FormTitle`, `FormSubmitText`).
- **`SaveProject` solo decide**, y `CreateNewProject` y `UpdateSelectedProject` hacen cada caso.
- **`Project` no avisa cuando cambia**, porque no hereda de `ViewModelBase`. Las tarjetas se actualizan con `ApplyFilter()`, y el detalle avisando a mano con `OnPropertyChanged(nameof(SelectedProject))`, porque el `set` no avisa si el objeto es el mismo.
- **Un estilo de `ToggleButton` sirve para un `RadioButton`**, porque hereda de él. Con `GroupName`, se elige uno solo, sin comandos.
- **Confirmación en el panel** en vez de un `MessageBox`: no bloquea la app, y en MVVM el ViewModel no abre ventanas.
- **Apagar la confirmación cada vez que cambia el panel**, para no borrar el proyecto equivocado.
- **Primero la base, después la memoria.**
- **Llamar a un método dentro de un `if`** lo ejecuta: no hace falta llamarlo antes.
- **Los conceptos que usó la IA** (para reconocerlos): `is { } variable`, `FindIndex` y reemplazar un elemento por su posición.

### Problemas y cómo se resolvieron
- **El estado se copiaba después de `UpdateProject`:** la base guardaba el valor viejo, y al reiniciar volvía. Además faltaba la prioridad. (PR #30)
- **`DeleteProject` se llamaba dos veces:** la primera borraba, la segunda no lo encontraba, y aparecía "No se encontró" sin que la tarjeta desapareciera.
- **Lección:** el código de una IA puede compilar y estar mal. Antes del commit, revisar en Cambios de Git qué archivos tocó.

### Pendiente / para mejorar
- El hover de las tarjetas.
- El estado vacío de la lista.
- La fecha objetivo en el formulario (`DatePicker`).
- Búsqueda y orden.
- Publicar la app con su ícono, para abrirla sin Visual Studio (criterio de cierre de la Etapa 2 y RNF-10).
- Separar la base de desarrollo de la real: hoy F5 y la versión publicada usarían la misma.
- El título "Descripción" se muestra aunque no haya descripción.

PRs: #29, #30, #31

---

## 2026-12-29 — Etapa 2: tarjetas que se pueden tocar y panel de detalle

### Qué se hizo
- **Comienzo de la Etapa 2.**
- **Decisión de diseño:** para editar y eliminar, tocar la tarjeta muestra el proyecto en el panel de la derecha, en vez del menú ⋯ del mockup. Es un clic en vez de dos, y aprovecha la Propuesta C.
- **`UpdateProject` guarda la prioridad** (el bug que había encontrado GPT).
- **Tarjetas como botones** (`CardButtonStyle`), con `SelectProjectCommand` y `SelectedProject`.
- **Panel con modos:** `ProjectPanelMode` (`Tools`, `Creating`, `Details`) reemplaza a `IsCreating` como `bool`.
- **Panel de detalle** con el nombre, la descripción, el estado, la prioridad y la fecha, dentro de un `ScrollViewer`, y el botón "Volver".
- **Nueva forma de trabajar:** lo repetitivo que ya sabes hacer (archivos que copian a otros, propiedades del mismo patrón) lo hace Claude; los conceptos nuevos y las decisiones, tú.

### Conceptos nuevos
- **El `Content` de un botón puede ser cualquier cosa**, también una tarjeta entera. La plantilla dibuja el fondo y el `ContentPresenter` deja el hueco.
- **`HorizontalContentAlignment="Stretch"`** para que el contenido ocupe todo el ancho del botón.
- **`CommandParameter="{Binding}"`:** sin ruta, es el `DataContext` entero, o sea, el proyecto de la tarjeta.
- **Un enum para el estado de la pantalla:** un solo modo a la vez. No lleva números, porque no se guarda.
- **Propiedades calculadas por modo** (`IsToolsMode`, `IsCreating`, `IsDetailsMode`), avisadas desde el `set` de `PanelMode`, como `HasError`.
- **Binding con punto** (`SelectedProject.Name`): cuando cambia `SelectedProject`, se actualizan todos.
- **`{0:%d}`** (lo resolviste tú): una `d` sola es el formato de fecha corta; con `%` adelante es solo el día.

### Problemas y cómo se resolvieron
- **Si el panel de herramientas usara `IsCreating` invertido**, se vería también en el modo de detalle. Por eso pasa a `IsToolsMode`.

### Pendiente / para mejorar
- Paso 3 de editar: abrir el formulario con los datos, guardar los cambios y poder cambiar el estado y la prioridad.
- Eliminar con confirmación.
- El hover de las tarjetas.
- El título "Descripción" se muestra aunque el proyecto no tenga descripción.
- `InverseBoolToVisibility` quedó sin usar.
- Anotar en la guía de diseño la decisión de tocar la tarjeta en vez del menú ⋯.

PRs: #28

---

## 2026-12-25 — Filtros por estado y prioridad, menú plegado y errores

### Qué se hizo
- **Filtros en Proyectos:** dos listas (`_allProjects` y `Projects`) y `ApplyFilter()`; filtro por estado y por prioridad, con varios valores a la vez y combinados entre sí.
- **Píldoras de filtro:** `WrapPanel`, plantilla propia con esquinas redondas, fondo `PillBrush`, borde violeta en la marcada. Se dibujan desde `StatusOptions` y `PriorityOptions` con un `ItemsControl`.
- **Reglas de "Todos":** tocar un valor desmarca "Todos"; tocar "Todos" desmarca el resto; si se desmarca el último valor, "Todos" vuelve sola.
- **Tarjetas que se estiraban** con pocos proyectos: `VerticalAlignment="Top"` en el `UniformGrid`.
- **Menú plegado con íconos:** se ocultan solo los textos, los íconos entran en 56 de ancho y tienen tooltip con el nombre. Etapa 1 del roadmap: navegación por íconos terminada.
- **`Docs/EXCEPCIONES.md`**, con el formato de códigos que definiste (`XY-NN`) y los dos primeros: SD-01 y SD-02.

### Conceptos nuevos
- **Dos listas:** la completa no se filtra nunca; la visible se vuelve a armar desde la completa. Es lo mismo que `numeros` y `pares` en el reto.
- **`List` en vez de `ObservableCollection`** cuando la pantalla no lee la lista.
- **`ProjectStatus?`:** un enum que puede ser `null`. Acá, `null` significa "sin filtro".
- **`OnPropertyChanged` no ejecuta métodos:** solo avisa que cambió una propiedad. El `set` tiene que llamar a `ApplyFilter()` aparte.
- **`as`** (lo encontraste tú): convierte o devuelve `null`, nunca falla. Necesita el `?` para tipos como los enums.
- **`WrapPanel`:** como un `StackPanel` horizontal que baja de renglón.
- **Reemplazar la plantilla en un estilo derivado:** se reemplaza entera, y con ella sus triggers.
- **`Contains`**, y el `bool` que devuelve `Remove` (también lo usaste por tu cuenta).
- **Constructor con parámetros** para propiedades de solo `get`.
- **Una clase para cada opción de la pantalla** (`FilterOption`), como `Project` para cada tarjeta, pero sin guardarse en la base.
- **Llegar al comando desde un `ItemTemplate`:** `DataContext.ToggleStatusFilterCommand` con `RelativeSource AncestorType=ItemsControl`.
- **`ToggleButton`:** la base de `RadioButton` y `CheckBox`, sin grupo.
- **Clase genérica `FilterOption<T>`** con `where T : struct`, para que `T?` acepte `null`.
- **`&&` con paréntesis:** `&&` se evalúa antes que `||`.
- **El code-behind deja una marca en un `Tag`** (`MenuDock.Tag`) y el XAML la lee con un `DataTrigger`.
- **Los triggers se heredan con `BasedOn`**, y le ganan a los `Setter` normales.
- **`RelativeSource Self`**, para que el tooltip use el `Content` del mismo botón.
- **Códigos de error:** identifican la causa, no el lugar.

### Problemas y cómo se resolvieron
- **`OnPropertyChanged(nameof(ApplyFilter))`:** se mezclaron dos líneas en una, y el filtro no se aplicaba. Lo sospechaste tú: el problema estaba en el `set`.
- **"Estado" encima del botón:** el `StackPanel` del filtro estaba suelto en el `Grid`, en la misma celda.
- **Texto pegado arriba en las píldoras:** faltaba `VerticalContentAlignment="Center"`.
- **Solo se marcaba una píldora con dos estados elegidos:** los `RadioButton` con grupo le ganaban al ViewModel. Se resolvió con `ToggleButton`.
- **`Value` "no es accesible":** la propiedad seguía llamándose `Status`. El color verde de Visual Studio daba la pista.
- **`UpdateStatusOption()` no se llamaba**, y la opción de `Archived` decía "Cancelado" (PR #26).
- **Íconos cortados en el menú plegado:** con 12 de margen y 12 de padding, al ícono le quedaban 4 píxeles.

### Pendiente / para mejorar
- Mostrar el código de error en los mensajes.
- Limpiar `ErrorMessage` al cancelar el formulario.
- La plantilla de `FilterButtonStyle` es una copia de la base.
- Los textos de estado están repetidos en las opciones y en el converter.
- Elegir la fuente y un logo provisorio para la guía de diseño.
- La barra de scroll sigue con el estilo de Windows.

PRs: #26, #27

---

## 2026-12-24 — Mini reto: reutilizar código

### Qué se hizo
- **Reto de LINQ refactorizado:** los cuatro bloques con su propio `foreach` pasaron a ser cuatro llamadas a un solo método, `Mostrar(titulo, elementos)`.
- **El `foreach` se cambió por `string.Join`**, y la lista sale en una sola línea, sin la coma sobrante del final.
- Sesión corta por Nochebuena. El paso 2 de los filtros queda para la próxima.

### Conceptos nuevos
- **Extraer un método con parámetros:** si un bloque se repite y solo cambia un dato, ese dato pasa a ser un parámetro.
- **`IEnumerable<T>` como tipo de parámetro:** acepta el resultado de `Where`/`OrderBy` y también una `List`, sin `.ToList()`.
- **Genéricos (`<T>`):** `Mostrar<T>` sirve para cualquier tipo; el compilador reemplaza la `T` por el tipo que se le pasa. Es lo mismo que el `<int>` de `List<int>`. (Lo buscaste por tu cuenta.)
- **`string.Join(", ", lista)`:** junta los elementos en un texto, con el separador solo entre ellos.
- **Reutilizar una consulta:** `pares.OrderByDescending(n => n)` en vez de volver a escribir el `Where`. Si cambia la condición, se cambia en un solo lugar.
- **Método con `=>`**: un método de una sola línea se puede escribir como `CreatedAtLocal`.

### Problemas y cómo se resolvieron
- **Nombres que mentían:** "Pares ordenados" usaba solo `Where`, que filtra pero no ordena, y `menorMayorPar` ordenaba de mayor a menor. Lección: un nombre que dice algo distinto de lo que hace el código es de los errores más difíciles de encontrar.
- **Parámetros en PascalCase** (`Titulo`): en C# los parámetros van en camelCase.
- **El autocompletado de Visual Studio no funciona.** Pendiente revisar si IntelliSense está desactivado.

### Pendiente / para mejorar
- Separador `", "` con espacio, y las líneas vacías entre la clase y los métodos.
- Filtros, paso 2: `_allProjects` y `ApplyFilter()`.

PRs: —

---

## 2026-12-22 — Panel de Proyectos, tarjetas y LINQ

### Qué se hizo
- **Propuesta C en Proyectos, pieza 1:** `ProjectsView` pasa a tener dos columnas, el contenido y un panel de 280 a la derecha. El formulario se mueve al panel.
- **Degradado al final de la lista:** las tarjetas que quedan cortadas abajo ahora se desvanecen en vez de cortarse de golpe.
- **Pieza 2, el panel con dos modos:** el panel muestra el botón "Nuevo proyecto" o el formulario, según `IsCreating`. Comandos nuevos: `StartCreateCommand` y `CancelCreateCommand`. Al crear con éxito, el panel vuelve al botón; si falla, el formulario se queda abierto.
- **Pieza 3, las tarjetas nuevas:** pastilla de estado con su color, tres barritas de prioridad que se encienden según la prioridad, y la fila de abajo con pastilla, barritas y fecha.
- **Se dejó el hover de las tarjetas para después**, porque hoy las tarjetas no hacen nada al hacer clic.
- **Documentos:** `CONVENCIONES.md` con las reglas de nombres y estilo, y un apartado "Cómo explicar" en `AGENTS.md`.
- **Reto de LINQ en consola.**

### Conceptos nuevos
- **`OpacityMask`**: un brush cuya **transparencia** decide qué tan visible es cada parte de un elemento. Con un `LinearGradientBrush` que va de `Black` (visible) a `Transparent`, el borde de abajo se desvanece. En una máscara el color no importa, solo la transparencia.
  Dónde está: `ScrollViewer` de `Views/ProjectsView.xaml`.
- **Converter inverso y el enum `Visibility`**: `Visibility` tiene tres valores (`Visible`, `Hidden`, `Collapsed`). `InverseBoolToVisibilityConverter` hace lo contrario que el de WPF: `true` → oculto.
  Dónde está: `Converters/InverseBoolToVisibilityConverter.cs`.
- **Operador ternario**: `condición ? siEsTrue : siEsFalse`. Es un `if` corto que elige un valor.
- **Dos elementos en la misma celda de un `Grid`**: se dibujan uno encima del otro. Con `Visibility` se muestra solo uno. Así funciona el panel con sus dos modos.
- **Sintaxis de elemento de propiedad** (`<TextBlock.Style>`): cuando un valor no cabe en un atributo, se escribe como elemento hijo. Es lo mismo que `<Border.Background>`.
- **`DataTrigger` sobre un enum con `x:Static`**: `Value="{x:Static models:ProjectStatus.InProgress}"`. Mejor que escribir el texto `"InProgress"`, porque si el nombre está mal, el compilador avisa. El enum tiene que ser `public`.
  Dónde está: pastilla de estado en `ProjectsView.xaml`.
- **`Rectangle`**: dibuja un rectángulo con `Width`, `Height`, `Fill` y `RadiusX`/`RadiusY`.
- **El color en el `Tag` del contenedor**: el `StackPanel` de las barritas decide su color con `DataTrigger`s y lo guarda en su `Tag`; las barritas y la palabra lo leen con `RelativeSource`. Así el color se decide una sola vez.
- **Un atributo le gana a cualquier trigger**: por eso, para que un trigger cambie el `Fill`, el `Fill` tiene que ir en un `Setter` del estilo y no como atributo.
- **`Setter` con un binding como valor**: el `Value` de un `Setter` puede ser un `{Binding ...}`, no solo un recurso.
- **Columnas `Auto` y `*`**: `Auto` mide lo que su contenido; `*` toma lo que sobra. Con `Auto, Auto, *`, la fecha queda pegada a la derecha.
- **LINQ**: métodos para consultar listas. `Where` filtra, `OrderBy`/`OrderByDescending` ordenan, se pueden encadenar, y **no cambian la lista original**. Hay dos sintaxis (métodos y consulta); en el proyecto se usa la de métodos.
- **`IEnumerable<T>`**: "algo que se puede recorrer con `foreach`". Es lo que devuelve LINQ, y lo cumplen también las `List`.
- **`string.Join(", ", lista)`**: junta los elementos en un texto con un separador, sin la coma sobrante al final.

### Problemas y cómo se resolvieron
- **El panel medía 200 en vez de 280**, había quedado un `Border` vacío del formulario viejo detrás de las tarjetas, y los botones del formulario estaban uno debajo del otro. Se arregló en el PR #20.
- **Las tarjetas 7 y 8 se veían cortadas.** Es lo normal en una lista con scroll, y sirve para avisar que hay más abajo; se mejoró con el degradado.
- **Hover de las tarjetas:** se pospuso. Un hover dice "esto se puede tocar" (principio 6), y hoy las tarjetas no hacen nada.
- **En los triggers se mezclaban `x:Static` y texto**, y `ProjectPriority` era `internal`. Se unificó con `x:Static` y el enum quedó `public` (PR #23).

### Pendiente / para mejorar
- Paso 2 de los filtros: `_allProjects` y `ApplyFilter()`.
- Mini reto: dejar el reto de LINQ sin los cuatro `foreach` repetidos (con un método y `string.Join`).
- Al cancelar el formulario, limpiar también `ErrorMessage`.
- `Istrue` → `isTrue` en el converter inverso.

PRs: #20, #21, #22, #23

---

## 2026-12-21 — Contexto para agentes

### Qué se hizo
- Se agregaron `AGENTS.md` y `CLAUDE.md` (hechos con GPT), con la visión del proyecto, las convenciones, las restricciones sobre el arte y los límites del asistente.
- Día de descanso del código.

### Para recordar
- Regla de `AGENTS.md`: si se encuentra un error fuera de lo pedido, **se señala y no se arregla** sin que lo pidas.

PRs: #19

---

## 2026-12-20 — Errores, principios de UX y la nueva estructura

### Qué se hizo
- **Errores, pieza 2:** si cargar los proyectos falla, la sección muestra un aviso en vez de cerrar la app.
- **Errores, pieza 3:** si crear falla, se muestra el aviso y el formulario conserva lo escrito. Los proyectos nuevos aparecen **primero** (`Insert(0, ...)` y `OrderByDescending` en el servicio).
- **Los 10 principios de UX** y la crítica de la app pantalla por pantalla.
- **Mockup de estructura:** la versión actual, la Propuesta A (panel derecho según la sección) y la B (formulario solo cuando se pide). Después, la **Propuesta C, que fue idea tuya:** cada sección trae su panel de herramientas. Se eligió la C.
- **Guía de diseño actualizada** con la estructura C.
- **Íconos genéricos provisionales** (casa, carpeta, chat, engranaje, i, flecha, + y ⋯).
- **`MainWindow` pasa a dos columnas:** se elimina el panel derecho fijo y el Asistente pasa al menú. Configuración y Acerca de quedan abajo.
- **Íconos en el menú**, el ícono violeta en la sección activa (eso lo agregaste por tu cuenta), el encabezado "Adorno Hub" y los botones secundarios sin fondo.
- **Documentación de GPT:** README, requisitos, arquitectura, base de datos y roadmap.

### Conceptos nuevos
- **`BooleanToVisibilityConverter`**: converter que ya trae WPF. Se registra sin prefijo en `App.xaml`.
- **Propiedad que depende de otra** (`HasError` depende de `ErrorMessage`): en el `set` de `ErrorMessage` hay que avisar también de `HasError`.
- **Principios de UX:** jerarquía, proximidad, alineación, consistencia, respuesta, que se note qué se puede tocar, prevenir errores, mostrar solo lo necesario, diseñar todos los estados, y contraste.
  Dónde está: `Docs/GUIA_DISENO.md`, sección 8.
- **`Geometry` en un recurso, dentro de `Viewbox` + `Canvas` de 24×24**: si se estira el `Path` directamente, cada ícono se agranda según su propio contorno y quedan de tamaños distintos. El `Canvas` mantiene la misma cuadrícula para todos.
  Dónde está: `Resources/Styles/Icons.xaml`, menú de `MainWindow.xaml`.
- **`DockPanel`**: pega los hijos a un borde con `DockPanel.Dock`. El orden en el XAML importa.
- **`Tag`**: espacio libre de cualquier elemento para guardar un dato. Ahí va el ícono de cada botón.
- **`RelativeSource`**: un binding que lee de **otro elemento** en vez del `DataContext`.
  - `AncestorType=RadioButton`: sube hasta encontrar un elemento de ese tipo.
  - `TemplatedParent`: dentro de una plantilla, el control dueño de la plantilla.
  Dónde está: `Buttons.xaml`.
- **`ContentTemplate`**: una plantilla solo para el **contenido** de un control, no para el control entero. Adentro, `{Binding}` solo significa "el `DataContext` completo" (el texto del botón).
- **El texto hereda `Foreground`, un `Path` no.** Por eso el `Stroke` del ícono se enlaza al `Foreground` del botón.
- **La animación de color mezcla cada canal por separado, incluida la transparencia.** `Transparent` es blanco con alfa 0, así que el hover pasaba por un gris blanquecino. Solución: `GhostColor` = el color del hover con alfa `00` (`#00383850`).
- **Un elemento sin `Grid.Row` va a la fila 0.**

### Problemas y cómo se resolvieron
- **El aviso de error estaba encima del título:** no tenía `Grid.Row`, y la `Visibility` estaba en el `TextBlock` en vez del `Border` (PR #13).
- **Un chequeo de `null` que no podía pasar:** `ToList()` nunca devuelve `null`. Lección: las excepciones son para avisar a quien te llamó, no para atraparlas tres líneas abajo.
- **La flecha giraba desplazada:** un `Path` dentro de un `Canvas` mide lo que mide su dibujo, no 24×24. Ahora gira el `Viewbox`.
- **Íconos cortados en Configuración y Acerca de:** 36 de alto con 12 de padding dejaba 12 para un ícono de 16. Ahora el padding es 10 (PR #18). Ese arreglo se perdió en el primer merge porque se subió después; hubo que volver a aplicarlo.
- **La documentación de GPT encontró un bug real:** `UpdateProject` no copia la `Priority`.

### Pendiente / para mejorar
- El menú plegado: mostrar solo los íconos.
- El estado de "cargando" no hace falta todavía, porque SQLite es muy rápido.

PRs: #13, #14, #15, #16, #17, #18

---

## 2026-12-19 — Formulario, fechas, converters y errores

### Qué se hizo
- **Formulario para crear proyectos**, con el botón desactivado si no hay nombre.
- **Scroll en la lista de proyectos.**
- **Fechas en español y en hora local.**
- **Crítica de UX "destructiva"** de toda la app: 23 problemas, ordenados por gravedad.
- **Todo en español** con converters: estado, prioridad y "1 proyecto" / "N proyectos".
- **Errores, pieza 1:** si falla la base de datos al arrancar, la app avisa con un mensaje antes de cerrarse.

### Conceptos nuevos
- **`UpdateSourceTrigger=PropertyChanged`**: por defecto, un `TextBox` actualiza su propiedad recién cuando pierde el foco. Con esto, se actualiza con cada tecla, y el botón se activa mientras escribes.
- **`AcceptsReturn` y `TextWrapping`**: para que un `TextBox` acepte varias líneas.
- **Un `StackPanel` da alto infinito a sus hijos.** Un `ScrollViewer` dentro de un `StackPanel` nunca hace scroll. Solución: un `Grid` con filas `Auto` y una `*`.
- **`OverrideMetadata` de `Language`**: WPF formatea en inglés de EE. UU. por defecto aunque Windows esté en español. Se cambia una sola vez al arrancar, con el idioma de Windows (`CultureInfo.CurrentCulture.IetfLanguageTag`).
  Dónde está: `OnStartup` en `App.xaml.cs`.
- **Formatos de fecha**: `d`, `dd`, `MMM`, `MMMM`, `yyyy`, `HH:mm`. Ojo: `MM` es mes y `mm` son minutos. El texto va **fuera** de las llaves: `Creado {0:d MMM}`.
- **UTC y hora local:** se guarda en UTC y se convierte solo para mostrar, con `ToLocalTime()`.
- **Propiedad calculada** (solo `get`, con `=>`) y el **atributo** `[NotMapped]`, que le dice a EF que no la guarde. Un atributo es una etiqueta que da información a otras herramientas sin cambiar lo que hace el código.
  Dónde está: `CreatedAtLocal` en `Models/Project.cs`.
- **`IValueConverter`**: `Convert` va del dato a la pantalla; `ConvertBack` al revés (si no se usa, `NotSupportedException`). Se registra como recurso en `App.xaml`. `Convert` nunca debe lanzar excepciones.
  Dónde está: `Converters/`.
- **Expresión switch**: `valor switch { A => ..., _ => ... }`. Y los **patrones relacionales** (`> 1`), que descubriste por tu cuenta.
- **`try`/`catch`**: dentro del `try` va lo que puede fallar; el `catch (Exception ex)` decide qué hacer en vez de cerrar la app. `ex.Message` tiene la descripción del error.
- **`MessageBox.Show(texto, título, ...)`**: el primer argumento es el mensaje y el segundo el título.

### Problemas y cómo se resolvieron
- **`Name = NewProjectName = String.Empty`** vaciaba el nombre antes de crear el proyecto. Una asignación encadenada se lee de derecha a izquierda.
- **"Crea18o":** la palabra "Creado" estaba dentro del formato, y su `d` se reemplazó por el día.
- **"1 proyectos" y "0 proyectos" vacío:** con el converter, el 0 caía en el caso `_`, que devolvía vacío. Solución: dos casos, el `1` y todo lo demás.
- **La app no abría:** en realidad sí estaba funcionando. El archivo seguía bloqueado por DB Browser, y el `MessageBox` se había abierto detrás de otras ventanas. Además, SQLite espera unos 30 segundos antes de rendirse cuando el archivo está bloqueado.
- **Las fechas creadas a mano con DB Browser salen 5 horas antes:** la app interpreta todo como UTC. Las creadas desde la app salen bien.

### Pendiente / para mejorar
- Los errores al cargar y al crear (se hicieron el 20).
- El estado vacío ("Todavía no tienes proyectos").

PRs: —

---

## 2026-12-18 — Proyectos conectados a la base de datos

### Qué se hizo
- **El consejo sobre la página web:** la idea de una versión web ligera queda para cuando la app funcione. Primero, una API mínima sobre el mismo modelo; después, una página con HTML, CSS y `fetch`.
- **`ProjectViewModel` → `ProjectsViewModel`**, y el título con su margen.
- **La sección de Proyectos lee la base de datos** y muestra los proyectos.
- **Las tarjetas**, en dos columnas.

### Conceptos nuevos
- **`ObservableCollection<T>`**: una lista que avisa a la pantalla cuando se agrega o se quita algo. No avisa si cambia una propiedad de un elemento que ya está adentro.
- **`ItemsSource` y `DisplayMemberPath`**: qué lista mostrar y qué propiedad de cada elemento.
- **`ItemsControl` + `ItemTemplate` + `DataTemplate`**: cómo se dibuja **cada** elemento de una lista. Dentro de la plantilla, el `DataContext` es **cada proyecto**, por eso los bindings son directos (`{Binding Name}`).
- **`ItemsPanel` con `UniformGrid`**: acomodar los elementos en columnas iguales.
- **`StringFormat={}{0} proyectos}`**: el `{}` al principio es obligatorio cuando el formato empieza con `{`.

### Problemas y cómo se resolvieron
- **La app se cerraba al abrir Proyectos:** `TargetDate` estaba guardado como `''` (texto vacío) en vez de `NULL`, y EF no lo podía convertir a fecha. Se revisó con `SELECT typeof(TargetDate) FROM Projects;` y se arregló con un `UPDATE ... SET TargetDate = NULL`. En DB Browser, para dejar algo vacío: clic derecho → Establecer como NULL.
- **Las tarjetas no se veían:** el `Border` tenía `BorderBrush` sin `BorderThickness` y no tenía `Background` (PR #12).

PRs: #11, #12

---

## 2026-12-17 — Menú activo, Model y la primera migración propia

### Qué se hizo
- **Estado activo del menú:** la barrita violeta en la sección actual.
- **Limpieza del Model:** el enum `ProjectStatus` a su propio archivo, `ProjectPriority`, y que el nombre no pueda estar vacío.
- **Migración nueva para la prioridad.**
- **Mockup de la vista de Proyectos.**
- **La sección Proyectos agregada a la navegación.**

### Conceptos nuevos
- **`RadioButton` + `GroupName`**: solo uno del grupo puede estar marcado (`IsChecked`). Tiene `Command` igual que un botón.
- **`ButtonBase`**: la clase en común de `Button` y `RadioButton`. Con el estilo base en `TargetType="ButtonBase"`, sirve para los dos.
- **El estilo de Windows sigue aplicándose** a las propiedades que tu estilo no define. Por eso hay que poner `BorderThickness` en 0 y `BorderBrush` en `Transparent`.
- **`Style.Triggers`** (cambian el control) vs. **`ControlTemplate.Triggers`** (cambian partes de la plantilla, con `TargetName`).
- **Validar antes de asignar:** en un `set`, primero se revisa `value` y recién después se guarda en el campo.
- **`Add-Migration`**: crea la migración cuando cambia el Model. Hay que **revisarla** antes de aplicarla.
- **`defaultValue` de la migración:** es lo que reciben las filas que ya existían. El valor por defecto en C# solo vale para los objetos nuevos.
- **Números explícitos en los enums** (`Low = 0`...): la base guarda el número, así que reordenar el enum cambiaría los datos sin avisar.
- **`__EFMigrationsHistory`**: la tabla donde EF anota qué migraciones aplicó. En DB Browser, la pestaña Estructura muestra las columnas; la Hoja de datos, las filas.

### Problemas y cómo se resolvieron
- **El `set` de `Name` asignaba antes de validar:** si el nombre era inválido, el campo ya había cambiado cuando se lanzaba la excepción (PR #10).
- **Un commit de merge inesperado:** se hizo commit sin traer antes los últimos cambios. Lección: hacer Pull **antes de empezar a trabajar**.

PRs: #10

---

## 2026-12-16 — Plantilla de botones y animaciones

### Qué se hizo
- **Decisión: íconos propios**, sin fuentes de íconos de terceros.
- **Plantilla propia para todos los botones:** esquinas redondeadas, hover animado, presionado que achica el botón y deshabilitado atenuado.
- **Guía de diseño actualizada.**
- **`Assets/Art/` fuera de Git**, por respeto al pedido del artista en el que te inspiras.

### Conceptos nuevos
- **`ControlTemplate`**: reemplaza cómo se dibuja un control, pero mantiene su lógica. Al reemplazarla, se pierden todos los estados visuales de la original.
- **`ContentPresenter`**: el "hueco" de la plantilla donde va el `Content`.
- **`TemplateBinding`**: que un elemento de la plantilla use una propiedad del control (como el `Padding`), en vez de un valor fijo.
- **Orden de los triggers:** si dos se cumplen a la vez, gana el último. `IsPressed` va después de `IsMouseOver`.
- **Un `Border` sin `Background` no recibe el mouse.** Si hace falta "invisible", se usa `Transparent`.
- **Brushes congelados:** los brushes de los recursos son de solo lectura y no se pueden animar. La plantilla necesita su propio brush.
- **`Storyboard` + `ColorAnimation`** en `EnterActions` / `ExitActions`. Una animación sin `To` vuelve al valor original.
- **Recursos de tipo `Color`:** lo que se anima es un `Color`. Por eso los brushes se llaman `...Brush` y quedó libre `...Color`.
- **`ScaleTransform` + `RenderTransformOrigin="0.5,0.5"`:** achicar desde el centro.
- **Dos animaciones sobre lo mismo se pelean.** Por eso el presionado cambia el tamaño y no el color.
- **Pixel art en WPF:** `RenderOptions.BitmapScalingMode="NearestNeighbor"` para que no se vea borroso, y escalar en múltiplos exactos.

### Problemas y cómo se resolvieron
- **La flecha de plegar se descuadró:** con el `Padding` nuevo de 12, la flecha no cabía en 40×40. Se le dio `Padding` 8.
- **Deshabilitado:** decidiste dejar el texto gris con opacidad 0.5. Las pautas de accesibilidad no exigen contraste en controles inactivos, así que es una decisión de diseño válida.

PRs: #8, #9

---

## 2026-12-15 — Comandos, ViewModels y navegación MVVM

### Qué se hizo
- **`RelayCommand` terminado y probado** con el contador.
- **`ViewModelBase`** con `INotifyPropertyChanged`.
- **Todo el código pasado a inglés** (los textos de la interfaz siguen en español).
- **Navegación con `MainViewModel`:** se terminó el `switch` con nombres de botones en el code-behind.
- **Limpieza de `using`.**
- **Ideas para Acerca de:** la versión de la app y un botón para abrir la carpeta de datos.

### Conceptos nuevos
- **`?.Invoke(...) ?? true`**: llama solo si no es `null`, y si el resultado es `null` usa `true`.
- **Valor por defecto en un parámetro** (`= null`): permite no pasar ese argumento. No es lo mismo que asignar `null` dentro del método.
- **`readonly`**: el campo se asigna una vez, en el constructor, y nunca cambia.
- **`INotifyPropertyChanged`**: el evento `PropertyChanged` avisa a WPF que una propiedad cambió y que la vuelva a leer.
- **En los ViewModels, cambiar la propiedad, no el campo:** si cambias el campo, no pasa por el `set` y la pantalla no se entera. (Excepción: en el constructor.)
- **Los bindings solo ven propiedades `public`.** Una propiedad `private` falla en silencio; lo dice la ventana Salida (`BindingExpression path error`).
- **`DataTemplate` con `DataType`** (sin `x:Key`): "para este tipo de ViewModel, muestra esta View". El `DataContext` de la View es el ViewModel automáticamente.
- **El `DataContext` se hereda** hacia abajo por los elementos.
- **Si una View asigna su propio `DataContext`, pisa** el que le dio el `DataTemplate`.
- **MVVM no es "cero code-behind":** el comportamiento puramente visual (como plegar el menú) puede quedarse en la View.
- **El compilador no revisa qué hay dentro de un `set`:** para evitar el aviso de nulabilidad, en el constructor se asigna el campo directamente.
- **`ImplicitUsings`**: `System`, `System.Collections.Generic` y `System.Linq` ya vienen incluidos. `System.IO` no, en proyectos WPF.

### Problemas y cómo se resolvieron
- **`NavigateCommand` era `private`:** los botones no lo encontraban.
- **Faltaba el constructor del `MainViewModel`:** el comando y el asistente quedaban en `null`.
- **Después del renombre no aparecían los nombres nuevos:** faltaba hacer Pull en `master`.
- **Los `using` "se ponen solos":** la plantilla de "Nueva clase" de Visual Studio los agrega. Se pueden quitar al guardar con la limpieza de código.

PRs: #6, #7

---

## 2026-12-14 — Repo ordenado y el comienzo de `RelayCommand`

### Qué se hizo
- **Repo ordenado:** `.gitignore` completo, `AdornoHub.csproj.user` fuera de Git y el README en la raíz.
- **Primera versión de `RelayCommand`.**

### Conceptos nuevos
- **`ICommand`**: lo que un botón ejecuta con `Command="{Binding ...}"`. Tiene `Execute`, `CanExecute` y el evento `CanExecuteChanged`.
- **Delegados:** `Action<object?>` guarda un método que no devuelve nada; `Func<object?, bool>` guarda uno que devuelve `bool`.
- **Un evento con `add` y `remove`**, igual que una propiedad con `get` y `set`. En `RelayCommand`, pasan la suscripción a `CommandManager.RequerySuggested`, que es lo que hace que el botón se active o desactive solo.

### Problemas y cómo se resolvieron
- **`NotImplementedException` en `Execute` y `CanExecute`:** es el relleno que pone Visual Studio. Con eso, la app se cae al abrir la ventana.
- **Un `try`/`catch` que no hacía nada**, y `Console.WriteLine` en una app WPF, que no tiene consola (para depurar, `Debug.WriteLine`).

PRs: #4

---

## 2026-12-12 — SQLite, Git y la primera revisión de verdad

### Qué se hizo
- **Conectaste la app a SQLite con EF Core**, con migraciones, y subiste el proyecto a GitHub.
- **Primera revisión completa del repo** y arreglo de los errores graves.
- **Se conectó Claude a GitHub;** primer pull request.
- **Estilos centralizados** en recursos.

### Conceptos nuevos
- **Instrucción de nivel superior (top-level statement):** una línea de código fuera de cualquier clase pasa a ser el punto de entrada del programa e ignora el `Main` de WPF (aviso CS7022).
- **`override OnStartup`**: sobrescribir un método `virtual` de la clase padre, llamando primero a `base.OnStartup(e)`. Ahí se aplica `Database.Migrate()`.
  Dónde está: `App.xaml.cs`.
- **Dependencia transitiva:** `SQLitePCLRaw.lib.e_sqlite3` llega porque EF Core lo pide. Su versión 2.1.11 tenía una vulnerabilidad (GHSA-2m69-gcr7-jv3q), así que se fija a mano una versión corregida.
  Para revisar: `dotnet list package --vulnerable --include-transitive`.
- **`e.Handled = true`**: "ya me encargué de esta tecla". `Keyboard.Modifiers` dice si Shift está presionado.
- **Extraer un método** y la **guard clause**.
- **El orden de `MergedDictionaries` importa:** primero los colores y después lo que los usa. Funcionaba al revés solo porque WPF crea los estilos recién cuando se usan.
- **`Margin` en un control** sobrescribe el del estilo.
- **Commits:** un commit por tema, con un mensaje que diga qué cambió. Varios arreglos chicos del mismo tema pueden ir juntos, con una lista en la descripción.
- **Rama + pull request + merge**, y Pull después en `master`.
- **`CaretBrush`**: el color del cursor de escritura.
- **Un estilo implícito de `TextBlock` en `App.xaml`** afecta también los textos dentro de otros controles. Para textos, estilos con clave.

### Problemas y cómo se resolvieron
- **Al quitar `SQLitePCLRaw` apareció la vulnerabilidad:** ese paquete estaba ahí a propósito. Se fijó la versión 2.1.12 con un comentario en el `.csproj` que explica por qué.
- **Enter dejaba un salto de línea en el asistente:** faltaba `e.Handled`.
- **El aviso de un estilo estaba encima del título** porque se centraba solo: la alineación es del layout, no de la tipografía.

PRs: #1, #2, #3

---

## 2026-12-10 — Guía de diseño y README

### Qué se hizo
- **`GUIA_DISENO.md`** con tus 4 colores iniciales, propuestas de tipografía, espaciado y componentes.
- **`README.md`** con la descripción, las tecnologías, la estructura y la instalación.

### Conceptos nuevos
- **Contraste de color:** el texto necesita 4.5:1 o más sobre su fondo para leerse bien.
- **Nombres por función, no por lugar:** `ColorColumnas` dice dónde se usa, no para qué sirve.
- **Sin tildes ni espacios en nombres de archivos o clases.**

---

## 2026-12-09 — El comienzo: la idea y la primera interfaz

### Qué se hizo
- **La idea:** un hub de tareas, recordatorios y apuntes en WPF con MVVM, con un asistente de IA al final.
- **Decisión de datos:** SQLite para los datos de la app y JSON para la configuración.
- **Primera revisión de la interfaz** (tres columnas, botones y colores escritos a mano).
- **Cómo usar estilos** para no repetir propiedades.

### Conceptos nuevos
- **Dos elementos en la misma celda de un `Grid` se dibujan uno encima del otro.**
- **`VerticalAlignment` no hace nada dentro de un `StackPanel` vertical.**
- **Eventos `Click` en el code-behind no son MVVM:** la lógica va en el ViewModel, con comandos.
- **`Style` con `TargetType`, `x:Key` y `Setter`;** estilo implícito (sin `x:Key`) vs. con clave; `BasedOn` para heredar.
- **`StaticResource` vs. `DynamicResource`:** `DynamicResource` se necesita para cambiar el tema en tiempo de ejecución.
- **Organización en carpetas:** Views, ViewModels, Models, Commands, Services, Resources. Mover un archivo de carpeta no cambia su namespace.
