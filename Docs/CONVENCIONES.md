# Convenciones de código — Adorno Hub

Reglas de nombres y de estilo del código. No cambian lo que hace el programa, pero hacen que todo se lea igual y se encuentre más rápido.

Los nombres de colores y estilos de XAML (`...Brush`, `...Style`) están en la [guía de diseño](GUIA_DISENO.md), sección 9.

---

## 1. Idioma

| Qué | Idioma | Ejemplo |
|---|---|---|
| Clases, métodos, propiedades, variables, archivos de código, `x:Key`, `x:Name` | Inglés | `ProjectsViewModel`, `CreateProject` |
| Textos que ve el usuario | Español | `"Nuevo proyecto"` |
| Comentarios y documentación | Español | `// Primero se valida el valor` |

Nunca tildes, eñes ni espacios en nombres de código o de archivos.

---

## 2. Mayúsculas y minúsculas

| Qué | Forma | Ejemplo |
|---|---|---|
| Clases, enums, interfaces | **PascalCase** | `Project`, `ProjectStatus` |
| Interfaces | `I` + PascalCase | `ICommand` |
| Métodos | PascalCase | `GetAllProjects`, `CreateProject` |
| Propiedades (públicas o no) | PascalCase | `NewProjectName`, `IsCreating` |
| Valores de un enum | PascalCase | `InProgress`, `High` |
| Campos privados | **`_camelCase`** (guion bajo + camelCase) | `_projectService`, `_isCreating` |
| Variables locales | **camelCase** | `project`, `count`, `isTrue` |
| Parámetros de métodos | camelCase | `parameter`, `execute` |

La regla rápida: **si es una variable que existe solo dentro de un método, empieza en minúscula.** `var project = new Project()`, nunca `var Project = ...`, porque se confunde con la clase.

---

## 3. Nombres según lo que son

### Clases

| Tipo de clase | Forma | Ejemplo |
|---|---|---|
| ViewModel | `...ViewModel` | `ProjectsViewModel` |
| View | `...View` | `ProjectsView` |
| Servicio | `...Service` | `ProjectService` |
| Converter | `<Recibe>To<Devuelve>Converter` | `ProjectStatusToTextConverter`, `InverseBoolToVisibilityConverter` |
| Model | Sustantivo en **singular** | `Project`, no `Projects` |

Una View y su ViewModel se llaman igual: `ProjectsView` ↔ `ProjectsViewModel`.

### Propiedades y variables

- **Booleanos:** empiezan con `Is`, `Has` o `Can`, para que se lean como una pregunta: `IsCreating`, `HasError`, `CanCreateProject`.
- **Colecciones:** en **plural**: `Projects`, no `ProjectList`.
- **Fechas:** terminan en `At` (un momento) o `Date` (un día): `CreatedAt`, `TargetDate`.

### Comandos

Cada comando tiene tres partes, y las tres se llaman igual:

| Parte | Forma | Ejemplo |
|---|---|---|
| Propiedad | `<Acción>Command` | `CreateProjectCommand` |
| Método que lo ejecuta | `<Acción>` | `CreateProject` |
| Método de la condición (si tiene) | `Can<Acción>` | `CanCreateProject` |

Si la propiedad es `CancelCreateCommand`, el método es `CancelCreate`, no `CancelStartCreate`.

### Eventos del code-behind

`<Control>_<Evento>`: `ToggleMenu_Click`, `InputTextBox_PreviewKeyDown`.

### `x:Name` en XAML

PascalCase, que diga **qué es** y **para qué**: `MenuIcon`, `AppTitle`, `MenuOptionsPanel`, `InputTextBox`. Ponle `x:Name` solo a los elementos que de verdad usas desde el code-behind o desde un trigger.

---

## 4. Archivos

- **Una clase por archivo**, y el archivo se llama **igual que la clase**: `ProjectsViewModel` va en `ProjectsViewModel.cs`.
- Si renombras una clase, renombra también el archivo (F2 sobre el nombre de la clase lo hace junto).
- Cada carpeta es un namespace: un archivo en `ViewModels/` está en `AdornoHub.ViewModels`.

