# Guía de diseño — Adorno Hub

Reglas visuales de la app. Si algo de la interfaz no está aquí, primero se decide y se agrega a esta guía, y después se implementa.

**Regla principal:** los valores visuales reutilizables se centralizan en recursos con nombre en `Resources/Styles/`. Las dimensiones específicas de una vista pueden definirse localmente cuando no sean reutilizables.

---

## 1. Paleta de colores

Archivo: `Resources/Styles/Colors.xaml`

### Colores en uso

| Recurso | Hex | Uso |
|---|---|---|
| `BackgroundBrush` | `#151821` | Fondo de la ventana y del área de contenido central |
| `PanelBrush` | `#1E1E2D` | Fondo de los paneles laterales (menú izquierdo, panel derecho) |
| `ButtonBrush` | `#2D2D3F` | Fondo de botones en estado normal |
| `TextBrush` | `#FFFFFF` | Texto principal e íconos |
| `SecondaryTextBrush` | `#9AA0B5` | Fechas, descripciones, textos de ayuda, placeholders |
| `InputBrush` | `#181824` | Fondo de campos de texto. Más oscuro que el panel que lo contiene, para que se vea "hundido" |
| `ButtonHoverBrush` | `#383850` | Fondo de botón con el mouse encima (disponible; la plantilla de botón usa `ButtonHoverColor`) |
| `AccentBrush` | `#8B7CF6` | Elemento activo: la barrita y el ícono de la sección seleccionada en el menú, foco, bordes de la acción principal |
| `GhostBrush` | `#00383850` | Fondo de botones "sin fondo" (Configuración, Acerca de, plegar el menú, Cancelar, Volver, Eliminar). Transparente, pero con el tono del hover |
| `PillBrush` | `#262636` | Fondo de las pastillas de estado y de las píldoras de filtro sin marcar, y de la confirmación de eliminar |
| `IndicatorOffBrush` | `#3A3A4E` | Barritas apagadas del indicador de prioridad |
| `DangerBrush` | `#F09A8C` | Texto de las acciones que no se pueden deshacer ("Eliminar"). Mismo tono que `PriorityHighBrush`, con un nombre por función |

### Recursos de tipo `Color`

Las animaciones no pueden animar un `SolidColorBrush` de un recurso, porque WPF lo congela (queda de solo lectura). Lo que se anima es un `Color`. Cada color que se anime tiene un recurso `Color`, y su `Brush` toma el valor de ahí, para que cada código hex esté escrito una sola vez.

| Recurso | Hex | Lo usan |
|---|---|---|
| `ButtonColor` | `#2D2D3F` | `ButtonBrush` y el fondo de la plantilla de botón |
| `ButtonHoverColor` | `#383850` | `ButtonHoverBrush` y la animación de hover |
| `GhostColor` | `#00383850` | `GhostBrush`. Es `ButtonHoverColor` con transparencia total (los dos primeros dígitos, `00`, son el alfa). La animación de color mezcla cada canal por separado, alfa incluido: si el fondo fuera `Transparent` (blanco con alfa 0), el hover pasaría por un gris blanquecino a mitad de camino |

Orden en `Colors.xaml`: primero los `Color`, después los `Brush` que los usan.

### Superficies propuestas (pendientes de implementar)

Vienen de la Propuesta C del mockup.

| Recurso | Hex | Uso |
|---|---|---|
| `CardHoverBrush` | `#232334` | Fondo de una tarjeta con el mouse encima |
| `BorderBrush` | `#2D2D3F` | Borde de campos de texto, chips sin seleccionar y la línea que separa bloques en un panel |
| `CardHoverBorderBrush` | `#3A3A52` | Borde de una tarjeta con el mouse encima |

### Colores de estado y prioridad (implementados)

Todos tienen contraste de 4.5:1 o más sobre los fondos donde se usan.

**Estado de un proyecto** (texto de la pastilla)

| Recurso | Hex | Estado | Contraste sobre `PillBrush` |
|---|---|---|---|
| `StatusPendingBrush` | `#9AA0B5` | Pendiente (y Archivado) | 5.71 |
| `StatusInProgressBrush` | `#A99CF8` | En progreso | 6.23 |
| `StatusCompletedBrush` | `#7FD1A8` | Completado | 8.20 |

**Prioridad** (texto y barritas)

