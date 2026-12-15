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

### Colores propuestos (pendientes de decidir)

| Recurso | Hex | Uso |
|---|---|---|
| `ButtonHoverBrush` | `#383850` | Fondo de botón con el mouse encima |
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

Propuesta: utilizar múltiplos de 4 para márgenes y padding. Los valores existentes de 5 y 10 se revisarán.

| Valor | Uso |
|---|---|
| 4 | Separación mínima (ícono ↔ texto dentro de un botón) |
| 8 | Entre elementos relacionados (botones del menú entre sí) |
| 16 | Padding interno de paneles y tarjetas |
| 24 | Separación entre bloques o secciones |

---

## 4. Bordes y esquinas

Valores propuestos, pendientes de implementar mediante plantillas de controles.

| Elemento | `CornerRadius` |
|---|---|
| Botones | 6 |
| Tarjetas y paneles flotantes | 8 |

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
| `BaseButtonStyle` | — | implementado | Propiedades comunes de todos los botones |
| `CollapseButtonStyle` | `BaseButtonStyle` | implementado | Botón cuadrado para plegar y desplegar el menú |
| `MenuButtonStyle` | `BaseButtonStyle` | implementado | Navegación del menú izquierdo. Pendiente: texto a la izquierda y estado activo |
| `PanelButtonStyle` | `BaseButtonStyle` | pendiente | Acciones del panel derecho. Texto centrado |

### Campos de texto

Archivo: `Resources/Styles/Input.xaml`

| Estilo | Estado | Descripción |
|---|---|---|
| `TextBoxStyle` | implementado | Fondo `InputBrush`, texto y cursor (`CaretBrush`) en `TextBrush` |

### Estados de un botón (propuesta)

| Estado | Fondo | Texto |
|---|---|---|
| Normal | `ButtonBrush` | `TextBrush` |
| Hover | `ButtonHoverBrush` | `TextBrush` |
| Presionado | _pendiente_ | `TextBrush` |
| Activo (solo menú) | `ButtonBrush` + indicador `AccentBrush` | `TextBrush` |
| Deshabilitado | _pendiente_ | `SecondaryTextBrush` |

Transición entre estados: _pendiente_ (propuesta: 150 ms).

---

## 7. Íconos

- Fuente: _pendiente_ (propuesta: `Segoe Fluent Icons`).
- Color: `TextBrush` normal, `AccentBrush` cuando el elemento está activo.
- Preferir iconos vectoriales o fuentes de iconos para la interfaz; los sprites pixel art del asistente son una excepción.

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