---

## 5. Orden dentro de una clase

El orden que ya se usa en el proyecto:

1. Campos `readonly` (como `_projectService`).
2. Propiedades, cada una **con su campo justo encima** (`_isCreating` y después `IsCreating`).
3. Comandos (`...Command { get; }`).
4. Constructor.
5. Métodos públicos.
6. Métodos privados (los de los comandos, las condiciones `Can...`, etc.).

---

## 6. Estilo de escritura

| Regla | Sí | No |
|---|---|---|
| `string` en minúscula (también en `string.Empty`, `string.IsNullOrWhiteSpace`) | `string.Empty` | `String.Empty` |
| `nameof` en vez de texto para nombres de propiedades | `OnPropertyChanged(nameof(Counter))` | `OnPropertyChanged("Counter")` |
| Texto vacío con `string.Empty` | `_name = string.Empty;` | `_name = "";` |
| Validaciones al principio del método (guard clause) | `if (...) return;` y después el resto | todo el método dentro de un `if` |
| Validar **antes** de asignar | validar `value` y después `_name = value` | asignar y después validar |
| Una propiedad que solo calcula algo, con `=>` | `public bool HasError => ...;` | `{ get { return ...; } }` |
| `var` cuando el tipo se ve en la misma línea | `var project = new Project();` | `Project project = new Project();` |

### Excepciones

- `Convert` de un converter **nunca** lanza excepciones: si el valor no es el esperado, devuelve un valor neutro (`string.Empty`, `Visibility.Visible`).
- `ConvertBack`, cuando no se usa: `throw new NotSupportedException();`.
- `NotImplementedException` significa "todavía no lo programé": no debe quedar en código terminado.

El manejo de errores en detalle va a ir en su propio documento, cuando esté definido.

### `using`

- No dejar `using` sin usar. `System`, `System.Collections.Generic` y `System.Linq` ya están incluidos por `ImplicitUsings`.
- En Visual Studio: **Ctrl+R, Ctrl+G** limpia el archivo abierto, o activa la limpieza de código al guardar.

---

## 7. XAML

- Colores, tamaños de texto y estilos, **siempre desde recursos** (`{StaticResource ...}`), nunca escritos a mano en una View. Ver la [guía de diseño](GUIA_DISENO.md).
- Espaciados y márgenes en múltiplos de 4.
- Si un estilo tiene un `Margin` y un control necesita otro, sobrescríbelo en el control (`Margin="0"`), no copies el estilo.

---

## 8. Git

### Mensajes de commit

`<tipo>: <qué hiciste>`, con el tipo en inglés y la descripción en español:

| Tipo | Cuándo | Ejemplo |
|---|---|---|
| `feat` | Algo nuevo que hace la app | `feat: crear proyectos desde el panel` |
| `fix` | Un error corregido | `fix: íconos cortados en Configuración` |
| `refactor` | Mismo comportamiento, código reorganizado | `refactor: extraer SendMessage` |
| `docs` | Solo documentación | `docs: agregar convenciones de código` |
| `chore` | Mantenimiento (paquetes, `.gitignore`...) | `chore: ignorar Assets/Art/` |

Un commit = un tema. Si son varios arreglos chicos del mismo tema, un commit con la lista en la descripción.

### Ramas

`<tipo>/<descripción-corta>`, en minúscula y con guiones: `feat/panel-proyectos`, `fix/iconos-cortados`.

---

## Antes de hacer commit

- [ ] Variables locales en minúscula; campos con `_`.
- [ ] Booleanos con `Is`/`Has`/`Can`; comandos y sus métodos con el mismo nombre.
- [ ] Archivo con el mismo nombre que su clase.
- [ ] Sin `using` sin usar ni `NotImplementedException` olvidados.
- [ ] Sin colores ni tamaños escritos a mano en las Views.
- [ ] Mensaje de commit con su tipo.