| Recurso | Hex | Prioridad | Barritas encendidas | Contraste sobre `PanelBrush` |
|---|---|---|---|---|
| `PriorityLowBrush` | `#9AA0B5` | Baja | 1 de 3 | 6.31 |
| `PriorityMediumBrush` | `#E8B86B` | Media | 2 de 3 | 8.99 |
| `PriorityHighBrush` | `#F09A8C` | Alta | 3 de 3 | 7.59 |

La prioridad nunca se comunica solo con color: también con la cantidad de barritas y con la palabra. Así se entiende aunque no se distingan los colores.

### Reglas de uso

- **Jerarquía de fondos:** de más oscuro a más claro → `BackgroundBrush` < `PanelBrush` < `ButtonBrush` < `ButtonHoverBrush`. Como criterio general, las superficies elevadas son más claras.
- **El acento se usa poco.** Solo para indicar qué está activo o qué es importante. Si todo tiene acento, nada destaca.
- **No poner texto pequeño sobre un fondo de color acento.** El blanco sobre `#8B7CF6` tiene contraste 3.33:1, insuficiente para texto normal. El acento va en indicadores, bordes e íconos, no como fondo de botones con texto.

### Contraste (texto sobre fondo)

Mínimo recomendado: **4.5:1** para texto normal.

| Texto \ Fondo | `BackgroundBrush` | `PanelBrush` | `ButtonBrush` | `ButtonHoverBrush` |
|---|---|---|---|---|
| `TextBrush` | 17.73 | 16.42 | 13.47 | 11.35 |
| `SecondaryTextBrush` | 6.81 | 6.31 | 5.18 | 4.36 ⚠️ |
| `AccentBrush` | 5.33 | 4.94 | 4.05 ⚠️ | 3.41 ⚠️ |

⚠️ = por debajo de 4.5. Evitar esa combinación para texto.

---

## 2. Tipografía

Archivo: `Resources/Styles/Typography.xaml`

**Fuente:** _pendiente_ (por elegir).

Estilos propuestos; tamaños expresados en DIP.

| Estilo | Tamaño | Peso | Uso |
|---|---|---|---|
| `PrimaryTextStyle` | 16 | Normal | Texto cosas importantes, reglas, solución de errores, códigos, etc... |
| `TitleTextStyle` | 24 | SemiBold | Título de cada sección (Tareas, Apuntes...) |
| `SubtitleTextStyle` | 18 | SemiBold | Encabezados dentro de una sección, título de tarjeta |
| `BodyTextStyle` | 14 | Normal | Texto general, botones del menú |
| `NoteTextStyle` | 12 | Normal | Fechas, etiquetas, información secundaria (usa `SecondaryTextBrush`) |

Regla: no usar tamaños fuera de esta tabla. Si hace falta uno nuevo, se agrega aquí primero.

---

## 3. Espaciado

Regla: márgenes y padding en múltiplos de 4. Los `Padding` de los botones ya la cumplen (12 y 8). Quedan por revisar los `Margin` de 10 y 5 de los botones.

| Valor | Uso |
|---|---|
| 4 | Separación mínima (ícono ↔ texto dentro de un botón) |
| 8 | Entre elementos relacionados (botones del menú entre sí) |
| 16 | Padding interno de paneles y tarjetas |
| 24 | Separación entre bloques o secciones |

---

## 4. Bordes y esquinas

| Elemento | `CornerRadius` | Estado |
|---|---|---|
| Botones | 6 | implementado (en la plantilla de `BaseButtonStyle`) |
| Tarjetas, avisos y paneles flotantes | 8 | implementado (`CardButtonStyle`, confirmación de eliminar) |
| Campos de texto, controles segmentados | 6 | propuesto |
| Píldoras de filtro y pastillas de estado | completamente redondeados (la mitad de su alto) | implementado: 14 en `FilterButtonStyle` (28 de alto) y 12 en las pastillas |

---

## 5. Estructura de la ventana y de las secciones

Decidida a partir del mockup de estructura (Propuesta C): https://claude.ai/artifact/9wry8YF59K3Ke3bep28JFU

### Ventana

| Zona | Ancho | Fondo | Contenido | Estado |
|---|---|---|---|---|
| Menú izquierdo | 220 abierto / 56 plegado | `PanelBrush` | Navegación entre secciones | implementado, también plegado |
| Contenido | `*` | `BackgroundBrush` | La View de la sección activa (`ContentControl`) | implementado |

