# Roadmap — Adorno Hub

Plan de desarrollo incremental. No hay fechas límite ni promesas de publicación; las prioridades pueden cambiar según lo que se aprenda al construir la aplicación.

## Etapa 1 — Cimientos (completada)

- [x] Proyecto WPF en .NET 10.
- [x] Navegación entre vistas mediante MVVM y comandos.
- [x] Diccionarios XAML compartidos y tema oscuro.
- [x] Layout de dos columnas, menú plegable, íconos provisionales y animaciones de botones.
- [x] EF Core con SQLite y migraciones.
- [x] Crear y listar proyectos desde la interfaz, con manejo inicial de fallos.
- [x] Documentar el tratamiento de errores y su formato de códigos ([EXCEPCIONES.md](EXCEPCIONES.md)). Lo que falta (mostrar el código en los mensajes) sigue en las próximas etapas.
- [x] Habilitar navegación por íconos al plegar el menú.

## Etapa 2 — Proyectos utilizables (avance actual)

- [ ] Completar edición: nombre, descripción, estado, prioridad y fecha objetivo. (Falta la fecha objetivo.)
- [x] Eliminación con confirmación.
- [x] Formulario que aparece al solicitar una acción; cancelar sin perder datos guardados.
- [ ] Búsqueda, orden y filtros. (Filtros por estado y prioridad hechos; faltan búsqueda y orden.)
- [ ] Respuestas visibles y estados de vacío, carga, éxito y error.
- [ ] Pulir layout, tarjetas, tamaño mínimo y teclado según la guía de diseño.
- [x] Comprobar el CRUD completo y la persistencia tras reiniciar.
- [ ] Separar la base de datos de desarrollo de la real, para que probar con F5 o aplicar una migración no toque los datos de uso.
- [ ] Publicar la app con su ícono provisorio y abrirla desde un acceso directo, sin Visual Studio.

Criterio de cierre: administrar proyectos reales sin depender de Visual Studio ni editar la base de datos manualmente.

## Etapa 3 — Hub personal

- [ ] Tareas, estados y fechas límite con tiempo restante.
- [ ] Apuntes con editor y vista Markdown.
- [ ] Captura y gestión de ideas.
- [ ] Recordatorios y persistencia de cada módulo.
- [ ] Inicio con datos reales, pendientes y accesos rápidos.
- [ ] Configuración y Acerca de con información útil.
- [ ] Probar la versión publicada con todos los módulos en el equipo objetivo.

Criterio de cierre: el Hub ya es útil sin IA ni conexión a Internet.

## Etapa 4 — Asistente

- [ ] Definir permisos, amenazas, confirmaciones y registros de acciones antes de conectar herramientas.
- [ ] Implementar modelo de conversación y persistencia del historial.
- [ ] Integrar un proveedor de IA mediante una interfaz separada de WPF.
- [ ] Permitir operaciones autorizadas sobre contenido del Hub.
- [ ] Integrar apertura de aplicaciones y gestión básica de archivos con lista de ubicaciones permitidas y confirmaciones.
- [ ] Integrar el avatar, animaciones de ojos/parpadeo, diálogo paginado y sonido retro.
- [ ] Comprobar cancelaciones, accesos denegados y fallos del proveedor.

Criterio de cierre: las conversaciones funcionan y ninguna respuesta del modelo puede otorgarse permisos ni ejecutar acciones fuera de lo autorizado.

## Ampliaciones opcionales

Sin orden fijo y sujetas a evaluación:

- Integración Git controlada: estado, pull y push.
- Automatizaciones locales predefinidas.
- Avatar flotante en el escritorio, voz y TTS.
- Notificaciones nativas y arranque automático configurable.
- Mini cliente web local (HTML, CSS y JavaScript con backend .NET), con acceso restringido a operaciones concretas del Hub.
- Exportación a móvil solo si en el futuro existe una razón para adaptar la arquitectura.

## Forma de trabajo

Dividir las tareas en cambios pequeños, verificar cada flujo y actualizar la documentación cuando cambie una decisión. Evitar construir vistas completas de funciones que todavía no existen como si ya fueran utilizables. El diseño y la funcionalidad se pulen juntos, sin adelantar la IA a los cimientos.

Ver [Requisitos](REQUISITOS.md) y [Guía de diseño](GUIA_DISENO.md).
