# Errores y excepciones — Adorno Hub

Catálogo de los errores que ya aparecieron en la app: qué los causa, cómo se ven, cómo se arreglan y cómo se evitan. La lista crece solo cuando aparece un error real; no se agregan códigos "por si acaso".

---

## 1. Formato de los códigos

Cada error tiene un código con el formato **`XY-NN`**:

| Parte | Qué indica | Valores definidos |
|---|---|---|
| **X** | **Área** donde ocurre el error | `S`: base de datos (SQLite y EF Core) |
| **Y** | **Origen**: quién o qué lo provoca | `D`: desarrollo (el código, las migraciones o la base editada a mano) |
| **NN** | Número, empezando en `01`, por cada combinación `XY` | — |

Reglas:
- Una letra nueva (otra área u otro origen) se agrega a esta tabla **cuando aparece el primer error** que la necesite.
- Un código **no se reutiliza**: si un error deja de pasar, su fila queda, marcada como resuelta.
- El código identifica la **causa**, no el lugar. El mismo mensaje en pantalla ("No se pudieron cargar los proyectos") puede venir de causas distintas, con códigos distintos.

---

## 2. Dónde se atrapan los errores hoy

Son los únicos lugares con `try`/`catch`:

| Lugar | Qué se intenta | Qué ve el usuario si falla | Qué pasa después |
|---|---|---|---|
| `App.xaml.cs`, `OnStartup` | Aplicar las migraciones (`Database.Migrate()`) | Un `MessageBox` "Error fatal": *"Error, no se pudo abrir la base de datos"* y el detalle | La app se cierra (`Shutdown()`), porque sin base no puede funcionar |
| `ProjectsViewModel`, constructor | Cargar los proyectos | Aviso en la sección: *"No se pudieron cargar los proyectos: …"* | La app sigue abierta; la lista queda vacía |
| `ProjectsViewModel`, `CreateNewProject` | Guardar un proyecto nuevo | Aviso en la sección: *"No se pudo crear el proyecto: …"* | El formulario queda abierto y conserva lo escrito |
| `ProjectsViewModel`, `UpdateSelectedProject` | Guardar los cambios de un proyecto | *"No se pudieron guardar los cambios: …"*, o *"No se encontró el proyecto en la base de datos."* si ya no existe | El formulario queda abierto |
| `ProjectsViewModel`, `DeleteProject` | Eliminar el proyecto elegido | *"No se pudo eliminar el proyecto: …"*, o *"No se encontró el proyecto en la base de datos."* | El proyecto sigue en la lista y en el panel |

---

## 3. Catálogo

### SD-01 — Texto vacío en una columna de fecha

- **Estado:** resuelto el 18-dic (los datos se corrigieron), pero puede volver a pasar.
- **Síntoma:** la sección Proyectos no carga. Antes de que existiera el `try`/`catch`, la app se cerraba al abrirla.
- **Dónde aparece:** al cargar los proyectos (constructor de `ProjectsViewModel`).
- **Causa:** `TargetDate` quedó guardado como `''` (texto vacío) en vez de `NULL`, al editar la base a mano en DB Browser. EF Core no puede convertir `''` a fecha.
- **Cómo arreglarlo:**
  1. Cerrar la app.
  2. En DB Browser, revisar cómo está guardado: `SELECT Id, typeof(TargetDate) FROM Projects;`. Las filas con `text` y valor vacío son las que fallan.
  3. Corregirlas: `UPDATE Projects SET TargetDate = NULL WHERE TargetDate = '';`
  4. **Escribir cambios** y cerrar DB Browser.
- **Cómo evitarlo:** en DB Browser, para dejar una celda vacía usar clic derecho → **Establecer como NULL**, nunca borrar el texto. Cuando la app pueda editar proyectos, no hará falta tocar la base a mano.

### SD-02 — Base de datos bloqueada por otro programa

- **Estado:** activo; pasa cada vez que se dan las condiciones.
- **Síntoma:** la app tarda unos **30 segundos** y después muestra un error con el texto *"database is locked"*. Si pasa al arrancar, el `MessageBox` puede abrirse **detrás** de otras ventanas, y parece que la app no abrió.
- **Dónde aparece:** al arrancar (migraciones), al cargar o al crear.
- **Causa:** DB Browser tiene la base abierta con **cambios sin escribir**, y eso la bloquea. SQLite espera unos 30 segundos a que se libere antes de rendirse.
- **Cómo arreglarlo:** en DB Browser, **Escribir cambios** o **Revertir cambios**, cerrar DB Browser y volver a abrir la app.
- **Cómo evitarlo:** cerrar DB Browser antes de ejecutar la app.

---

## 4. Excepciones que el código lanza a propósito

No tienen código porque no son fallas de la base ni del usuario: son **protecciones** contra errores de programación. Si alguna aparece en pantalla, hay un bug que arreglar.

| Dónde | Excepción | Cuándo se lanza | Por qué no debería pasar hoy |
|---|---|---|---|
| `Project.Name` (`set`) | `ArgumentException` | El nombre está vacío o solo tiene espacios | `CanSaveProject` desactiva el botón si el nombre está vacío |
| `Project.Description` (`set`) | `ArgumentNullException` | Se asigna `null` | El formulario siempre manda un texto, aunque sea vacío |
| Constructor de `RelayCommand` | `ArgumentNullException` | Se crea un comando sin método `execute` | Todos los comandos se crean con su método |
| `MainViewModel.Navigate` (`default` del `switch`) | `ArgumentException` | Un `CommandParameter` del menú no corresponde a ninguna sección | *Fail fast*: un nombre mal escrito en el XAML se nota la primera vez que se toca el botón |
| `ConvertBack` de los converters | `NotSupportedException` | Un binding intenta convertir de la pantalla al dato | Los converters solo se usan para mostrar |

---

## 5. Problemas conocidos que no lanzan excepción

- **Fechas creadas a mano en DB Browser se ven 5 horas antes.** La app guarda las fechas en UTC y las convierte a hora local para mostrarlas (`CreatedAtLocal`). Una fecha escrita a mano en hora local se interpreta como UTC y se le restan las 5 horas de Colombia. Las fechas que crea la app se ven bien.

---

## 6. Pendiente

- Mostrar el código en los mensajes (por ejemplo, *"No se pudo crear el proyecto (SD-02)"*). Hoy los códigos solo están en este documento, porque el `catch` atrapa `Exception` en general y no distingue la causa.
- Si guardar una edición falla, el proyecto ya quedó modificado en memoria (ver [ARQUITECTURA.md](ARQUITECTURA.md), deuda técnica).
- Resuelto el 2026-12-30: al cancelar el formulario, `CancelForm` limpia también `ErrorMessage`.