- `MainWindow` tiene **solo 2 columnas**. El panel derecho fijo de 260 se elimina: ahora cada sección trae el suyo (ver "Panel de herramientas").
- Tamaño mínimo de la ventana: _pendiente_. Hace falta para que el contenido no se aplaste con el menú y el panel de herramientas abiertos.
- Barra de título oscura (`WindowChrome`): _pendiente_.

### Menú izquierdo

- **Arriba:** el nombre "Adorno Hub" (16, SemiBold) y, a su derecha, el botón de plegar el menú.
- **Grupo principal** (contenido de la app): Inicio, Proyectos, Asistente y, a futuro, Tareas, Recordatorios, Apuntes e Ideas. Botones de 40 de alto, 8 entre ellos, con ícono + texto (14). La sección activa lleva la barrita de `AccentBrush` y el texto en SemiBold.
- **Abajo del todo** (de la app, no contenido): Configuración y Acerca de. Sin fondo, texto `SecondaryTextBrush`, 36 de alto, con ícono + texto.
- **Plegado:** solo los íconos, centrados, con un tooltip con el nombre de la sección. Los botones pasan a 8 de margen y 10 de padding a los costados, para que en 56 de ancho entre el ícono de 16 entero. El título "Adorno Hub" se oculta.

### Estructura de una sección

Todas las secciones se arman igual, para que al cambiar de una a otra nada salte de lugar (principio 4, consistencia):

| Parte | Cómo |
|---|---|
| Margen del contenido | 24 por todos los lados |
| Título | `TitleTextStyle`, arriba a la izquierda. Nunca centrado en medio de la pantalla |
| Subtítulo | `NoteTextStyle`, 4 debajo del título: un dato útil ("4 proyectos · los más nuevos primero") |
| Aviso de error | Debajo del subtítulo, solo cuando hay un error |
| Contenido | 24 debajo de lo anterior. Si puede crecer, va en un `ScrollViewer` que ocupa el resto del alto |

### Panel de herramientas

A la derecha del contenido, **dentro de cada View** (una segunda columna de su `Grid`), no en `MainWindow`. Así cada sección decide si lo tiene y qué pone.

- Ancho 280, fondo `PanelBrush`, padding 24 arriba y abajo y 20 a los lados, 24 entre bloques.
- **Orden, de arriba abajo:**
  1. La acción principal de la sección, destacada (`PrimaryButtonStyle`): "Nuevo proyecto", "Nueva tarea"...
  2. Controles para cambiar lo que se ve: ordenar, filtrar.
  3. Al final, separado por una línea de `BorderBrush`, información de resumen.
- **Al crear o editar**, el panel se reemplaza por el formulario, con "Cancelar" y la acción de confirmar. Crear y editar usan **el mismo formulario**; al editar se agregan el estado y la prioridad, como píldoras de las que se elige una. Al terminar o cancelar, vuelve a donde estaba: las herramientas al crear, el proyecto al editar.
- **Al tocar un elemento de la lista** (una tarjeta), el panel muestra ese elemento: sus datos, "Volver", "Editar" y "Eliminar". Decidido el 2026-12-29 en lugar del menú ⋯ de cada tarjeta: es un clic en vez de dos, y aprovecha el panel.
- **Eliminar pide confirmación dentro del panel**, no con una ventana emergente: un recuadro con la pregunta, "Cancelar" y "Sí, eliminar". Mientras está abierta, "Editar" y "Eliminar" se ocultan. Se cierra si cambia lo que muestra el panel.
- **Una sección sin nada útil para el panel no lo tiene.** Un panel vacío es peor que no tenerlo (principio 8).

Contenido previsto por sección:

| Sección | Panel |
|---|---|
| Proyectos | Nuevo proyecto y filtros por estado y prioridad (implementados); ordenar (Recientes, Nombre, Prioridad) y resumen por estado (pendientes) |
| Inicio | Estadísticas y accesos rápidos |
| Asistente | Sugerencias y textos predefinidos para empezar una conversación |
| Configuración, Acerca de | Sin panel |

---

## 6. Componentes

Archivo: `Resources/Styles/Buttons.xaml` (y otros según se agreguen).

