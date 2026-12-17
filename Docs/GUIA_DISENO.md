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

### Recursos de tipo `Color`

Las animaciones no pueden animar un `SolidColorBrush` de un recurso, porque WPF lo congela (queda de solo lectura). Lo que se anima es un `Color`. Cada color que se anime tiene un recurso `Color`, y su `Brush` toma el valor de ahí, para que cada código hex esté escrito una sola vez.

| Recurso | Hex | Lo usan |
|---|---|---|
| `ButtonColor` | `#2D2D3F` | `ButtonBrush` y el fondo de la plantilla de botón |
| `ButtonHoverColor` | `#383850` | `ButtonHoverBrush` y la animación de hover |

Orden en `Colors.xaml`: primero los `Color`, después los `Brush` que los usan.

### Colores propuestos (pendientes de decidir)

| Recurso | Hex | Uso |
|---|---|---|
| `AccentBrush` | `#8B7CF6` | Elemento activo: sección seleccionada del menú, foco, íconos destacados |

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
| Tarjetas y paneles flotantes | 8 | pendiente |

---

## 5. Layout de la ventana principal

| Zona | Ancho | Fondo | Contenido |
|---|---|---|---|
| Menú izquierdo | 240 abierto / 45 plegado | `PanelBrush` | Navegación entre secciones |
| Contenido central | `*` | `BackgroundBrush` | La View de la sección activa (`ContentControl`) |
| Panel derecho | 260 | `PanelBrush` | _pendiente de definir_ |

Menú izquierdo (distribución futura):
- Arriba: Inicio, Proyectos, Tareas, Recordatorios, Apuntes, Ideas, Asistente.
- Abajo del todo: Configuración, Acerca de.
- Texto alineado a la izquierda, con ícono.
- Colapsado: solo íconos (pendiente; actualmente se ocultan las opciones).

---

## 6. Componentes

Archivo: `Resources/Styles/Buttons.xaml` (y otros según se agreguen).

| Estilo | Basado en | Estado | Descripción |
|---|---|---|---|
| `BaseButtonStyle` | — | implementado | Plantilla propia (`ControlTemplate`): esquinas de 6, `Padding` 12 y estados animados. Todos los botones la heredan |
| `CollapseButtonStyle` | `BaseButtonStyle` | implementado | Botón cuadrado de 40×40 para plegar y desplegar el menú. `Padding` 8, para que la flecha quepa |
| `MenuButtonStyle` | `BaseButtonStyle` | implementado | Navegación del menú izquierdo, con el texto alineado a la izquierda. Pendiente: estado activo |
| `PanelButtonStyle` | `BaseButtonStyle` | pendiente | Acciones del panel derecho. Texto centrado |

### Campos de texto

Archivo: `Resources/Styles/Input.xaml`

| Estilo | Estado | Descripción |
|---|---|---|
| `TextBoxStyle` | implementado | Fondo `InputBrush`, texto y cursor (`CaretBrush`) en `TextBrush` |

### Estados de un botón

| Estado | Cómo se ve | Estado de implementación |
|---|---|---|
| Normal | Fondo `ButtonColor`, texto `TextBrush` | implementado |
| Hover | El fondo pasa a `ButtonHoverColor` con una transición de 150 ms, y vuelve igual al salir | implementado |
| Presionado | El botón se achica a 0.97 desde el centro, sin cambiar el color | implementado |
| Activo (solo menú) | `ButtonColor` + indicador `AccentBrush` | pendiente |
| Deshabilitado | Opacidad 0.5 y texto `SecondaryTextBrush` | implementado |

Decisiones:
- **El presionado no cambia de color**, porque una segunda animación de color se pelearía con la del hover: al soltar el clic con el mouse encima, el botón volvería al color normal. La escala da la sensación de "hundirse" sin ese conflicto.
- **El deshabilitado se atenúa a propósito.** El texto queda con un contraste de unos 2.4:1. Las pautas de accesibilidad (WCAG) no exigen contraste mínimo en controles inactivos: verse apagado es justamente cómo se comunica que no se pueden usar.

---

## 7. Íconos

- **Íconos propios, dibujados a mano.** No se usan fuentes ni paquetes de íconos de terceros. Estilo por definir (pixel art o tradicional).
- Formato: vectorial (`Path` con `Geometry`), para que se vean nítidos a cualquier tamaño y se puedan pintar con los brushes de la paleta. Los sprites pixel art del asistente son una excepción.
- Archivo previsto: `Resources/Styles/Icons.xaml`, un recurso `Geometry` por ícono (`HomeIcon`, `SettingsIcon`...).
- Reglas para que formen un set: la misma cuadrícula para todos (propuesta: 24×24); un solo estilo (solo trazo o solo relleno); si es trazo, el mismo grosor y los mismos extremos en todos.
- Primeros íconos necesarios: Inicio, Configuración, Acerca de, Asistente y la flecha de plegar el menú.
- Color: `TextBrush` normal, `AccentBrush` cuando el elemento está activo.

---

## 8. Convenciones de nombres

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
