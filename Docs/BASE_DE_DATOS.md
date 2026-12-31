# Base de datos — Adorno Hub

## 1. Decisiones

- Motor: SQLite, local y sin servidor.
- ORM: Entity Framework Core 10.
- Estrategia: Code First. Las entidades C# describen el dominio y los cambios de esquema se versionan mediante migraciones.
- Contexto: `Data/AdornoDBContext.cs`.
- Archivo: `%LocalAppData%\AdornoHub\adornohub.db`.

El archivo de datos de trabajo no debe subirse a Git. Las migraciones y el snapshot sí forman parte del código versionado.

## 2. Esquema actual (2026-12-30)

Según el contexto y `Migrations/AdornoDBContextModelSnapshot.cs`, existe una entidad del Hub: `Project`, que se mapea a `Projects`. EF Core mantiene además su historial interno de migraciones.

| Columna de Projects | Tipo C# | Tipo SQLite | Nulo | Descripción |
|---|---|---|---|---|
| Id | int | INTEGER | No | PK, generado al insertar |
| Name | string | TEXT | No | Nombre; el setter rechaza espacios o vacío y recorta extremos |
| Description | string | TEXT | No | Descripción opcional para el usuario; cadena vacía por defecto |
| CreatedAt | DateTime | TEXT | No | Fecha de creación, inicializada con UTC en el modelo |
| TargetDate | DateTime? | TEXT | Sí | Fecha objetivo opcional (sin editar todavía desde la UI) |
| Status | ProjectStatus | INTEGER | No | Estado; inicialmente Pending |
| Priority | ProjectPriority | INTEGER | No | Prioridad; inicialmente Medium |

Los valores iniciales indicados pertenecen al modelo C#, no implican restricciones DEFAULT en SQLite. `CreatedAtLocal` es una propiedad calculada con `[NotMapped]` para mostrar la fecha local; no es una columna. Conviene verificar en pruebas la conservación de la semántica UTC al guardar y recuperar fechas.

### Enumeraciones persistidas

| ProjectStatus | Valor | Interfaz |
|---|---:|---|
| Pending | 0 | Pendiente |
| InProgress | 1 | En progreso |
| Completed | 2 | Completado |
| Archived | 3 | Archivado |

| ProjectPriority | Valor | Interfaz |
|---|---:|---|
| Low | 0 | Baja |
| Medium | 1 | Media |
| High | 2 | Alta |

No reasignar los valores numéricos sin planificar una migración de los datos existentes.

## 3. Operaciones actuales

`Services/ProjectService.cs` contiene creación, listado, búsqueda por ID, actualización y eliminación. Todas están conectadas a la interfaz salvo la búsqueda por ID. `UpdateProject` copia el nombre, la descripción, la fecha objetivo, el estado y la prioridad; la fecha objetivo todavía no se puede editar desde la interfaz.

En el ViewModel, los cambios se guardan **primero en la base y después en la lista de la pantalla**, para que la pantalla no muestre algo que no se guardó. La edición es una excepción parcial: modifica el proyecto en memoria antes de guardarlo, así que si guardar falla, la pantalla puede mostrar un valor que no está en la base hasta reiniciar.

## 4. Modelo previsto

El MER inicial incluye proyectos, tareas, notas, ideas, archivos, asociaciones entre proyectos y archivos, ubicaciones autorizadas, permisos, conversaciones, mensajes, ejecuciones de acciones y repositorios. Es una propuesta de dominio, **no el esquema existente**.

Relaciones candidatas que deben concretarse antes de crear las migraciones:

- Proyecto con tareas, notas y archivos relacionados.
- Conversación con muchos mensajes.
- Ubicaciones autorizadas con permisos para operaciones específicas.
- Acciones del asistente con registro del resultado y, cuando corresponda, conversación, archivo o repositorio asociado.

Se deben decidir obligatoriedad de relaciones, claves foráneas, comportamiento de eliminación, índices y tratamiento de datos huérfanos al implementar cada módulo. No crear todas las tablas de golpe si sus requisitos aún pueden cambiar. Los recordatorios propios se modelarán cuando se defina su relación con las tareas y los proyectos.

## 5. Migraciones y cambios

Al arrancar, `App.OnStartup` llama a `Database.Migrate()`. Si falla, se muestra un error y se cierra la aplicación. En desarrollo, desde la carpeta del proyecto, con la herramienta `dotnet-ef` compatible instalada:

```powershell
dotnet ef migrations list
dotnet ef migrations add NombreDescriptivo
dotnet ef database update
```

1. Modificar las entidades o configuración.
2. Crear una migración con nombre descriptivo.
3. Revisar los métodos `Up` y `Down` y el snapshot antes de aplicarla.
4. Probar con una base separada, incluyendo datos existentes.
5. Versionar la migración junto con el cambio de modelo.

No editar una migración ya aplicada sin considerar las bases que la tienen registrada. No usar `EnsureCreated` como sustituto de las migraciones en este proyecto. El comando de actualización usa la ruta configurada por el contexto; comprobar qué base se utilizará antes de ejecutarlo.

## 6. Respaldo y pruebas

- Antes de migraciones relevantes, conservar un respaldo verificable de los datos. Para una copia manual, cerrar todas las conexiones y comprobar que no queden transacciones pendientes ni un archivo WAL sin consolidar; preferir un mecanismo de backup de SQLite cuando haya conexiones activas.
- Usar datos ficticios y una base separada para probar cambios de esquema o fallos de persistencia.
- Comprobar creación de una base vacía, migración de una base con datos, guardado y lectura tras reiniciar, y manejo de fallos sin pérdida de entradas.
- No borrar la base real para probar una migración. El mecanismo de respaldo/restauración dentro de la app se encuentra pendiente.
- **Pendiente:** hoy la ejecución desde Visual Studio y una versión publicada usan el mismo archivo. Antes de cargar datos reales, la versión de desarrollo tiene que usar una base propia.

Ver [Arquitectura](ARQUITECTURA.md) y [Requisitos](REQUISITOS.md).