| Estilo | Basado en | Estado | Descripción |
|---|---|---|---|
| `BaseButtonStyle` | — | implementado | Plantilla propia (`ControlTemplate`): esquinas de 6, `Padding` 12 y estados animados. Todos los botones la heredan |
| `CollapseButtonStyle` | `BaseButtonStyle` | implementado | Botón de 32×32 sin fondo (`GhostBrush`) para plegar y desplegar el menú, a la derecha del nombre de la app. `Padding` 8: deja 16 para el ícono |
| `MenuButtonStyle` | `BaseButtonStyle` | implementado | Navegación del menú (`RadioButton`, `GroupName` "MainMenu"), con ícono y texto a la izquierda y la barrita de `AccentBrush` en la sección activa. |
| `PrimaryButtonStyle` | `BaseButtonStyle` | propuesto | La acción principal de una sección o un formulario: borde de 1 en `AccentBrush` y texto SemiBold. Una sola por pantalla |
| `MenuSecondaryButtonStyle` | `MenuButtonStyle` | implementado | Configuración y Acerca de: fondo `GhostBrush`, texto `SecondaryTextBrush`, 36 de alto. La barrita y el ícono de acento funcionan igual que en el resto del menú |
| `GhostButtonStyle` | `BaseButtonStyle` | propuesto | Acciones secundarias, como Cancelar: fondo `GhostBrush`; el hover sí lo muestra. Hoy se hace con `BaseButtonStyle` y `Background="{StaticResource GhostBrush}"` |
| `FilterButtonStyle` | `BaseButtonStyle` | implementado | Píldora de 28 de alto (`ToggleButton`), texto 12. Sin marcar: fondo `PillBrush`, texto `SecondaryTextBrush`, borde transparente de 1. Marcada: fondo `ButtonBrush`, texto `TextBrush`, borde `AccentBrush`. Su plantilla es una copia de la de `BaseButtonStyle` con esquinas de 14. Sirve también para `RadioButton`, que hereda de `ToggleButton` |
| `CardButtonStyle` | — | implementado | La tarjeta de proyecto como botón: fondo `PanelBrush`, esquinas de 8, padding 16, contenido estirado a lo ancho. Hover pendiente |

### Campos de texto

Archivo: `Resources/Styles/Input.xaml`

| Estilo | Estado | Descripción |
|---|---|---|
| `TextBoxStyle` | implementado | Fondo `InputBrush`, texto y cursor (`CaretBrush`) en `TextBrush`. Propuesto: 40 de alto, esquinas de 6, borde de 1 en `BorderBrush` y en `AccentBrush` con el foco |

### Formularios

- Etiqueta encima del campo: 12, SemiBold, `SecondaryTextBrush`. **4** entre la etiqueta y su campo; **16** entre un campo y la etiqueta del siguiente (principio 2, proximidad).
- Lo opcional se marca en la etiqueta: "Descripción (opcional)".
- Si el botón de confirmar está desactivado, un texto debajo explica por qué ("Escribe un nombre para poder crearlo") (principio 7).
- Botones al final, alineados a la derecha: primero "Cancelar" (`GhostButtonStyle`) y después la acción (`PrimaryButtonStyle`).
- Todo el formulario alineado a la izquierda, botones incluidos dentro de su fila (principio 3).

### Otros componentes propuestos

| Componente | Descripción |
|---|---|
| Tarjeta de proyecto | **Implementada** (`CardButtonStyle`): fondo `PanelBrush`, esquinas de 8, padding 16, 16 entre tarjetas, grilla de 2 columnas pegada arriba. Arriba: nombre (`SubtitleTextStyle`). Al medio: descripción (`BodyTextStyle`, gris). Abajo: pastilla de estado, indicador de prioridad y fecha a la derecha (`NoteTextStyle`, `d de MMM`). Tocarla muestra el proyecto en el panel. **Propuesto:** hover con fondo `CardHoverBrush` y borde `CardHoverBorderBrush` |
| Pastilla de estado | **Implementada:** texto con el color del estado, fondo `PillBrush`, padding 4×10 |
| Indicador de prioridad | **Implementado:** tres barritas de 3 de ancho y 5, 8 y 12 de alto, más la palabra |
| Control segmentado | Para elegir una opción entre pocas (Ordenar por, Prioridad). Fondo `InputBrush`, padding 4; la opción elegida con fondo `ButtonBrush` y texto blanco SemiBold |
| Píldoras de filtro | **Implementadas** (`FilterButtonStyle`), en un `WrapPanel`, con un título arriba ("Estado", "Prioridad"). Se pueden marcar varias. "Todos" se desmarca al elegir otra, desmarca las demás al tocarla, y vuelve sola si se desmarca la última |
| Acción peligrosa | **Implementada:** "Eliminar" sin fondo (`GhostBrush`) y con texto `DangerBrush`, para que avise sin competir con la acción principal |

### Estados de un botón

| Estado | Cómo se ve | Estado de implementación |
|---|---|---|
| Normal | Fondo `ButtonColor`, texto `TextBrush` | implementado |
| Hover | El fondo pasa a `ButtonHoverColor` con una transición de 150 ms, y vuelve igual al salir | implementado |
| Presionado | El botón se achica a 0.97 desde el centro, sin cambiar el color | implementado |
| Activo (solo menú) | `ButtonColor` + indicador `AccentBrush` | implementado |
| Deshabilitado | Opacidad 0.5 y texto `SecondaryTextBrush` | implementado |

Decisiones:
- **El presionado no cambia de color**, porque una segunda animación de color se pelearía con la del hover: al soltar el clic con el mouse encima, el botón volvería al color normal. La escala da la sensación de "hundirse" sin ese conflicto.
- **El deshabilitado se atenúa a propósito.** El texto queda con un contraste de unos 2.4:1. Las pautas de accesibilidad (WCAG) no exigen contraste mínimo en controles inactivos: verse apagado es justamente cómo se comunica que no se pueden usar.

---

## 7. Íconos

- **Íconos propios, dibujados a mano.** No se usan fuentes ni paquetes de íconos de terceros. Estilo por definir (pixel art o tradicional).
- Formato: vectorial (`Path` con `Geometry`), para que se vean nítidos a cualquier tamaño y se puedan pintar con los brushes de la paleta. Los sprites pixel art del asistente son una excepción.
- Archivo: `Resources/Styles/Icons.xaml`, un recurso `Geometry` por ícono.
- Reglas para que formen un set: la misma cuadrícula para todos (propuesta: 24×24); un solo estilo (solo trazo o solo relleno); si es trazo, el mismo grosor y los mismos extremos en todos.
- **Set genérico provisional** (implementado), hasta que existan los dibujados a mano. Se ven en la página "Íconos" del mockup: https://claude.ai/artifact/9wry8YF59K3Ke3bep28JFU

| Recurso | Ícono | Uso |
|---|---|---|
| `HomeIcon` | Casa | Inicio |
| `ProjectsIcon` | Carpeta | Proyectos |
| `AssistantIcon` | Globo de chat | Asistente |
| `SettingsIcon` | Engranaje | Configuración |
| `AboutIcon` | "i" en un círculo | Acerca de |
| `CollapseIcon` | Flecha a la izquierda | Plegar el menú, y "Volver" en el panel |
| `AddIcon` | + | Crear (Nuevo proyecto...) |
| `MoreIcon` | ⋯ | Sin uso por ahora: el menú ⋯ de las tarjetas se reemplazó por tocar la tarjeta |

- **Cómo dibujarlos:** un `Path` con `Data` = el recurso, `Stroke`, `StrokeThickness` 2 y extremos y uniones redondeados (`StrokeStartLineCap`, `StrokeEndLineCap` y `StrokeLineJoin` en `Round`), dentro de un `Canvas` de 24×24, dentro de un `Viewbox` del tamaño final (16 en el menú).
- **Cómo aplicarlos:** asignar el recurso `Geometry` al `Tag` del botón, por ejemplo `Tag="{StaticResource HomeIcon}"`. `BaseButtonStyle` muestra el ícono solo cuando el botón tiene un `Tag` y mantiene el contenido de texto fuera del área escalada del ícono.
- **Por qué el `Canvas` de 24×24:** si se usa `Stretch` en el `Path` directamente, WPF estira cada ícono según su propio contorno, y los íconos chicos (como el +) se verían más grandes que los anchos (como la casa). El `Canvas` mantiene la misma cuadrícula para todos.
- Junto al texto, 16×16 con 12 de separación. El botón de colapsar puede mostrar solo el ícono.
- Para reemplazar un ícono por uno propio, basta con cambiar el trazo de su `Geometry` en `Icons.xaml`: todo lo que lo usa se actualiza.
- Color: `TextBrush` normal, `AccentBrush` cuando el elemento está activo.

---

## 8. Principios de UX

Con estos se revisa cada pantalla antes de darla por buena. El número es el que se usa en los mockups.

| # | Principio | Pregunta para revisar |
|---|---|---|
| 1 | Jerarquía visual | ¿Lo más importante es lo que más se nota? (entrecerrar los ojos) |
| 2 | Proximidad | ¿Lo que va junto está más cerca entre sí que de lo demás? |
| 3 | Alineación | ¿Todo se alinea con algo? ¿Hay pocas líneas de alineación? |
| 4 | Consistencia | ¿Se ve y funciona igual que en las otras secciones? |
| 5 | Respuesta | ¿Cada acción tiene una reacción visible? |
| 6 | Que se note qué se puede tocar | ¿Lo clickeable lo parece, y lo que no, no? |
| 7 | Prevenir errores y dejar corregirlos | ¿Se explica por qué algo está desactivado? ¿Se puede editar, borrar o cancelar? |
| 8 | Mostrar solo lo necesario | ¿Lo que se usa de vez en cuando está escondido hasta que se pide? |
| 9 | Todos los estados | ¿Está diseñado cómo se ve vacío, cargando, con error y con datos? |
| 10 | Contraste y legibilidad | ¿Todo el texto tiene 4.5:1 o más? |

### Textos

- Todo lo que ve el usuario va en español, incluidos los valores de los enums (con converters).
- Títulos y botones con mayúscula solo en la primera palabra: "Nuevo proyecto", "Crear proyecto".
- Singular y plural correctos: "1 proyecto", "2 proyectos".
- Nunca mostrar textos para el programador ("Aquí puedes agregar contenido...").

---

## 9. Convenciones de nombres

Esta sección cubre los recursos de XAML. Las del código C# (variables, clases, comandos...) están en [CONVENCIONES.md](CONVENCIONES.md).

- El código, los nombres de archivos y los `x:Key` van en inglés. Los textos que ve el usuario y los comentarios pueden ir en español.
- Colores: función + `Brush` (`BackgroundBrush`, `SecondaryTextBrush`). Se llaman `Brush` porque son `SolidColorBrush`; el nombre `Color` queda libre para recursos de tipo `Color` (por ejemplo, para animaciones).
- Estilos: nombre + tipo de control + `Style` (`TitleTextStyle`, `MenuButtonStyle`, `TextBoxStyle`).
- Los nombres de esta guía y los `x:Key` de los recursos tienen que ser **exactamente iguales**.

---

## Historial

| Fecha | Cambio |
|---|---|
| 2026-12-10 | Primera versión: 4 colores base, propuestas de tipografía, espaciado y componentes |
| 2026-12-10 | Rutas de archivos actualizadas a `Resources/Styles/` |
| 2026-12-10 | Revisión de contraste, estados actuales y propuestas de diseño |
| 2026-12-12 | Nombres de botones actualizados, `ColorTextBox` → `InputBrush`, estilo `TextBoxStyle`, alineación fuera de los estilos de texto |
| 2026-12-15 | Nombres de recursos, estilos, Views y métodos pasados a inglés |
| 2026-12-16 | Plantilla de botón: esquinas, hover animado, presionado con escala y deshabilitado. Recursos de tipo `Color`. Íconos propios en vez de Segoe Fluent Icons |
| 2026-12-20 | Estructura de la Propuesta C: ventana de 2 columnas, panel de herramientas dentro de cada sección, estructura común de las secciones, menú con ícono + texto. Colores propuestos de estado, prioridad y tarjetas. Componentes propuestos. Principios de UX y reglas de textos. `AccentBrush` pasa a "en uso" |
| 2026-12-20 | Set de íconos genéricos provisional en `Icons.xaml`, y cómo dibujarlos |
| 2026-12-20 | Menú implementado: encabezado con el nombre, 220 de ancho, íconos, `MenuSecondaryButtonStyle` y `GhostBrush` |
| 2026-12-30 | Colores de estado, prioridad, `PillBrush`, `IndicatorOffBrush` y `DangerBrush` pasan a "en uso". Menú plegado con íconos y tooltip. Píldoras de filtro (`FilterButtonStyle`). Tarjeta como botón (`CardButtonStyle`). Panel con detalle del proyecto al tocar una tarjeta, en lugar del menú ⋯. Formulario compartido para crear y editar. Confirmación de eliminar dentro del panel |
